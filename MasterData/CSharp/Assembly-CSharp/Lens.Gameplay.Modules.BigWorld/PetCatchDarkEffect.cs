using System;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchDarkEffect : ICatchEffectt
{
	[Rename("压暗")]
	public GameObject root;

	public Animator animator;

	[Rename("压暗循环")]
	public string darkLoop;

	[Rename("压暗结束")]
	public string darkEnd;

	public void Init()
	{
		root.SetActive(value: false);
	}

	public void Stop()
	{
	}

	public void Start()
	{
		root.SetActive(value: false);
		root.SetActive(value: true);
		animator.Play(darkLoop, 0, 0f);
	}

	public void End()
	{
		if (root.activeSelf)
		{
			animator.SetTrigger(darkEnd);
		}
	}

	public void EndImmediately()
	{
		root.SetActive(value: false);
	}
}
