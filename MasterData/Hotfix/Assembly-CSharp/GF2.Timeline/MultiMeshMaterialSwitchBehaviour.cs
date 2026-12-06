using System;
using LogEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

[Serializable]
public class MultiMeshMaterialSwitchBehaviour : PlayableBehaviour
{
	private PlayableDirector director;

	public MultiMeshMaterialSwitcher.AMIAAFKDOOL StateMode;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		director = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (director == null)
		{
			LoggerHelper.Error("Playable Director is null!");
			return;
		}
		TrackAsset trackAsset = CBJNHMPKKCN.output.GetReferenceObject() as TrackAsset;
		if (trackAsset == null)
		{
			LoggerHelper.Error("trackAsset is null!");
			return;
		}
		MultiMeshMaterialSwitcher multiMeshMaterialSwitcher = director.GetGenericBinding(trackAsset) as MultiMeshMaterialSwitcher;
		if (multiMeshMaterialSwitcher == null)
		{
			LoggerHelper.Error("没有找到MultiMeshMaterialSwitch轨道绑定的物体！" + trackAsset.name);
		}
		else
		{
			multiMeshMaterialSwitcher.LPPAJJGAGKC(StateMode);
		}
	}
}
