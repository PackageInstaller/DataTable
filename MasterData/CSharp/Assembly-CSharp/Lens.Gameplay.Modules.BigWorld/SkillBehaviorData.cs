using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
[AzurConfigInterface(typeof(IConfigSkillBehaviorData))]
public abstract class SkillBehaviorData : ScriptableObject
{
	public int behaviorGroupId;

	public int timelineGroupIndex;

	public int behaviorIndex;

	public string behaviorIndexStr;

	public int startFrame;

	public int frameCount;

	public bool isMainControlBehavior;

	public TrackTargetExecutionEnvironment targetExecutionEnvironment = TrackTargetExecutionEnvironment.AllClient;

	public bool isFormationControlBehavior;

	public List<int> elementList = new List<int>();

	public bool independentUse;

	public int independentSkillGroup;

	public abstract Type runtimeType { get; }

	public virtual Type runtimeRemoteType => null;

	[AzurConfigField]
	public abstract bool runOnRemote { get; }

	public virtual void CollectReferencedEffects(HashSet<string> mediaPackNames)
	{
	}

	public virtual void ConvertSimplePath()
	{
	}

	public virtual void ComparePath(ref string oldPath, ref string newPath)
	{
	}
}
