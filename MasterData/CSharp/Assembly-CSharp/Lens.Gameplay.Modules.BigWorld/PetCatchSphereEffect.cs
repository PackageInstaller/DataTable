using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchSphereEffect : ICatchEffectt
{
	[Rename("奇波球")]
	public GameObject sphereEffect;

	[Rename("奇波球相对偏移")]
	public Vector3 sphereOffset;

	[Rename("奇波球爆炸特效")]
	public GameObject sphereBrokeEffect;

	[Rename("奇波球爆炸特效路径")]
	public string sphereBrokeEffectPath;

	[Rename("奇波球跟随骨骼名")]
	public string bindBoneName = "LeftHand";

	[Rename("奇波旋转特效")]
	public List<GameObject> ballEffectData;

	[Rename("奇波旋转特效路径")]
	public List<string> ballEffectDataPathList;

	private Dictionary<string, EffectPool.EffectHandleRef> curDynamicEffectDict = new Dictionary<string, EffectPool.EffectHandleRef>();

	private GameObject m_CurEffect;

	private string m_CurEffectPath;

	private Transform m_target;

	private Vector3 m_HeroSphereOffset;

	public bool isActive { get; private set; }

	public void Init()
	{
	}

	public void Stop()
	{
		foreach (KeyValuePair<string, EffectPool.EffectHandleRef> item in curDynamicEffectDict)
		{
			EffectManager.FreeEffectHandleRef(item.Value, 1);
		}
		curDynamicEffectDict.Clear();
	}

	public Vector3 GetHeroOffset()
	{
		return m_HeroSphereOffset;
	}

	public void SetDebugHeroOffset(Vector3 offset)
	{
		m_HeroSphereOffset = offset;
		sphereOffset = offset;
	}

	public void SetTarget(IModel target, Vector3 offset)
	{
		isActive = true;
		m_target = target.GetTransform(bindBoneName);
		sphereEffect.SetActive(value: true);
		m_HeroSphereOffset = offset;
	}

	public void Update()
	{
		if (isActive && (bool)m_target)
		{
			sphereEffect.transform.position = m_target.TransformPoint(m_HeroSphereOffset);
			sphereBrokeEffect.transform.position = sphereEffect.transform.position;
		}
	}

	public void ChangeBallEff()
	{
		int catchBallType = AzurWorld.PetCatchManagerMgr.GetCatchBallType();
		m_CurEffect?.SetActive(value: false);
		if (m_CurEffectPath != null)
		{
			RemoveDynamicEffect(m_CurEffectPath);
		}
		int num = catchBallType - 1;
		if (ballEffectData.Count > num && ballEffectDataPathList.Count > num && num >= 0)
		{
			m_CurEffect = ballEffectData.get_Item(num);
			m_CurEffectPath = ballEffectDataPathList.get_Item(num);
			m_CurEffect.SetActive(value: true);
			PlayDynamicEffect(m_CurEffect.transform, m_CurEffectPath);
		}
	}

	public void HideSphere()
	{
		sphereEffect.SetActive(value: false);
	}

	public void Broke()
	{
		isActive = false;
		sphereBrokeEffect.SetActive(value: true);
		PlayDynamicEffect(sphereBrokeEffect.transform, sphereBrokeEffectPath);
	}

	private void PlayDynamicEffect(Transform trans, string effectPath)
	{
		if (!curDynamicEffectDict.TryGetValue(effectPath, out var value))
		{
			value = EffectManager.GetEffectHandleRef(effectPath, isAsync: false, (IEffect go, EffectPool.EffectHandleRef effectRef) =>
			{
				go.transform.SetParent(trans);
				go.transform.localPosition = Vector3.zero;
				go.transform.localRotation = Quaternion.identity;
				go.Play();
			});
			curDynamicEffectDict.set_Item(effectPath, value);
		}
	}

	private void RemoveDynamicEffect(string path)
	{
		if (curDynamicEffectDict.TryGetValue(path, out var value))
		{
			EffectManager.FreeEffectHandleRef(value, -1);
			curDynamicEffectDict.Remove(path);
		}
	}
}
