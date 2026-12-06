using System;
using System.Collections.Generic;
using GF2.Cutscene;
using UnityEngine;
using UnityEngine.Playables;

public class AKLBAFEAKDA : PlayableBehaviour
{
	public enum BFKAMGKILBA
	{
		[Tooltip("使用 EasingType 缓动")]
		EasingType,
		[Tooltip("直接key一条 AnimationCurve(横轴为渐变进度0~1)")]
		AnimationCurve
	}

	[Serializable]
	public struct TransformOffsetSetting
	{
		[Tooltip("偏移(加法)，叠加在当帧动画结果之上")]
		public Vector3 offset;

		[Tooltip("该条偏移的渐变时间(秒)，0表示立即生效")]
		public float transitionDuration;

		[Tooltip("是否循环：在 transitionDuration 内循环播放(进度取模，0→1反复)，偏移周期性重复")]
		public bool loop;

		[Tooltip("曲率方式：配EasingType还是直接key曲线")]
		public BFKAMGKILBA curvatureMode;

		[Tooltip("曲率(EasingType方式)，用于渐变")]
		public DLKCFCPAFPC easing;

		[Tooltip("曲率(直接key曲线方式)，横轴为渐变进度0~1，纵轴为缓动值")]
		public AnimationCurve curve;
	}

	[Serializable]
	public struct TransformOffsetItem
	{
		[Tooltip("子节点路径，相对模型根，支持层级路径(如 Bip001/Prop/Weapon)。节点须被动画每帧驱动，否则偏移会逐帧累积")]
		public string nodeName;

		[Tooltip("位置通道设置(offset为位置偏移)")]
		public TransformOffsetSetting position;

		[Tooltip("旋转通道设置(offset为欧拉角度数，加法)")]
		public TransformOffsetSetting rotation;

		[Tooltip("缩放通道设置(offset为缩放偏移，如 (1,1,1)+(0.1,0,0)=(1.1,1,1))")]
		public TransformOffsetSetting scale;
	}

	public int NHGCACJKGEC;

	public List<TransformOffsetItem> OBDJBPOILCK = new List<TransformOffsetItem>();

	private GameObject KCPIAJMPCJO;

	private bool BKEJEIBNOIL;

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
			UnityEngine.Object.Destroy(KCPIAJMPCJO);
		}
		KCPIAJMPCJO = null;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (Application.isPlaying && !BKEJEIBNOIL)
		{
			BKEJEIBNOIL = true;
			if (KCPIAJMPCJO != null)
			{
				UnityEngine.Object.Destroy(KCPIAJMPCJO);
			}
			KCPIAJMPCJO = new GameObject("_TransformOffsetUpdater");
			KCPIAJMPCJO.hideFlags = HideFlags.HideAndDontSave;
			TransformOffsetLateUpdater transformOffsetLateUpdater = KCPIAJMPCJO.AddComponent<TransformOffsetLateUpdater>();
			transformOffsetLateUpdater.actorId = NHGCACJKGEC;
			transformOffsetLateUpdater.offsets = OBDJBPOILCK;
		}
	}
}
