using System;
using UnityEngine;

namespace HotCSharpProject;

public class TestDelegate
{
	private static TestDelegateMethod delegateMethod;

	private static TestDelegateFunction delegateFunc;

	private static Action<string> delegateAction;

	public static void Initialize()
	{
		delegateMethod = Method;
		delegateFunc = Function;
		delegateAction = Action;
	}

	public static void RunTest()
	{
		delegateMethod(123);
		string text = delegateFunc(456);
		Debug.Log("!! TestDelegate.RunTest res = " + text);
		delegateAction("rrr");
	}

	public static void Initialize2()
	{
		DelegateDemo.TestMethodDelegate = Method;
		DelegateDemo.TestFunctionDelegate = Function;
		DelegateDemo.TestActionDelegate = Action;
	}

	public static void RunTest2()
	{
		DelegateDemo.TestMethodDelegate(123);
		string text = DelegateDemo.TestFunctionDelegate(456);
		Debug.Log("!! TestDelegate.RunTest2 res = " + text);
		DelegateDemo.TestActionDelegate("rrr");
	}

	private static void Method(int a)
	{
		Debug.Log("!! TestDelegate.Method, a = " + a);
	}

	private static string Function(int a)
	{
		return a.ToString();
	}

	private static void Action(string a)
	{
		Debug.Log("!! TestDelegate.Action, a = " + a);
	}
}
