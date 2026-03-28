using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DynamicTaskLoader.attributes
{
    public enum Difficulty
    {
        EASY, NORMAL, HARD
    }
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class TaskMarker : Attribute
    {
        public string Name { get { return _name; } }
        public Difficulty Difficulty { get { return _difficulty; } }

        private string _name;
        private Difficulty _difficulty;

        public TaskMarker(string name, Difficulty difficulty){
            _name = name;
            _difficulty = difficulty;
        }
    }
}
