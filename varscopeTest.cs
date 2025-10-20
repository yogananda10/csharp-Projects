using System;
class Myclass
{
	public int i=10;
	public static int s= 20;
	
}
class varscopeTest{
	static void Main()
	{
			Myclass mc = new Myclass();
			Console.WriteLine("instance var'i':"+mc.i);
			Console.WriteLine("static var 's'"+Myclass.s);
		
	}
		

}