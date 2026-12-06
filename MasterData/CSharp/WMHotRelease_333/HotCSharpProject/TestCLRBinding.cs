namespace HotCSharpProject;

public class TestCLRBinding
{
	public static void RunTest()
	{
		for (int i = 0; i < 100000; i++)
		{
			CLRBindingTestClass.DoSomeTest(i, i);
		}
	}
}
