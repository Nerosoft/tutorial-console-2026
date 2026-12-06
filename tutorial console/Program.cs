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
        public string agree { get; set; }
        public string keynav { get; set; }
        public string SelectItem { get; set; }
        public string ClearItem { get; set; }
        public string ClearConsole { get; set; }
        public string StartCulc { get; set; }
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
        //public string state { get; set; }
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

        public bool ClearList()
        {
            AddSearchculc = null;
            return true;
        }
        public string getAgree()
        {
            return agree;
        }
        public string getKeyNav()
        {
            return keynav;
        }
        public string getClearItem()
        {
            return ClearItem;
        }
        public string getClearConsole()
        {
            return ClearConsole;
        }
        public string getStartCulc()
        {
            return StartCulc;
        }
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
        public string getClearMessage(string keyNav)
        {
            resetCulc(keyNav);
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
        public bool resetCulc(string keyNav = null)
        {
            option = "number";
            string id = keynav == keyNav? AddSearchculc.First():NullTotal;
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
        public string getFirst()
        {
            option = "operation";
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
        public void resitOp()
        {
            option = option == "number" ? "operation" : "number";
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
        static JsonNode json = JsonNode.Parse(File.ReadAllText("data.json"));
        public MyClass CulcClass;
        static string DbName = "admin";
        public List<List<string>> myculc;
        public Style MyStyle;
        public string clearconsol { get; set; }
        public string exitapp { get; set; }
        public string acceptexit { get; set; }
        public string acceptedit { get; set; }
        public string acceptdelete { get; set; }
        public string showtable { get; set; }
        public string minvalue { get; set; }
        public string maxvalue { get; set; }
        public string clearlist { get; set; }
        public string undo { get; set; }
        public string help { get; set; }
        public string equal { get; set; }
        public string selectitem { get; set; }
        public MyClass search { get; set; }
        public MyClass add { get; set; }
        public MyClass edit { get; set; }
        public string loop { get; set; }
        public string number;
        public int count;
        public Program()
        {
            number = "start app";
            count = 1;
            MyStyle = json[DbName][json[DbName]["style"].GetValue<string>()].Deserialize<Style>();
            myculc = json[DbName]["culc"].AsObject().Select(x => x.Value.Deserialize<List<string>>().Prepend(x.Key).ToList()).ToList();
        }
        static void Main(string[] args)
        {
            Program prog = json[DbName][json[DbName]["language"].GetValue<string>()].Deserialize<Program>();
            do
              {
                if (prog.number == "start app")
                {
                    prog.CulcClass = prog.search;
                    prog.PrintColorLine(prog.CulcClass.getStartCulc(), prog.MyStyle.getNav());
                }
                else if (prog.number == prog.clearconsol)
                {
                    Console.Clear();
                    prog.PrintColorLine(prog.CulcClass.getClearConsole(), prog.MyStyle.getMessage());
                }
                else if (prog.number == prog.CulcClass.keynav || prog.number == prog.exitapp)
                    prog.PrintColorLine(prog.number == prog.exitapp ? prog.CulcClass.getCancelExit() : prog.CulcClass.getActiveWindo(), prog.MyStyle.getMessage());
                //make first to init object culc class
                else if (prog.number == prog.search.keynav ||
                    prog.number == prog.add.keynav ||
                        prog.number == prog.edit.keynav && prog.edit.getAddsearch() != null ||
                    prog.CulcClass.getOption() == "confirem" && prog.CulcClass.keynav == prog.search.keynav && prog.number == prog.acceptedit && prog.edit.getAddsearch()?.First() != prog.search.getAddsearch().First())
                {
                    if (prog.CulcClass.keynav == prog.search.keynav)
                    {
                        prog.search = prog.CulcClass;
                        if (prog.number == prog.acceptedit)
                            prog.edit.setCulc(prog.search.getAddsearch2());
                    }
                    else if (prog.CulcClass.keynav == prog.edit.keynav)
                        prog.edit = prog.CulcClass;
                    else //if(prog.CulcClass.getState() == prog.add.keynav)
                        prog.add = prog.CulcClass;

                    prog.CulcClass = prog.number == prog.search.keynav ? prog.search : prog.number == prog.add.keynav ? prog.add : prog.edit;
                    prog.PrintColorLine(prog.number == prog.acceptedit ? prog.search.getSuccessfullyMessage() : prog.CulcClass.getNavMessage(), prog.number == prog.acceptedit ? prog.MyStyle.getMessage() : prog.MyStyle.getNav());
                }
                else if (prog.CulcClass.getOption() == "confirem" && prog.number == prog.acceptdelete && prog.edit.getAddsearch() != null && prog.edit.getAddsearch().First() == prog.CulcClass.getAddsearch().First() && json[DbName]["culc"].AsObject().Remove(prog.CulcClass.getAddsearch2().First()) && prog.edit.ClearList() ||
                    prog.CulcClass.getOption() == "confirem" && prog.number == prog.acceptdelete && json[DbName]["culc"].AsObject().Remove(prog.CulcClass.getAddsearch2().First()) ||
                    prog.CulcClass.getOption() == "confirem" && prog.number == prog.CulcClass.getAgree() && prog.CulcClass.keynav == prog.add.keynav && (json[DbName]["culc"].AsObject()[prog.CulcClass.makeId()] = JsonSerializer.SerializeToNode(prog.CulcClass.getAddsearch2().Skip(1))) != null ||
                    prog.CulcClass.getOption() == "confirem" && prog.number == prog.CulcClass.getAgree() && prog.CulcClass.keynav == prog.edit.keynav && prog.CulcClass.getAddsearch().First() == prog.search.getAddsearch().First() && prog.search.resetCulc() && (json[DbName]["culc"].AsObject()[prog.CulcClass.getFirst()] = JsonSerializer.SerializeToNode(prog.CulcClass.getAddsearch().Skip(1))) != null ||
                    prog.CulcClass.getOption() == "confirem" && prog.number == prog.CulcClass.getAgree() && prog.CulcClass.keynav == prog.edit.keynav && (json[DbName]["culc"].AsObject()[prog.CulcClass.getFirst()] = JsonSerializer.SerializeToNode(prog.CulcClass.getAddsearch().Skip(1))) != null)

                {
                    prog.PrintColorLine(prog.number == prog.acceptdelete ? prog.CulcClass.getDeleteMessage() : prog.CulcClass.getSuccessfullyMessage(), prog.MyStyle.getMessage());
                    File.WriteAllText("data.json", json.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
                    json = JsonNode.Parse(File.ReadAllText("data.json"));
                    prog.myculc = json[DbName]["culc"].AsObject().Select(x => x.Value.Deserialize<List<string>>().Prepend(x.Key).ToList()).ToList();
                    prog.showTable(prog.myculc, prog.CulcClass.getTitleResultCulc());
                }
                //    //make search by total use max min function
                //    //show table culc
                else if (prog.number == prog.showtable || prog.CulcClass.keynav == prog.search.keynav && prog.myculc.Exists(x => prog.number.StartsWith(prog.minvalue) && int.TryParse(prog.number.Substring(1), out int val) && int.TryParse(x.Last(), out int val2) && val2 < int.Parse(prog.number.Substring(1)) || prog.number.StartsWith(prog.maxvalue) && int.TryParse(prog.number.Substring(1), out int val3) && int.TryParse(x.Last(), out int val4) && val4 > int.Parse(prog.number.Substring(1))))
                    prog.showTable(prog.number == prog.showtable ? prog.myculc : (prog.myculc.FindAll(x => prog.number.StartsWith(prog.minvalue) && int.TryParse(prog.number.Substring(1), out int val) && int.TryParse(x.Last(), out int val2) && val2 < int.Parse(prog.number.Substring(1)) || prog.number.StartsWith(prog.maxvalue) && int.TryParse(prog.number.Substring(1), out int val3) && int.TryParse(x.Last(), out int val4) && val4 > int.Parse(prog.number.Substring(1))).ToList()), prog.number == prog.showtable ? prog.CulcClass.getTitleResultCulc() : (prog.number.StartsWith(prog.minvalue) ? prog.CulcClass.getMinimizeMessage() : prog.CulcClass.getMaximizeMessage()));

                else if (prog.CulcClass.getOption() == "confirem" && prog.number != prog.CulcClass.getAgree())
                {
                    prog.CulcClass.setOption("operation");
                    prog.PrintColorLine(prog.CulcClass.keynav == prog.search.keynav && prog.number == prog.acceptedit && prog.edit.getAddsearch().First() == prog.search.getAddsearch().First() ? prog.CulcClass.getSelectItem() : prog.CulcClass.getCancelMessage(), prog.MyStyle.getMessage());
                }
                //    //mke print dwone confirem to print cancel confirem if user write clear
                //    //make help and edit and test change value and edit == null
                else if (prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.minvalue) || prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.maxvalue) || prog.number == prog.clearlist || prog.number == prog.help || prog.number == prog.edit.keynav && prog.edit.getAddsearch() == null || prog.CulcClass.keynav == prog.edit.keynav && prog.CulcClass.getOption() == "operation" && prog.number == prog.equal && prog.myculc.Exists(x => x.SequenceEqual(prog.CulcClass.getAddsearch())))
                    prog.PrintColorLine(prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.minvalue) || prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.maxvalue) ? prog.CulcClass.getSearchTableMessage() : prog.number == prog.clearlist ? prog.CulcClass.getClearMessage(prog.CulcClass.keynav) : (prog.number == prog.help ? prog.CulcClass.getMessageHelp() : (prog.number == prog.edit.keynav ? prog.CulcClass.getNullMessage() : prog.CulcClass.getValueChangeMessage())), prog.MyStyle.getMessage());

                else if (prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.selectitem) && prog.myculc.Exists(x => x.First() == prog.number.Substring(1)) || prog.CulcClass.keynav != prog.search.keynav && prog.CulcClass.getOption() == "operation" && prog.number == prog.equal && prog.CulcClass.getAddsearch().Count >= 5)
                    prog.CulcClass.setOption("confirem");
                else if (prog.number == prog.undo && prog.CulcClass.getAddsearch().Count >= 3)
                {
                    prog.CulcClass.resitOp();
                    prog.CulcClass.getAddsearch().RemoveAt(prog.CulcClass.getAddsearch().Count - 2);
                    prog.PrintColorLine(prog.CulcClass.getClearItem(), prog.MyStyle.getMessage());
                }
                else
                {
                    prog.CulcClass.resitOp();
                    prog.CulcClass.getAddsearch().Insert(prog.CulcClass.getAddsearch().Count - 1, prog.number);
                    try
                    {
                        prog.CulcClass.getAddsearch()[prog.CulcClass.getAddsearch().Count - 1] = prog.CulcClass.keynav == prog.search.keynav || prog.CulcClass.getAddsearch().Count == 3 || prog.CulcClass.getOption() == "number" ? prog.CulcClass.getNullTotal() : new DataTable().Compute(prog.CulcClass.getAddsearch().GetRange(1, prog.CulcClass.getAddsearch().Count - 2).Aggregate((a, b) => a + b), null).ToString();
                    }
                    catch { }
                    if (prog.CulcClass.keynav == prog.search.keynav && prog.myculc.Exists(x => prog.CulcClass.getAddsearch().Count <= x.Count && x.GetRange(1, prog.CulcClass.getAddsearch().Count - 2).SequenceEqual(prog.CulcClass.getAddsearch().GetRange(1, prog.CulcClass.getAddsearch().Count - 2))))
                        prog.showTable(prog.myculc.FindAll(x => prog.CulcClass.getAddsearch().Count <= x.Count && x.GetRange(1, prog.CulcClass.getAddsearch().Count - 2).SequenceEqual(prog.CulcClass.getAddsearch().GetRange(1, prog.CulcClass.getAddsearch().Count - 2))), prog.CulcClass.getFoundCulcMessage());
                    else if (prog.CulcClass.keynav == prog.search.keynav)
                        prog.PrintColorLine(prog.CulcClass.getSearchTableMessage(), prog.MyStyle.getMessage());
                }

                prog.showTable(prog.CulcClass.getOption() == "confirem" && prog.CulcClass.keynav == prog.search.keynav && prog.number.StartsWith(prog.selectitem) ? prog.CulcClass.setCulc(prog.myculc.Find(x => x.First() == prog.number.Substring(1)).ToList()) : prog.CulcClass.getAddsearch(), prog.CulcClass.getTitleTable());
                prog.PrintColor(prog.CulcClass.getLabel(), prog.CulcClass.getOption() == "confirem" ? prog.MyStyle.getConfirem() : (prog.CulcClass.getOption() == "operation" ? prog.MyStyle.getValue() : prog.MyStyle.getOperator()));
                prog.count++;
            } while ((prog.number = Console.ReadLine()) != prog.exitapp || prog.PrintColor(prog.CulcClass.getConfiremExit(), prog.MyStyle.getConfirem()) && Console.ReadLine().ToLower() != prog.acceptexit);
            prog.PrintColorLine($"{prog.loop} {prog.count}\n{prog.CulcClass.getSuccessfyllyCancel()}", prog.MyStyle.getMessage());

        }
        bool PrintColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
            return true;
        }
        void PrintColorLine(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public void showTable<T>(T culc2, string title)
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
        public void displayLine(int count, ConsoleColor color1, ConsoleColor color2, string title) 
        {
            PrintColorLine(title, color1);
            for (int x = -1; x < count; x++)
                PrintColor(MyStyle.getShepDash(), color2);
            Console.WriteLine();
        }
        
    }
}