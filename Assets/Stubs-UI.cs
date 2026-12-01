// ============================================================================
// STUBS TEMPORAIRES UnityEngine.UI - À REMPLACER par le vrai module UI.
//
// Unity 6000 ne référence pas UnityEngine.UIModule par défaut dans
// Assembly-CSharp (projet migré de 2017). Ces stubs permettent de faire
// compiler MenuManager (qui utilise Text / Dropdown / InputField / Slider).
//
// Quand vous aurez réinstallé le vrai Mirror et rebranché les références UI
// dans l'inspecteur, SUPPRIMEZ ce fichier pour éviter les ambiguïtés avec
// le vrai UnityEngine.UI.
// ============================================================================
using System.Collections.Generic;

namespace UnityEngine.UI
{
    public class Graphic : Component
    {
        public Color color { get; set; }
    }

    public class Text : Graphic
    {
        public string text { get; set; }
        public Font font { get; set; }
        public int fontSize { get; set; }
    }

    public class Dropdown : Component
    {
        public Text captionText { get; set; }
        public int value { get; set; }

        public void ClearOptions() { }
        public void AddOptions(List<OptionData> options) { }

        public class OptionData
        {
            public string text;
            public OptionData(string text) { this.text = text; }
        }
    }

    public class InputField : Component
    {
        public string text { get; set; }
    }

    public class Slider : Component
    {
        public float value { get; set; }
    }
}
