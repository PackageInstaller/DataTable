using System.Text;

public class CommandLineModuleExample : CommandLineModule
{
	private void Start()
	{
		commands.Add("example", SomeMethod);
		commands.Add("printargs", PrintArgs);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("example");
		stringBuilder.Append("printargs string:messageToPrint");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void SomeMethod(string[] p1)
	{
		Debug.Log("SomeMethod() was called");
		CommandLineCore.Print("This is an example message.");
	}

	private void PrintArgs(string[] p1)
	{
		for (int i = 0; i < p1.Length; i++)
		{
			CommandLineCore.Print(p1[i]);
		}
	}
}
