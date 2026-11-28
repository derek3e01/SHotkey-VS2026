using System;
using System.ComponentModel;
using System.Diagnostics;

namespace MMLib.SHotkey
{
    public abstract class NotificationObject : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged Members

        /// <summary>        
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>        
        /// Raise PropertyChanged event.
        /// </summary>
        /// <param name="propertyName">The name of property which was changed.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            this.VerifyPropertyName(propertyName);
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                var e = new PropertyChangedEventArgs(propertyName);
                handler(this, e);
            }
        }

        #endregion

        #region Debugging Aides

        /// <summary>        
        /// Check if property name exist in this object.
        /// </summary>
        [Conditional("DEBUG"), DebuggerStepThrough()]
        public void VerifyPropertyName(string propertyName)
        {
            if (TypeDescriptor.GetProperties(this)[propertyName] == null)
            {
                throw new ArgumentException("Invalid property name: " + propertyName, nameof(propertyName));
            }
        }

        #endregion
    }
}
