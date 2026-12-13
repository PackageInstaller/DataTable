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

	private void SomeMethod(string[] _1)
	{
		Debug.Log("SomeMethod() was called");
		CommandLineCore.Print("This is an example message.");
	}

	private void PrintArgs(string[] _1)
	{
		for (int i = 0; i < _1.Length; i++)
		{
			CommandLineCore.Print(_1[i]);
		}
	}
}
