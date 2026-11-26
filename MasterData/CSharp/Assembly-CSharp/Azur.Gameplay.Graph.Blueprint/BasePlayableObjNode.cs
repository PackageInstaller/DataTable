using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public abstract class BasePlayableObjNode : BasePlayableFlowNode
{
	public enum EObjectSelectMode
	{
		Tag,
		Id
	}

	[Name("子对象选择模式", 0)]
	public EObjectSelectMode selectMode;

	[Name("子对象tag", 0)]
	[ShowIf("selectMode", 0, false)]
	[SerializeField]
	public BBParameter<string> subObjectTag;

	[Name("子对象id", 0)]
	[ShowIf("selectMode", 1, false)]
	[SerializeField]
	public BBParameter<int> subObjectId;

	public PlayableObject GetSubObject()
	{
		if (selectMode == EObjectSelectMode.Tag)
		{
			return Playable?.FindFirstPlayableObjectWithTag(subObjectTag?.value);
		}
		if (selectMode == EObjectSelectMode.Id)
		{
			if (subObjectId == null)
			{
				return null;
			}
			return Playable?.FindPlayableObject(subObjectId.value);
		}
		return null;
	}

	public IPlayableObject GetPlayableObject()
	{
		if (selectMode == EObjectSelectMode.Tag)
		{
			return Playable?.FindFirstIPlayableObjectByTag(subObjectTag?.value);
		}
		if (selectMode == EObjectSelectMode.Id)
		{
			int num = subObjectId?.value ?? (-1);
			if (num < 0)
			{
				return null;
			}
			return Playable?.FindIPlayableObject(num);
		}
		return null;
	}

	public PlayableObjectBase GetPlayableObjectBase()
	{
		PlayableObjectBase target2;
		if (selectMode == EObjectSelectMode.Tag)
		{
			PlayableUnit playable = Playable;
			if (playable != null && playable.TryGetFirstPlayableObject(subObjectTag?.value, out var target))
			{
				return target;
			}
		}
		else if (selectMode == EObjectSelectMode.Id && subObjectId != null && Playable.TryGetPlayableObject(subObjectId.value, out target2))
		{
			return target2;
		}
		return null;
	}

	public void GetSubObjects(ref List<PlayableObject> results)
	{
		if (results == null)
		{
			return;
		}
		results.Clear();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		if (selectMode == EObjectSelectMode.Tag)
		{
			if (!string.IsNullOrEmpty(subObjectTag?.value))
			{
				List<PlayableObject> collection = playable.FindPlayableObjects(subObjectTag.value);
				results.AddRange(collection);
			}
		}
		else if (selectMode == EObjectSelectMode.Id && subObjectId != null)
		{
			PlayableObject playableObject = playable.FindPlayableObject(subObjectId.value);
			if (playableObject != null)
			{
				results.Add(playableObject);
			}
		}
	}

	public void GetPlayableObjects(ref List<IPlayableObject> results)
	{
		if (results == null)
		{
			return;
		}
		results.Clear();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		if (selectMode == EObjectSelectMode.Tag)
		{
			if (!string.IsNullOrEmpty(subObjectTag?.value))
			{
				playable.FindIPlayableObjects(subObjectTag.value, ref results);
			}
		}
		else if (selectMode == EObjectSelectMode.Id)
		{
			int id = subObjectId?.value ?? (-1);
			IPlayableObject playableObject = playable.FindIPlayableObject(id);
			if (playableObject != null)
			{
				results.Add(playableObject);
			}
		}
	}

	public void GetPlayableObjectBases(ref List<PlayableObjectBase> results)
	{
		if (results == null)
		{
			return;
		}
		results.Clear();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		if (selectMode == EObjectSelectMode.Tag)
		{
			if (!string.IsNullOrEmpty(subObjectTag?.value))
			{
				playable.TryGetPlayableObjects(subObjectTag.value, ref results);
			}
		}
		else if (selectMode == EObjectSelectMode.Id)
		{
			int id = subObjectId?.value ?? (-1);
			if (playable.TryGetPlayableObject(id, out var target))
			{
				results.Add(target);
			}
		}
	}
}
