using System;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessEffectActor : DormProcessActor
{
	public int effectId;

	public int selectCharacterId;

	private string m_EffectPath;

	[SerializeField]
	private string m_EffectName;

	public string GetEffectName => m_EffectName;

	public override string ToString()
	{
		return $"特效{id}";
	}

	public void SetCharacter(DormProcessCharacterActor character)
	{
		if (!(character.m_entityGo == null))
		{
			DormProcessActorFollowTarget dormProcessActorFollowTarget = GetComponent<DormProcessActorFollowTarget>();
			if (dormProcessActorFollowTarget == null)
			{
				dormProcessActorFollowTarget = gameObject.AddComponent<DormProcessActorFollowTarget>();
			}
			Transform targetTran = character.m_entityGo.transform.FindInChildrenTransform("Head", includeHidden: false);
			dormProcessActorFollowTarget.TargetTran = targetTran;
			name = "effect_chara_" + character.id;
		}
	}

	public void Editor_Change_Effect(string path, string effectName, Action cb = null)
	{
		Editor_Load_Effect(path);
		m_EffectName = effectName;
	}

	private void Editor_Load_Effect(string path)
	{
		GameObject gameObject = DormProcessResManager.LoadRes(path, out var _);
		if (gameObject == null)
		{
			DormProcessLog.LogError("can't find prefab ,path:" + path);
			return;
		}
		SetEffect(gameObject);
		UnLoadEffect();
		m_entityGo = gameObject;
		m_EffectPath = path;
	}

	private void SetEffect(GameObject obj)
	{
		obj.transform.SetParent(transform);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = Vector3.one;
		obj.SetActive(value: false);
	}

	private void UnLoadEffect()
	{
		if (m_entityGo != null)
		{
			DormProcessResManager.UnLoadRes(m_entityGo);
			m_entityGo = null;
		}
	}
}
