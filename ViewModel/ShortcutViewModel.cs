using EnvDTE;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MMLib.SHotkey
{
    public class ShortcutViewModel : NotificationObject
    {
        #region Private fields

        private bool _searchByShortcut = false;
        private string _searchingString;
        private EnvDTE80.DTE2 _applicationObject;
        private ObservableCollection<VSCommand> _itemsSource;
        private ICollectionView _commandsView;
        private Regex _searchPattern;

        #endregion


        public ShortcutViewModel(EnvDTE80.DTE2 applicationObject)
        {
            _applicationObject = applicationObject;
        }

        /// <summary>
        /// Searching by shortcut
        /// </summary>
        public bool SearchByShortcut
        {
            get
            {
                return _searchByShortcut;
            }
            set
            {
                if (_searchByShortcut != value)
                {
                    _searchByShortcut = value;
                    OnPropertyChanged(nameof(SearchByShortcut));
                }
            }
        }

        /// <summary>
        /// Searching string
        /// </summary>
        public string SearchingString
        {
            get
            {
                return _searchingString;
            }
            set
            {
                _searchPattern = new Regex(value, RegexOptions.IgnoreCase);
                if (_searchingString != value)
                {
                    _searchingString = value;
                    OnPropertyChanged(nameof(SearchingString));
                }
                _commandsView.Refresh();
            }
        }

        private bool CommandFilter(object item)
        {
            bool ret = true;
            var command = item as VSCommand;

            if (!string.IsNullOrWhiteSpace(this.SearchingString))
            {
                if (this.SearchByShortcut)
                {                    
                    ret =  command.Shortcut.Equals(this.SearchingString, StringComparison.InvariantCultureIgnoreCase);
                }
                else
                {
                    ret = _searchPattern.IsMatch(command.Name);
                }
            }
            return ret;
        }


        /// <summary>
        /// Gets the items source.
        /// </summary>
        /// <value>
        /// The items source.
        /// </value>
        public ObservableCollection<VSCommand> ItemsSource
        {
            get
            {
                if (_itemsSource == null)
                {
                    LoadCommands();
                    _commandsView = CollectionViewSource.GetDefaultView(_itemsSource);
                    _commandsView.Filter = CommandFilter;
                }
                return _itemsSource;
            }
        }

        public void OpenSettings()
        {
            _applicationObject.ExecuteCommand("Tools.CustomizeKeyboard");
        }

        public void LoadCommands()
        {
            var ret = new List<VSCommand>();
            List<EnvDTE.Command> commands = GetCommands();            
            foreach (EnvDTE.Command command in commands.OrderBy(c => c.Name))
            {
                var bindings = command.Bindings as object[];

                if (bindings != null && bindings.Length > 0)
                {
                    var shortcuts = GetBindings(bindings);

                    foreach (string shortcut in shortcuts)
                    {
                        int separatorIndex = shortcut.IndexOf("::", StringComparison.Ordinal);
                        ret.Add(new VSCommand()
                        {
                            Name = command.Name,
                            Shortcut = separatorIndex > 0 ? shortcut.Substring(separatorIndex + 2) : shortcut,
                            Scope = separatorIndex > 0 ? shortcut.Substring(0, separatorIndex) : string.Empty
                        });
                    }
                }
            }

            _itemsSource = new ObservableCollection<VSCommand>(ret);
        }

        private List<EnvDTE.Command> GetCommands()
        {
            List<EnvDTE.Command> commands = new List<EnvDTE.Command>();

            foreach (EnvDTE.Command command in _applicationObject.Commands)
            {
                if (!string.IsNullOrEmpty(command.Name))
                {
                    commands.Add(command);
                }
            }

            return commands;
        }

        private static IEnumerable<string> GetBindings(IEnumerable<object> bindings)
        {
            var result = bindings.Select(binding => binding.ToString()).Distinct();

            return result;
        }
    }
}
