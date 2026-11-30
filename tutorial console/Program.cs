using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace tutorial_console
{
    //make ToLower().StartsWith("y")
    internal class MyClass
    {
        public string SelectItem { get; set; }
        public string ConfiremExit  { get; set; }
        public string ActiveWindo { get; set; }
        public string SuccessfyllyCancel { get; set; }
        public string CancelExit { get; set; }
        public string SearchTableMessage { get; set; }
        public string Colume { get; set; }
        public string Total { get; set; }
        public string Empty { get; set; }
        public string Id { get; set; }
        public string HelpMessage { get; set; }
        public string TableTitlt { get; set; }
        public string option { get; set; }
        public string state { get; set; }
        public string ConfiremMessage { get; set; }
        public string TitleResultCulc { get; set; }
        public string NavMessage { get; set; }
        public string FoundCulcMessage { get; set; }
        public string ClearMessage { get; set; }
        public string MinimizeMessage { get; set; }
        public string MaximizeMessage { get; set; }
        public string NumberMessage { get; set; }
        public string OperatorMessage { get; set; }
        public string SuccessfullyMessage { get; set; }
        public string CancelMessage { get; set; }
        public string ValueChangeMessage { get; set; }
        public string NullMessage { get; set; }
        public string DeleteMessage { get; set; }
        public string AgreeConfiremMessage { get; set; }
        public string NullTotal { get; set; }
        public List<string> AddSearchculc { get; set; }

        public string getSelectItem()
        {
            return SelectItem;
        }
        public string getLabel()
        {
            return getOption() == "confirem" ? getAgreeConfiremMessage() : getOption() == "operation" ? getOperatorMessage() : getNumberMessage();
        }
        public string getActiveWindo()
        {
            return ActiveWindo;
        }
        public string getConfiremExit ()
        { 
            return ConfiremExit;
        }
        public string getSuccessfyllyCancel()
        {
            return SuccessfyllyCancel;
        }
        public string getCancelExit()
        {
            return CancelExit;
        }
        public string getColume() {
            return Colume;
        }
        public string getTotal(){
            return Total;
        }
        public string getEmpty(){
            return Empty;
        }
        public string getId(){
            return Id;
        }
        public string getSearchTableMessage()
        {
            return SearchTableMessage;
        }
        public string getNullTotal()
        {
            return NullTotal;
        }
        public string getAgreeConfiremMessage()
        {
            return AgreeConfiremMessage;
        }

        public string getSuccessfullyMessage()
        {
            return SuccessfullyMessage;
        }
        public string getDeleteMessage()
        {
            return DeleteMessage;
        }
      
        public string getCancelMessage()
        {
            return CancelMessage;
        }
        public string getValueChangeMessage()
        {
            return ValueChangeMessage;
        }
        public string getNullMessage()
        {
            return NullMessage;
        }
        public string getNumberMessage()
        {
            return NumberMessage;
        }
        public string getOperatorMessage()
        {
            return OperatorMessage;
        }
        public string getMinimizeMessage()
        {
            return MinimizeMessage;
        }
        public string getMaximizeMessage()
        {
            return MaximizeMessage;
        }
        public string getTitleResultCulc()
        {
            return TitleResultCulc;
        }
        public string getTableTitlt()
        {
            return TableTitlt;
        }
        public void setTableTitlt(string tableTile)
        {
            TableTitlt = tableTile;
        }
        public string getMessageHelp()
        {
            return HelpMessage;
        }
        public void setMessageHelp(string message)
        {
            HelpMessage = message;
        }
        public string getConfiremMessage()
        {
            return ConfiremMessage;
        }
        public string getNavMessage()
        {
            return NavMessage;
        }
        public string getFoundCulcMessage()
        {
            return FoundCulcMessage;
        }
        public string getClearMessage()
        {
            resetCulc();
            return ClearMessage;
        }
        public List<string> getAddsearch()
        {
            return AddSearchculc;
        }
        public string getOption()
        {
            return option;
        }
        public void setOption(string myOption)
        {
            option = myOption;
        }
        public bool resetCulc()
        {
            option = "number";
            string id = state == "edit"?AddSearchculc.First():NullTotal;
            AddSearchculc.Clear(); 
            AddSearchculc.Add(id);
            AddSearchculc.Add(NullTotal);
            return true;
        }
        public List<string> setCulc(List<string> culc)
        {
            AddSearchculc = culc;
            return AddSearchculc;
        }
        public void setState(string state)
        {
            this.state = state;
        }
        public string getState()
        {
            return this.state;
        }

        public string getFirst()
        {
            setOption("operation");
            return AddSearchculc.First();
        }
        public string makeId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 3);
        }
        public List<string> getAddsearch2()
        {
            var temp = AddSearchculc.ToList();
            resetCulc();
            return temp;
        }
        public string getTitleTable() 
        {
            return getOption() == "confirem" ? getConfiremMessage() : getTableTitlt();
        }
    }
    class Style
    {
        public string DataTable { get; set; }
        public string TitleTable { get; set; }
        public string Table { get; set; }
        public string Confirem { get; set; }
        public string Value { get; set; }
        public string Operator { get; set; }
        public string Nav { get; set; }
        public string Message { get; set; }
        public string ShepSlash { get; set; }
        public string ShepDash { get; set; }

        public ConsoleColor getDataTable()
        {
            return GetColor(DataTable);
        }
        public ConsoleColor getTitleTable()
        {
            return GetColor(TitleTable);
        }
        public ConsoleColor getTable()
        {
            return GetColor(Table);
        }
        public ConsoleColor getConfirem()
        {
            return GetColor(Confirem);
        }
        public ConsoleColor getValue()
        {
            return GetColor(Value);
        }
        public ConsoleColor getOperator()
        {
            return GetColor(Operator);
        }
        public ConsoleColor getNav()
        {
            return GetColor(Nav);
        }
        public ConsoleColor getMessage()
        {
            return GetColor(Message);
        }
        public string getShepSlash()
        {
            return ShepSlash;
        }
        public string getShepDash()
        {
            return ShepDash;
        }
        public ConsoleColor GetColor(string mcolor)
        {
            switch (mcolor)
            {
                case "blue": return ConsoleColor.Blue;
                case "red": return ConsoleColor.Red;
                case "green": return ConsoleColor.Green;
                case "yellow": return ConsoleColor.Yellow;
                case "cyan": return ConsoleColor.Cyan;
                case "magenta": return ConsoleColor.Magenta;
                case "white": return ConsoleColor.White;
                case "black": return ConsoleColor.Black;
                case "gray": return ConsoleColor.Gray;
                case "darkblue": return ConsoleColor.DarkBlue;
                case "darkred": return ConsoleColor.DarkRed;
                case "darkgreen": return ConsoleColor.DarkGreen;
                case "darkyellow": return ConsoleColor.DarkYellow;
                case "darkcyan": return ConsoleColor.DarkCyan;
                case "darkmagenta": return ConsoleColor.DarkMagenta;
                case "darkgray": return ConsoleColor.DarkGray;
                default: return ConsoleColor.White;
            }
            
        }
    }
    internal class Program
    {
        static MyClass SearchCulc;
        static MyClass AddCulc;
        static MyClass EditCulc;
        static MyClass CulcClass;
        static Style MyStyle;
        static JsonNode json = JsonNode.Parse(File.ReadAllText("data.json"));
        static string number = "search";
        static string DbName = "admin";
        static string language = json[DbName]["language"].GetValue<string>();
        static MyClass saveObj()
        {
            if (CulcClass == null || CulcClass.getState() == "search")
                return (SearchCulc = CulcClass ?? Program.initCulcClass());
            else if (CulcClass.getState() == "edit")
                return(EditCulc = CulcClass);
            else //if (CulcClass.getState() == "add")
                return(AddCulc = CulcClass);
        }
        static void Main(string[] args)
        {
            string style = json[DbName]["style"].GetValue<string>();
            List<List<string>> myculc = json[DbName]["culc"].AsObject().Select(x => x.Value.Deserialize<List<string>>().Prepend(x.Key).ToList()).ToList();
            MyStyle = json[DbName][style].Deserialize<Style>();
            do
            {

                if (CulcClass == null && saveObj() == (CulcClass = SearchCulc) ||
                    number == "add" && CulcClass.getState() != "add" && saveObj() != (CulcClass = (AddCulc ?? Program.initCulcClass())) ||
                    number == "search" && CulcClass.getState() != "search" && saveObj() != (CulcClass = SearchCulc)||
                    number == "edit" && CulcClass.getState() != "edit" && EditCulc != null && saveObj() != (CulcClass = EditCulc)||
                    CulcClass.getOption() == "confirem" && CulcClass.getState() == "search" && number == "e" && EditCulc?.getAddsearch().First() != SearchCulc.getAddsearch().First() && saveObj() != (CulcClass = Program.initEdit(SearchCulc.getAddsearch2()))||
                    CulcClass.getOption() == "confirem" && CulcClass.getState() == "search" && number == "e" && saveObj() != (CulcClass = Program.initEdit(SearchCulc.getAddsearch2())))
                
                    PrintColorLine(number == "e" ? SearchCulc.getSuccessfullyMessage() : CulcClass.getNavMessage(), number == "e" ? MyStyle.getMessage() : MyStyle.getNav());
                

                //if (CulcClass == null && (SearchCulc = MyClass.initCulcClass(json[DbName][language][number])) == (CulcClass = SearchCulc)||
                //    CulcClass.getState() == "search" && (SearchCulc = CulcClass) == null ||//false
                //    CulcClass.getState() == "edit" && (EditCulc = CulcClass) == null ||//false
                //    CulcClass.getState() == "add" && (AddCulc = CulcClass) == null ||//false

                //    number == "add" && (CulcClass = AddCulc?? MyClass.initCulcClass(json[DbName][language][number])) != null ||
                //    number == "search" && (CulcClass = SearchCulc) != null||
                //    number == "edit" && EditCulc != null && (CulcClass = EditCulc ?? MyClass.initEdit(json[DbName][language], SearchCulc.getAddsearch2())) != null

                //    || number == "search" || number == "edit" && EditCulc != null)
                //{
                //    PrintColorLine(number == "e" ? SearchCulc.getSuccessfullyMessage() : CulcClass.getNavMessage(), number == "e" ? MyStyle.getMessage() : MyStyle.getNav());
                //}
                //make search by total use max min function
                //show table culc
                else if (number == "lee" || CulcClass.getState() == "search" && myculc.Exists(x => number.StartsWith("<") && int.TryParse(number.Substring(1), out int val) && int.TryParse(x.Last(), out int val2) && val2 < int.Parse(number.Substring(1)) || number.StartsWith(">") && int.TryParse(number.Substring(1), out int val3) && int.TryParse(x.Last(), out int val4) && val4 > int.Parse(number.Substring(1))))
                    showTable(number == "lee" ? myculc : (myculc.FindAll(x => number.StartsWith("<") && int.TryParse(number.Substring(1), out int val) && int.TryParse(x.Last(), out int val2) && val2 < int.Parse(number.Substring(1)) || number.StartsWith(">") && int.TryParse(number.Substring(1), out int val3) && int.TryParse(x.Last(), out int val4) && val4 > int.Parse(number.Substring(1))).ToList()), number == "lee" ? CulcClass.getTitleResultCulc() : (number.StartsWith("<") ? CulcClass.getMinimizeMessage() : CulcClass.getMaximizeMessage()));


                //make help and edit and test change value and edit == null
                else if (CulcClass.getOption() == "confirem" && CulcClass.getState() == "search" && number == "e" && EditCulc.getAddsearch().First() == SearchCulc.getFirst() || number == "add" && CulcClass?.getState() == "add" || number == "search" && CulcClass?.getState() == "search" || number == "edit" && CulcClass?.getState() == "edit" || CulcClass.getState() == "search" && number.StartsWith("<") || CulcClass.getState() == "search" && number.StartsWith(">") || number == "exit" || number == "clear" || number == "help" || number == "edit" && EditCulc == null || CulcClass.getState() == "edit" && CulcClass.getOption() == "operation" && number == "=" && myculc.Exists(x => x.SequenceEqual(CulcClass.getAddsearch())))
                    PrintColorLine(CulcClass.getState() == "search" && number == "e"? CulcClass.getSelectItem() : number == "add" && CulcClass?.getState() == "add" || number == "search" && CulcClass?.getState() == "search" || number == "edit" && CulcClass?.getState() == "edit"? CulcClass.getActiveWindo() : CulcClass.getState() == "search" && number.StartsWith("<") || CulcClass.getState() == "search" && number.StartsWith(">") ? CulcClass.getSearchTableMessage() : number == "exit" ? CulcClass.getCancelExit() : number == "clear" ? CulcClass.getClearMessage() : (number == "help" ? CulcClass.getMessageHelp() : (number == "edit" ? CulcClass.getNullMessage() : CulcClass.getValueChangeMessage())), MyStyle.getMessage());



                else if (CulcClass.getOption() == "confirem" && number == "d" && EditCulc != null && EditCulc.getAddsearch().First() == CulcClass.getAddsearch().First() && json[DbName]["culc"].AsObject().Remove(CulcClass.getAddsearch2().First()) && (EditCulc = null) == null ||
                    CulcClass.getOption() == "confirem" && number == "d" && json[DbName]["culc"].AsObject().Remove(CulcClass.getAddsearch2().First()) ||
                    CulcClass.getOption() == "confirem" && number == "y" && CulcClass.getState() == "add" && (json[DbName]["culc"].AsObject()[CulcClass.makeId()] = JsonSerializer.SerializeToNode(CulcClass.getAddsearch2().Skip(1))) != null ||
                    CulcClass.getOption() == "confirem" && number == "y" && CulcClass.getState() == "edit" && CulcClass.getAddsearch().First() == SearchCulc.getAddsearch().First() && SearchCulc.resetCulc() && (json[DbName]["culc"].AsObject()[CulcClass.getFirst()] = JsonSerializer.SerializeToNode(CulcClass.getAddsearch().Skip(1))) != null ||
                    CulcClass.getOption() == "confirem" && number == "y" && CulcClass.getState() == "edit" && (json[DbName]["culc"].AsObject()[CulcClass.getFirst()] = JsonSerializer.SerializeToNode(CulcClass.getAddsearch().Skip(1))) != null)

                {
                    PrintColorLine(number == "d" ? CulcClass.getDeleteMessage() : CulcClass.getSuccessfullyMessage(), MyStyle.getMessage());
                    File.WriteAllText("data.json", json.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
                    json = JsonNode.Parse(File.ReadAllText("data.json"));
                    myculc = json[DbName]["culc"].AsObject().Select(x => x.Value.Deserialize<List<string>>().Prepend(x.Key).ToList()).ToList();
                    showTable(myculc, CulcClass.getTitleResultCulc());
                }
                else if (CulcClass.getOption() == "confirem" && number != "y")
                {
                    CulcClass.setOption("operation");
                    PrintColorLine(CulcClass.getCancelMessage(), MyStyle.getMessage());
                }

               
                else if (CulcClass.getState() == "search" && number.StartsWith("&") && myculc.Exists(x => x.First() == number.Substring(1)) || CulcClass.getState() != "search" && CulcClass.getOption() == "operation" && number == "=" && CulcClass.getAddsearch().Count >= 5)
                    CulcClass.setOption("confirem");
                else
                {
                    CulcClass.setOption(CulcClass.getOption() == "number" ? "operation" : "number");
                    CulcClass.getAddsearch().Insert(CulcClass.getAddsearch().Count - 1, number);
                    try
                    {
                        CulcClass.getAddsearch()[CulcClass.getAddsearch().Count - 1] = CulcClass.getState() == "search" || CulcClass.getAddsearch().Count == 3 || CulcClass.getOption() == "number" ? CulcClass.getNullTotal() : new DataTable().Compute(CulcClass.getAddsearch().GetRange(1, CulcClass.getAddsearch().Count - 2).Aggregate((a, b) => a + b), null).ToString();
                    }
                    catch { }
                    if (CulcClass.getState() == "search" && myculc.Exists(x => CulcClass.getAddsearch().Count <= x.Count && x.GetRange(1, CulcClass.getAddsearch().Count - 2).SequenceEqual(CulcClass.getAddsearch().GetRange(1, CulcClass.getAddsearch().Count - 2))))
                        showTable(myculc.FindAll(x => CulcClass.getAddsearch().Count <= x.Count && x.GetRange(1, CulcClass.getAddsearch().Count - 2).SequenceEqual(CulcClass.getAddsearch().GetRange(1, CulcClass.getAddsearch().Count - 2))), CulcClass.getFoundCulcMessage());
                    else if (CulcClass.getState() == "search")
                        PrintColorLine(CulcClass.getSearchTableMessage(), MyStyle.getMessage());
                }

                showTable(CulcClass.getOption() == "confirem" && CulcClass.getState() == "search" && number.StartsWith("&") ? CulcClass.setCulc(myculc.Find(x => x.First() == number.Substring(1)).ToList()) : CulcClass.getAddsearch(), CulcClass.getTitleTable());
                PrintColor(CulcClass.getLabel(), CulcClass.getOption() == "confirem" ? MyStyle.getConfirem() : (CulcClass.getOption() == "operation" ? MyStyle.getValue() : MyStyle.getOperator()));
            } while ((number = Console.ReadLine()) != "exit" || PrintColor(CulcClass.getConfiremExit(), MyStyle.getConfirem()) && Console.ReadLine().ToLower() != "y");

            PrintColorLine(CulcClass.getSuccessfyllyCancel(), MyStyle.getMessage());
        }

        public static MyClass initEdit(List<string> list)
        {
            var instance = json[DbName][language]["edit"].Deserialize<MyClass>();
            instance.setCulc(list);
            return instance;
        }
        public static MyClass initCulcClass()
        {
            return json[DbName][language][number].Deserialize<MyClass>();
        }
        static bool PrintColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
            return true;
        }
        static void PrintColorLine(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        static void showTable<T>(T culc2, string title)
        {
            List<List<string>> culc = new List<List<string>> {
                new List<string> { CulcClass.getId(), CulcClass.getTotal() },
            };
            if (typeof(T) == typeof(List<string>))
                culc.Add(((List<string>)(object)culc2).ToList());
            else
                culc.AddRange(((List<List<string>>)(object)culc2).Select(x=>x.ToList()));
            int count = culc.Max(num => num.Count),
                word = Math.Max(Math.Max(CulcClass.getColume().Length, CulcClass.getEmpty().Length), culc.SelectMany(x => x).Max(x => x.Length)),
                lineSize = ((word * count) + count);
            displayLine(lineSize, MyStyle.getTitleTable(), MyStyle.getTable(), title);
            for (int v = 0; v < culc.Count; v++)
            {
                culc[v].InsertRange(culc[v].Count - 1, Enumerable.Repeat(v == 0 ? CulcClass.getColume() : CulcClass.getEmpty(), count - culc[v].Count));
                for (int i = 0; i < count; i++)
                {
                    if (culc[v][i].Length < word)
                    {
                        int abc = word - culc[v][i].Length;
                        for (int j = 0; j < abc; j++)
                            culc[v][i] += " ";
                    }
                    PrintColor(MyStyle.getShepSlash(), MyStyle.getTable());
                    PrintColor(culc[v][i], MyStyle.getDataTable());
                }
                displayLine(lineSize, MyStyle.getTable(), MyStyle.getTable(), MyStyle.getShepSlash());
            }
        }
        static void displayLine(int count, ConsoleColor color1, ConsoleColor color2, string title) 
        {
            PrintColorLine(title, color1);
            for (int x = -1; x < count; x++)
                PrintColor(MyStyle.getShepDash(), color2);
            Console.WriteLine();
        }
        
    }
}