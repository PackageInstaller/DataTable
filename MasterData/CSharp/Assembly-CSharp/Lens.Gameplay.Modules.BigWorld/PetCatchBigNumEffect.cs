using System;
using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchBigNumEffect : ICatchEffectt
{
	[Rename("大数字特效")]
	public GameObject root;

	[Rename("相对虚拟相机偏移")]
	public Vector3 offset = new Vector3(0.42f, 0.87f, 4.58f);

	[Rename("相对虚拟相机旋转")]
	public Vector3 eur = new Vector3(0f, 180f, 0f);

	[Rename("大数字动画控制器")]
	public Animator animator;

	[Rename("大数字动画")]
	public string stateName;

	private Transform m_parent;

	public void Init()
	{
	}

	public void Stop()
	{
		root.SetActive(value: false);
		root.transform.SetParent(m_parent);
	}

	public void Play(Transform target)
	{
		m_parent = root.transform.parent;
		root.transform.SetParent(target);
		root.transform.localPosition = offset;
		root.transform.localEulerAngles = eur;
		root.SetActive(value: false);
		root.SetActive(value: true);
		AudioManager.Play("Play_SFX_System_Catching_Text_Complete");
		animator.Play(stateName);
	}
}
