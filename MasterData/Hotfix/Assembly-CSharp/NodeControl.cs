using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class NodeControl : MonoBehaviour
{
	public string Name;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__NodeControl>(sigWorldNodeControl);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__NodeControl>(sigWorldNodeControl);
	}

	private void sigWorldNodeControl(string in_name, bool in_enable)
	{
		if (!string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(in_name) && Name == in_name)
		{
			gameObject.SetActive(in_enable);
		}
	}
}
