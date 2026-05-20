using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace JoinAnytime.Helpers
{
    static internal class ReflectionTools
    {
        public static object GetFieldOrProperty(object instance, string name)
        {
            const BindingFlags flags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            Type type = instance.GetType();

            FieldInfo field = type.GetField(name, flags);
            if (field != null)
                return field.GetValue(instance);

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null)
                return prop.GetValue(instance);

            throw new Exception($"Field/property '{name}' not found on {type.FullName}");
        }

        public static T GetFieldOrProperty<T>(object instance, string name)
        {
            return (T)GetFieldOrProperty(instance, name);
        }

        public static void SetFieldOrProperty(object instance, string name, object value)
        {
            const BindingFlags flags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            Type type = instance.GetType();

            FieldInfo field = type.GetField(name, flags);
            if (field != null)
            {
                field.SetValue(instance, value);
                return;
            }

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null)
            {
                prop.SetValue(instance, value);
                return;
            }

            throw new Exception($"Field/property '{name}' not found on {type.FullName}");
        }
    }
}
