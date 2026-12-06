using System.Collections;
using UnityEngine;

namespace HotCSharpProject;

public class TestCoroutine
{
	public static void RunTest()
	{
	}

	private static IEnumerator Coroutine()
	{
		Debug.Log("开始协程,t=" + Time.time);
		yield return new WaitForSeconds(3f);
		Debug.Log("等待了3秒,t=" + Time.time);
	}
}
