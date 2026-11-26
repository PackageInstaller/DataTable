using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryLayout : MonoBehaviour
{
	public List<CameraActor> cameraActors = new List<CameraActor>();

	public List<CharacterActor> characterActors = new List<CharacterActor>();

	public List<EffectActor> effectActors = new List<EffectActor>();

	public List<DummyActor> dummyActors = new List<DummyActor>();

	public StorySection rootSection;

	public List<Vector3> PreloadPostionsList = new List<Vector3>();

	private bool m_IsDestroy;

	public event Action OnAllCharacterActorLoaded;

	public IList GetActorList(StoryActor actor, out string goNamePrefix)
	{
		Type type = actor.GetType();
		if (type == typeof(CameraActor))
		{
			goNamePrefix = "cam_";
			return cameraActors;
		}
		if (type == typeof(CharacterActor))
		{
			goNamePrefix = "chara_";
			return characterActors;
		}
		if (type == typeof(EffectActor))
		{
			goNamePrefix = "effect_";
			return effectActors;
		}
		if (type == typeof(DummyActor))
		{
			goNamePrefix = "dummy_";
			return dummyActors;
		}
		StoryLog.LogError($"{type} haven't list");
		goNamePrefix = "";
		return null;
	}

	public void GetActors(ref List<StoryActor> actors)
	{
		actors.AddRange(cameraActors);
		actors.AddRange(characterActors);
		actors.AddRange(effectActors);
		actors.AddRange(dummyActors);
	}

	public void Init()
	{
		rootSection = GetComponent<StorySection>();
		if (cameraActors != null)
		{
			foreach (CameraActor cameraActor in cameraActors)
			{
				if (!(cameraActor == null))
				{
					cameraActor.InitLayout(this);
					cameraActor.Init();
				}
			}
		}
		if (characterActors != null)
		{
			foreach (CharacterActor characterActor in characterActors)
			{
				if (!(characterActor == null))
				{
					characterActor.InitLayout(this);
					characterActor.AddLoadCompleteAction(CheckAllCharacterActorLoaded);
					characterActor.Init();
				}
			}
		}
		if (effectActors != null)
		{
			foreach (EffectActor effectActor in effectActors)
			{
				if (!(effectActor == null))
				{
					effectActor.InitLayout(this);
					effectActor.Init();
				}
			}
		}
		if (dummyActors != null)
		{
			foreach (DummyActor dummyActor in dummyActors)
			{
				if (!(dummyActor == null))
				{
					dummyActor.InitLayout(this);
					dummyActor.Init();
				}
			}
		}
		CheckAllCharacterActorLoaded();
	}

	private void CheckAllCharacterActorLoaded()
	{
		bool flag = true;
		if (characterActors != null)
		{
			foreach (CharacterActor characterActor in characterActors)
			{
				if (!(characterActor == null) && !characterActor.IsLoadCompleted)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			OnAllCharacterActorLoaded?.Invoke();
			OnAllCharacterActorLoaded = null;
		}
	}

	public void Destroy()
	{
		if (m_IsDestroy)
		{
			return;
		}
		m_IsDestroy = true;
		OnAllCharacterActorLoaded = null;
		if (cameraActors != null)
		{
			foreach (CameraActor cameraActor in cameraActors)
			{
				if (cameraActor != null)
				{
					cameraActor.Destroy();
				}
			}
		}
		if (characterActors != null)
		{
			foreach (CharacterActor characterActor in characterActors)
			{
				if (characterActor != null)
				{
					characterActor.Destroy();
				}
			}
		}
		if (effectActors != null)
		{
			foreach (EffectActor effectActor in effectActors)
			{
				if (effectActor != null)
				{
					effectActor.Destroy();
				}
			}
		}
		if (dummyActors == null)
		{
			return;
		}
		foreach (DummyActor dummyActor in dummyActors)
		{
			if (dummyActor != null)
			{
				dummyActor.Destroy();
			}
		}
	}

	private void OnDestroy()
	{
		Destroy();
	}
}
