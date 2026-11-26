using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessLayout : MonoBehaviour
{
	public List<DormProcessCameraActor> cameraActors = new List<DormProcessCameraActor>();

	public List<DormProcessCharacterActor> characterActors = new List<DormProcessCharacterActor>();

	public List<DormProcessEffectActor> effectActors = new List<DormProcessEffectActor>();

	public List<DormProcessDynaItemActor> dynaItemActors = new List<DormProcessDynaItemActor>();

	public List<DormProcessDynaPropActor> dynaPropActors = new List<DormProcessDynaPropActor>();

	public List<DormProcessFurnitureActor> dormFurnitureActors = new List<DormProcessFurnitureActor>();

	public List<DormProcessDormCameraActor> dormCameraActors = new List<DormProcessDormCameraActor>();

	public DormProcessSection rootSection;

	public List<Vector3> PreloadPostionsList = new List<Vector3>();

	private bool m_IsDestroy;

	public event Action OnAllCharacterActorLoaded;

	public IList GetActorList(DormProcessActor actor)
	{
		Type type = actor.GetType();
		if (type == typeof(DormProcessCameraActor))
		{
			return cameraActors;
		}
		if (type == typeof(DormProcessCharacterActor))
		{
			return characterActors;
		}
		if (type == typeof(DormProcessEffectActor))
		{
			return effectActors;
		}
		if (type == typeof(DormProcessDynaItemActor))
		{
			return dynaItemActors;
		}
		if (type == typeof(DormProcessDynaPropActor))
		{
			return dynaPropActors;
		}
		if (type == typeof(DormProcessFurnitureActor))
		{
			return dormFurnitureActors;
		}
		if (type == typeof(DormProcessDormCameraActor))
		{
			return dormCameraActors;
		}
		DormProcessLog.LogError($"{type} haven't list");
		return null;
	}

	public void GetActors(ref List<DormProcessActor> actors)
	{
		actors.AddRange(cameraActors);
		actors.AddRange(characterActors);
		actors.AddRange(effectActors);
		actors.AddRange(dynaItemActors);
		if (dynaPropActors != null)
		{
			actors.AddRange(dynaPropActors);
		}
		actors.AddRange(dormFurnitureActors);
	}

	public void Init()
	{
		rootSection = GetComponent<DormProcessSection>();
		if (cameraActors != null)
		{
			foreach (DormProcessCameraActor cameraActor in cameraActors)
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
			foreach (DormProcessCharacterActor characterActor in characterActors)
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
			foreach (DormProcessEffectActor effectActor in effectActors)
			{
				if (!(effectActor == null))
				{
					effectActor.InitLayout(this);
					effectActor.Init();
				}
			}
		}
		if (dynaItemActors != null)
		{
			foreach (DormProcessDynaItemActor dynaItemActor in dynaItemActors)
			{
				if (!(dynaItemActor == null))
				{
					dynaItemActor.InitLayout(this);
					dynaItemActor.Init();
				}
			}
		}
		if (dynaPropActors != null)
		{
			foreach (DormProcessDynaPropActor dynaPropActor in dynaPropActors)
			{
				if (!(dynaPropActor == null))
				{
					dynaPropActor.InitLayout(this);
					dynaPropActor.Init();
				}
			}
		}
		if (dormFurnitureActors != null)
		{
			foreach (DormProcessFurnitureActor dormFurnitureActor in dormFurnitureActors)
			{
				if (!(dormFurnitureActor == null))
				{
					dormFurnitureActor.InitLayout(this);
					dormFurnitureActor.Init();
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
			foreach (DormProcessCharacterActor characterActor in characterActors)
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
			foreach (DormProcessCameraActor cameraActor in cameraActors)
			{
				if (cameraActor != null)
				{
					cameraActor.Destroy();
				}
			}
		}
		if (characterActors != null)
		{
			foreach (DormProcessCharacterActor characterActor in characterActors)
			{
				if (characterActor != null)
				{
					characterActor.Destroy();
				}
			}
		}
		if (effectActors != null)
		{
			foreach (DormProcessEffectActor effectActor in effectActors)
			{
				if (effectActor != null)
				{
					effectActor.Destroy();
				}
			}
		}
		if (dynaItemActors != null)
		{
			foreach (DormProcessDynaItemActor dynaItemActor in dynaItemActors)
			{
				if (dynaItemActor != null)
				{
					dynaItemActor.Destroy();
				}
			}
		}
		if (dynaPropActors != null)
		{
			foreach (DormProcessDynaPropActor dynaPropActor in dynaPropActors)
			{
				if (dynaPropActor != null)
				{
					dynaPropActor.Destroy();
				}
			}
		}
		if (dormFurnitureActors == null)
		{
			return;
		}
		foreach (DormProcessFurnitureActor dormFurnitureActor in dormFurnitureActors)
		{
			if (dormFurnitureActor != null)
			{
				dormFurnitureActor.Destroy();
			}
		}
	}

	private void OnDestroy()
	{
		Destroy();
	}
}
