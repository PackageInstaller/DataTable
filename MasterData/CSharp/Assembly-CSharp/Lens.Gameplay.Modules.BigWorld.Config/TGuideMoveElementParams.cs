using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("引导移动元素")]
public class TGuideMoveElementParams : TElementParams
{
	[Label("状态类型")]
	public GuideMoveType guideMoveType;

	public List<TElementParams> injectElementDataList = new List<TElementParams>();

	[Label("持续时间(ms)")]
	public int duration;

	[Label("是否可使用技能")]
	public bool allowUseSkill;

	[Label("是否可移动")]
	public bool allowMove;

	[Label("是否要播放指定动作")]
	public bool isPlayAnim;

	[Label("动画状态名")]
	public string stateName;

	[Label("是否可被敌方阵营选中/碰撞")]
	public bool isCanSelected;

	[Label("终点位置")]
	public Vector3 endPos;

	[Label("落地高度")]
	public float landHeight = 0.5f;

	[Label("重力参数")]
	public float gravity = 1f;

	public override EElementType EElementType => EElementType.GuideMoveElement;

	public override Type RuntimeType => typeof(GuideMoveStateElement);
}
