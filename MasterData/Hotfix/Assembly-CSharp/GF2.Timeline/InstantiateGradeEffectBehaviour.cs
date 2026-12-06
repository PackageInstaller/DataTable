using System;
using System.Collections.Generic;
using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

[Serializable]
public class InstantiateGradeEffectBehaviour : PlayableBehaviour
{
	public uint GunGrade;

	public GradeEffectConfig GradeEffectConfig;

	private readonly List<GameObject> effectGoList = new List<GameObject>();

	private PlayableDirector director;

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
		if (!(director.playableAsset as TimelineAsset))
		{
			LoggerHelper.Error("TimelineAsset is null!");
			return;
		}
		TrackAsset trackAsset = CBJNHMPKKCN.output.GetReferenceObject() as TrackAsset;
		if (trackAsset == null)
		{
			LoggerHelper.Error("TrackAsset is null!");
			return;
		}
		ModelLgpBehaviour modelLgpBehaviour = director.GetGenericBinding(trackAsset) as ModelLgpBehaviour;
		if (modelLgpBehaviour == null)
		{
			LoggerHelper.Error("没有找到InstantiateEffectTrack(轨道)绑定的物体！" + trackAsset.name);
			return;
		}
		for (int i = 0; i < GradeEffectConfig.GradeRangeEffectInfo.Length; i++)
		{
			GradeRangeEffectInfo gradeRangeEffectInfo = GradeEffectConfig.GradeRangeEffectInfo[i];
			if (gradeRangeEffectInfo.GradeRange.x <= GunGrade && GunGrade <= gradeRangeEffectInfo.GradeRange.y)
			{
				PIMILFHPNJI modeltype = gradeRangeEffectInfo.Modeltype;
				Transform transform = modelLgpBehaviour.EDMBEPIGOKE(modeltype);
				if (transform == null)
				{
					LoggerHelper.Error(string.Concat(modeltype, "点位未找到!"));
					break;
				}
				GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.NHBIPOGGIAJ(gradeRangeEffectInfo.Path);
				if (gameObject == null)
				{
					LoggerHelper.Error("effectGo is null!");
					continue;
				}
				gameObject.transform.SetParent(transform);
				gameObject.SetActive(value: true);
				gameObject.transform.localPosition = gradeRangeEffectInfo.positionOffset;
				gameObject.transform.localRotation = Quaternion.Euler(gradeRangeEffectInfo.rotationOffset);
				gameObject.transform.localScale = gradeRangeEffectInfo.scaleOffset;
				effectGoList.Add(gameObject);
			}
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		foreach (GameObject effectGo in effectGoList)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(effectGo);
		}
		effectGoList.Clear();
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
	}
}
