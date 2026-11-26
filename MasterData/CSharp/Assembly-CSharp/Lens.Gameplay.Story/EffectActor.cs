using System;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class EffectActor : StoryActor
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

	public void SetCharacter(CharacterActor character)
	{
		if (character.m_entityGo == null)
		{
			return;
		}
		StoryActorFollowTarget storyActorFollowTarget = GetComponent<StoryActorFollowTarget>();
		if (storyActorFollowTarget == null)
		{
			storyActorFollowTarget = gameObject.AddComponent<StoryActorFollowTarget>();
		}
		Transform transform = character.m_entityGo.transform;
		Transform transform2 = (storyActorFollowTarget.TargetTran = transform.FindInChildrenTransform("Head", includeHidden: false));
		storyActorFollowTarget.TargetActor = character;
		if (transform2 != null)
		{
			string text = transform2.name;
			Transform parent = transform2.parent;
			while (parent != null && parent != transform)
			{
				text = parent.name + "/" + text;
				parent = parent.parent;
			}
			storyActorFollowTarget.TargetPath = text;
		}
		else
		{
			storyActorFollowTarget.TargetPath = "";
		}
		name = "effect_chara_" + character.id;
	}

	public void SetCamera(CameraActor camera)
	{
		if (!(camera == null))
		{
			StoryActorFollowTarget storyActorFollowTarget = GetComponent<StoryActorFollowTarget>();
			if (storyActorFollowTarget == null)
			{
				storyActorFollowTarget = gameObject.AddComponent<StoryActorFollowTarget>();
			}
			storyActorFollowTarget.TargetTran = camera.transform;
			storyActorFollowTarget.TargetActor = camera;
			storyActorFollowTarget.TargetPath = "";
			name = "effect_cam_" + camera.id;
		}
	}

	public void RemoveFollowTarget()
	{
		StoryActorFollowTarget component = GetComponent<StoryActorFollowTarget>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
	}

	public void ClearFollowTarget()
	{
		StoryActorFollowTarget component = GetComponent<StoryActorFollowTarget>();
		if (component != null)
		{
			component.TargetTran = null;
			component.TargetActor = null;
			component.TargetPath = "";
			name = "effect_" + effectId;
		}
	}

	public void Editor_Change_Effect(string path, string effectName, Action cb = null)
	{
		Editor_Load_Effect(path);
		m_EffectName = effectName;
	}

	private void Editor_Load_Effect(string path)
	{
		GameObject gameObject = StoryResManager.LoadRes(path, out var _);
		if (gameObject == null)
		{
			StoryLog.LogError("can't find prefab ,path:" + path);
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
			StoryResManager.UnLoadRes(m_entityGo);
			m_entityGo = null;
		}
	}

	public override void OnBeforeSave()
	{
		base.OnBeforeSave();
		StoryEffectShapeBind[] componentsInChildren = GetComponentsInChildren<StoryEffectShapeBind>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].CleanupGeneratedParticles();
		}
	}

	public override void OnAfterSave()
	{
		base.OnAfterSave();
		StoryEffectShapeBind[] componentsInChildren = GetComponentsInChildren<StoryEffectShapeBind>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Rebind();
		}
	}
}
