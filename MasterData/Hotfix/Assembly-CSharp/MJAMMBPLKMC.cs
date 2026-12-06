using System;
using System.Collections.Generic;
using GF2.Cutscene;
using UnityEngine;
using UnityEngine.Playables;

public class MJAMMBPLKMC : PlayableBehaviour
{
	public enum IJJMJBJIOKB
	{
		[Tooltip("使用 EasingType 缓动")]
		EasingType,
		[Tooltip("直接key一条 AnimationCurve(横轴为渐变进度0~1)")]
		AnimationCurve
	}

	[Serializable]
	public struct BlendShapeOffsetItem
	{
		[Tooltip("BlendShape名称（留空则使用Index）")]
		public string blendShapeName;

		[Tooltip("叠加的偏移值（在原值基础上加这个值，范围-100~100）")]
		[Range(-100f, 100f)]
		public float offset;

		[Tooltip("该条偏移的渐变时间(秒)，0表示立即生效")]
		public float transitionDuration;

		[Tooltip("是否循环：在 transitionDuration 内循环播放(进度取模，0→1反复)，偏移周期性重复")]
		public bool loop;

		[Tooltip("曲率方式：配EasingType还是直接key曲线")]
		public IJJMJBJIOKB curvatureMode;

		[Tooltip("曲率(EasingType方式)，用于渐入")]
		public DLKCFCPAFPC easing;

		[Tooltip("曲率(直接key曲线方式)，横轴为渐变进度0~1，纵轴为缓动值")]
		public AnimationCurve curve;
	}

	public int NHGCACJKGEC;

	public string CGPLJBIHKDB;

	public List<BlendShapeOffsetItem> BCBLLMMLEOG = new List<BlendShapeOffsetItem>();

	private GameObject KCPIAJMPCJO;

	private bool BKEJEIBNOIL;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (Application.isPlaying && !BKEJEIBNOIL)
		{
			BKEJEIBNOIL = true;
			if (KCPIAJMPCJO != null)
			{
				UnityEngine.Object.Destroy(KCPIAJMPCJO);
			}
			KCPIAJMPCJO = new GameObject("_BlendShapeOffsetUpdater");
			KCPIAJMPCJO.hideFlags = HideFlags.HideAndDontSave;
			BlendShapeOffsetLateUpdater blendShapeOffsetLateUpdater = KCPIAJMPCJO.AddComponent<BlendShapeOffsetLateUpdater>();
			blendShapeOffsetLateUpdater.actorId = NHGCACJKGEC;
			blendShapeOffsetLateUpdater.faceNodeName = CGPLJBIHKDB;
			blendShapeOffsetLateUpdater.offsets = BCBLLMMLEOG;
			blendShapeOffsetLateUpdater.originalWeights = new Dictionary<int, float>();
			blendShapeOffsetLateUpdater.restoreOnDestroy = false;
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (BKEJEIBNOIL && Application.isPlaying && CBJNHMPKKCN.effectivePlayState != PlayState.Playing)
		{
			IOAAEEIDOJJ();
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (BKEJEIBNOIL)
		{
			IOAAEEIDOJJ();
		}
	}

	private void IOAAEEIDOJJ()
	{
		if (KCPIAJMPCJO != null)
		{
			KCPIAJMPCJO.GetComponent<BlendShapeOffsetLateUpdater>().Stop = true;
		}
		KCPIAJMPCJO = null;
	}
}
