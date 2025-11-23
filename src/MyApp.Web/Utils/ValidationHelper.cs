using System;
using System.Collections.Generic;
using System.Reflection;

namespace MyApp.Web.Utils
{
    public class ValidationRule
    {
        public string Field { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public Func<object?, bool> Validate { get; set; } = _ => true;
    }

    public static class ValidationHelper
    {
        public static Dictionary<string, string> Validate<T>(T obj, List<ValidationRule> rules)
        {
            var errors = new Dictionary<string, string>();
            foreach (var rule in rules)
            {
                var prop = typeof(T).GetProperty(rule.Field, BindingFlags.Public | BindingFlags.Instance);
                var value = prop?.GetValue(obj);
                if (!rule.Validate(value))
                {
                    errors[rule.Field] = rule.ErrorMessage;
                }
            }
            return errors;
        }
    }
}