using Microsoft.AspNetCore.Components;
using System.Xml;

namespace FMV_Standard.Shared
{
    public class Function
    {
        private string _label;
        private string _fnStyle;
        private string _FunctionType;
        public Function(XmlNode fn)
        {
            this.IDNr = fn.SelectSingleNode("IDNr")!.InnerText;
            this.x = double.Parse(fn.SelectSingleNode("@x")?.Value ?? "120");
            this.y = double.Parse(fn.SelectSingleNode("@y")?.Value ?? "120");
            _fnStyle = fn.SelectSingleNode("@fnStyle")?.Value ?? "0";
            _FunctionType = fn.SelectSingleNode("FunctionType")?.InnerText ?? "2";
            _label = fn.SelectSingleNode("IDName")?.InnerText ?? "";
            this.orphans = int.Parse(fn.SelectSingleNode("@orphans")?.Value ?? "0");
            this.isInput = fn.SelectSingleNode("@isInput")?.Value ?? "false";
            this.fnColorStyle = fn.SelectSingleNode("@style")?.Value ?? "";
            this.fnColorValue = fn.SelectSingleNode("@color")?.Value ?? "";
            options = fnStyle + ":" + FunctionType + ":";
            this.profileFn = fn.SelectSingleNode("@profileFn")?.Value ?? "";
            this.profileI = fn.SelectSingleNode("@profileI")?.Value ?? "";
            this.profileP = fn.SelectSingleNode("@profileP")?.Value ?? "";
            this.profileR = fn.SelectSingleNode("@profileR")?.Value ?? "";
            this.profileC = fn.SelectSingleNode("@profileC")?.Value ?? "";
            this.profileT = fn.SelectSingleNode("@profileT")?.Value ?? "";
        }
        public string options { get; set; }
        public string IDNr { get; set; }
        public int orphans { get; set; }
        public string isInput { get; set; }
        public string fnColorStyle { get; set; }
        public string fnColorValue { get; set; }
        public double x { get; set; }
        public double y { get; set; }
        public string fmiType { get; set; } = "";
        public string profileFn { get; set; }
        public string profileI { get; set; }
        public string profileP { get; set; }
        public string profileR { get; set; }
        public string profileC { get; set; }
        public string profileT { get; set; }
        public double startX { get; set; } = 0;
        public double startY { get; set; } = 0;
        public bool dragFn { get; set; } = false;
        public string fnClass { get; set; } = "fn-point";
        public string fnStyle
        {
            get { return _fnStyle; }
            set
            {
                _fnStyle = value;
                options = _fnStyle + ":" + _FunctionType + ":";
            }
        }
        public string FunctionType
        {
            get { return _FunctionType; }
            set
            {
                _FunctionType = value;
                options = _fnStyle + ":" + _FunctionType + ":";
            }
        }
        public string label
        {
            get { return _label; }
            set
            {
                _label = value;
            }
        }
        public List<string> ReturnTextLines(int length)
        {
            var textLines = new List<string>();
            string[] textWords = _label.Split(" ");
            int tL = 0;
            textLines.Add("");
            int lL = length;
            foreach (string tWord in textWords)
            {
                var doTWord = tWord;
                if (doTWord.StartsWith(Environment.NewLine))
                {
                    textLines.Add("");
                    tL++;
                    lL = length;
                    doTWord = tWord.Replace(Environment.NewLine, "");
                }
                if (doTWord.Contains(Environment.NewLine) && !doTWord.EndsWith(Environment.NewLine))
                {
                    if (lL < length)
                    {
                        textLines[tL] += " ";
                    }
                    string[] splitLines = doTWord.Split(Environment.NewLine);
                    int sLi = 0;
                    foreach (string splitWord in splitLines)
                    {
                        doTWord = splitWord;
                        if (sLi < splitLines.Length - 1)
                        {
                            textLines[tL] += splitWord;
                            textLines.Add("");
                            tL++;
                            lL = length;
                        }
                        sLi++;
                    }
                }
                if (doTWord.Length <= lL)
                {
                    if (lL < length)
                    {
                        textLines[tL] += " ";
                    }
                    textLines[tL] += doTWord;
                    lL -= doTWord.Length;
                    if (doTWord.EndsWith(Environment.NewLine))
                    {
                        textLines.Add("");
                        tL++;
                        lL = length;
                    }
                }
                else if (doTWord.Length > length)
                {
                    string tempWord = doTWord;
                    while (tempWord.Length > 0)
                    {
                        textLines.Add("");
                        tL++;
                        lL = length;
                        string addWord = tempWord.Substring(0, Math.Min(length + 1, tempWord.Length));
                        textLines[tL] += addWord;
                        lL -= addWord.Length;
                        tempWord = tempWord.Substring(addWord.Length);
                    }
                }
                else
                {
                    textLines.Add("");
                    tL++;
                    textLines[tL] += doTWord;
                    lL = length - doTWord.Length;
                }
            }
            return textLines;
        }
    }
}