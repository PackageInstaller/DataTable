using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Server;

public class CoroutineManager : MonoBehaviour
{
	private static CoroutineManager _instance;

	private Dictionary<string, Coroutine> _activeCoroutines = new Dictionary<string, Coroutine>();

	public static CoroutineManager Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("CoroutineManager");
				_instance = gameObject.AddComponent<CoroutineManager>();
				Object.DontDestroyOnLoad(gameObject);
			}
			return _instance;
		}
	}

	public void StartCoroutine(string coroutineName, IEnumerator routine)
	{
		if (_activeCoroutines.ContainsKey(coroutineName))
		{
			StopCoroutine(coroutineName);
		}
		Coroutine value = StartCoroutine(WrapCoroutine(coroutineName, routine));
		_activeCoroutines.set_Item(coroutineName, value);
	}

	public new void StopCoroutine(string coroutineName)
	{
		if (_activeCoroutines.TryGetValue(coroutineName, out var value))
		{
			StopCoroutine(value);
			_activeCoroutines.Remove(coroutineName);
		}
	}

	public new void StopAllCoroutines()
	{
		foreach (Coroutine value in _activeCoroutines.Values)
		{
			StopCoroutine(value);
		}
		_activeCoroutines.Clear();
	}

	public bool IsCoroutineRunning(string coroutineName)
	{
		return _activeCoroutines.ContainsKey(coroutineName);
	}

	private IEnumerator WrapCoroutine(string coroutineName, IEnumerator routine)
	{
		yield return routine;
		_activeCoroutines.Remove(coroutineName);
	}
}
