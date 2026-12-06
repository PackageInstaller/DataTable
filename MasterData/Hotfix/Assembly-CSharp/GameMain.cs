using System.Collections;
using Framework.Helper;
using UnityEngine;

public abstract class GameMain : MonoBehaviour
{
	public abstract Camera MainCamera { get; }

	public abstract Camera LastCamera { get; }

	public abstract Camera[] Cameras { get; }

	public static Coroutine RunTask(IEnumerator task)
	{
		return MonoSingleton<GameMain>.Get()?.StartCoroutine(task);
	}

	public static void StopTask(string taskName)
	{
		MonoSingleton<GameMain>.Get()?.StopCoroutine(taskName);
	}

	public static void StopTask(IEnumerator task)
	{
		MonoSingleton<GameMain>.Get()?.StopCoroutine(task);
	}

	public static void StopTask(Coroutine task)
	{
		MonoSingleton<GameMain>.Get()?.StopCoroutine(task);
	}

	public static void StopTasks()
	{
		MonoSingleton<GameMain>.Get()?.StopAllCoroutines();
	}
}
