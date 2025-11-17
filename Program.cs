Console.Write("Metni daxil et: ");
string str =Console.ReadLine();

/*//Task1
Console.WriteLine("-------------------------------------------------------------------");
int length = str.Length;
Console.WriteLine($"{str}-in uzunlugu: {length}");
*/

/*//Task2
Console.WriteLine("-------------------------------------------------------------------");
string strBoyuk = str.ToUpper();
Console.WriteLine($"{str}-ni Boyuk herflerle yaz: {strBoyuk}");
*/

/*//Task3
Console.WriteLine("-------------------------------------------------------------------");
string strKicik=str.ToLower();
Console.WriteLine($"{str}-ni Kicik herflerle yaz: {strKicik}");
*/

/*//Task4
Console.WriteLine("-------------------------------------------------------------------");
Console.Write("Bir soz yaz onun metnde olub olmadigini deyim:");
string soz=Console.ReadLine();
bool FT = str.Contains(soz);
Console.WriteLine($"{str}-de {soz} var?: {FT}");
*/

/*//Task5
Console.WriteLine("-------------------------------------------------------------------");
Console.Write("Soz yaz sene onun necenci indexde oldugunu deyim: ");
string indexsoz=Console.ReadLine();
int index = str.IndexOf(indexsoz);
Console.WriteLine($"{indexsoz}-le baslayan soz necenci indexdendi: {index}");
*/

/*//Task6
Console.WriteLine("-------------------------------------------------------------------");
string strTrim=str.Trim();
Console.WriteLine($"{str}-i trimle: {strTrim}");
*/

/*//Task7
Console.WriteLine("-------------------------------------------------------------------");
Console.WriteLine("Metnde kesmek istediyin yerinb baslangic indexsini ve uzunlugunu daxil et: ");
int ind = Convert.ToInt32(Console.ReadLine());
int uzunlug = Convert.ToInt32(Console.ReadLine());
string parca=str.Substring(ind,uzunlug);
Console.WriteLine($"{str}-den {ind}-ci indexden, {uzunlug}-sinvol qeder ayir: {parca}");
*/

/*//Task8
Console.WriteLine("-------------------------------------------------------------------");
string newStr = str.Replace(" ", "-");
Console.WriteLine($"{str}-deki butun bosluqlari '-' ile evez et: {newStr}");
*/

/*//Task9
Console.WriteLine("-------------------------------------------------------------------");
string[] vergul=str.Split(',');
Console.WriteLine($"{str}-i vergullere gore massive yig:");
foreach(string v in vergul)
{
    Console.WriteLine(v);
}
*/

/*//Task10
Console.WriteLine("-------------------------------------------------------------------");
string newStrB = str.Substring(0,1).ToUpper() + str.Substring(1, str.Length-1);
Console.WriteLine($"{str}-ilk herfi boyukle yaz: {newStrB}");
*/