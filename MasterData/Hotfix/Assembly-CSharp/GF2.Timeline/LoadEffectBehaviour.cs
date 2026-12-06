using System;
using System.Collections.Generic;
using Framework.Model;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

[Serializable]
public class LoadEffectBehaviour : PlayableBehaviour
{
	[SerializeField]
	public List<GameObject> LoadEffectEntityList;

	[SerializeField]
	public PIMILFHPNJI Modeltype = PIMILFHPNJI.RightMuzzleNode;

	[SerializeField]
	public Vector3 positionOffset;

	[SerializeField]
	public Vector3 rotationOffset;

	[SerializeField]
	public Vector3 scaleOffset = Vector3.one;

	[SerializeField]
	public List<string> EffectTrackNameList;

	private readonly List<GameObject> effectGoList = new List<GameObject>();

	private PlayableDirector director;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		director = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (LoadEffectEntityList == null || LoadEffectEntityList.Count == 0)
		{
			return;
		}
		if (director == null)
		{
			LoggerHelper.Error("Playable Director is null!");
			return;
		}
		if (!(director.playableAsset as TimelineAsset))
		{
			LoggerHelper.Error("TimelineAsset is null!");
			return;
		}
		TrackAsset trackAsset = CBJNHMPKKCN.output.GetReferenceObject() as TrackAsset;
		if (trackAsset == null)
		{
			LoggerHelper.Error("trackAsset is null!");
		}
		else
		{
			if (trackAsset.muted)
			{
				return;
			}
			ModelLgpBehaviour modelLgpBehaviour = director.GetGenericBinding(trackAsset) as ModelLgpBehaviour;
			if (modelLgpBehaviour == null)
			{
				LoggerHelper.Error("没有找到Load Effect Track轨道绑定的物体！" + trackAsset.name);
				return;
			}
			Transform transform = modelLgpBehaviour.EDMBEPIGOKE(Modeltype);
			if (transform == null)
			{
				LoggerHelper.Error(string.Concat(Modeltype, "点位未找到!"));
				return;
			}
			for (int i = 0; i < LoadEffectEntityList.Count; i++)
			{
				GameObject gameObject = LoadEffectEntityList.get_Item(i);
				if (gameObject == null)
				{
					LoggerHelper.Error("特效Prefab列表存在空!");
					continue;
				}
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, transform);
				gameObject2.SetActive(value: true);
				effectGoList.Add(gameObject2);
				gameObject2.transform.localPosition = positionOffset;
				gameObject2.transform.localRotation = Quaternion.Euler(rotationOffset.x, rotationOffset.y, rotationOffset.z);
				gameObject2.transform.localScale = scaleOffset;
				if (i >= EffectTrackNameList.Count)
				{
					continue;
				}
				string value = EffectTrackNameList.get_Item(i);
				foreach (PlayableBinding output in director.playableAsset.outputs)
				{
					if (output.streamName.Contains(value))
					{
						director.SetGenericBinding(output.sourceObject, gameObject2);
					}
				}
			}
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		foreach (GameObject effectGo in effectGoList)
		{
			UnityEngine.Object.Destroy(effectGo);
		}
		effectGoList.Clear();
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
	}

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		base.OnGraphStart(GJIMKFDJNAL);
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
	}
}
