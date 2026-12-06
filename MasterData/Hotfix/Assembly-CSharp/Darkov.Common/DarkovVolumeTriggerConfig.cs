using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovVolumeTriggerConfig
{
	[Tooltip("触发器编号。手填,同关卡同难度内唯一;跨难度、跨关卡可重号")]
	public uint triggerId;

	[Tooltip("备注名。仅编辑器展示,不进二进制")]
	public string name;

	[Tooltip("业务类型。Cutscene 在进入时播放指定演出")]
	public GBAJFMGECMA business;

	[Tooltip("Cutscene 演出编号。业务类型为 Cutscene 时必填")]
	public uint cutsceneId;

	[Tooltip("体积形状。Box 用 size 三轴;Cylinder 用 size.x 作直径、size.y 作高度")]
	public BPIPJGMGHJP shape;

	[Tooltip("体积中心的世界坐标")]
	public Vector3 center;

	[Tooltip("体积旋转的欧拉角。Cylinder 只允许纯 yaw,X/Z 非零校验不通过")]
	public Vector3 eulerAngles;

	[Tooltip("体积尺寸。Box 为三轴全尺寸;Cylinder 的 x 为直径、y 为高度、z 无意义")]
	public Vector3 size;

	[Tooltip("编辑期开关。关闭则不校验也不导出")]
	public bool enabled = true;

	[Tooltip("运行期初始是否停用。停用时仍会导出，可在运行期激活")]
	public bool initiallyInactive;

	[Tooltip("触发次数。Once 本局只触发一次,Every 每次都触发")]
	public GHJBANOJLLM triggerMode = GHJBANOJLLM.Once;

	[Tooltip("响应相位掩码。可配进入 / 离开 / 两者,None 表示永不响应、校验不通过")]
	public MBAAFEHFPMH triggerPhase = MBAAFEHFPMH.Enter;

	[Tooltip("触发条件串。本期只存盘,不解析、不进二进制、不生效")]
	public string triggerCond;

	[Tooltip("显示条件串。本期只存盘,不解析、不进二进制、不生效")]
	public string showCond;

	[Tooltip("结束条件串。本期只存盘,不解析、不进二进制、不生效")]
	public string endCond;

	[Tooltip("备注说明。仅编辑器展示,不进二进制")]
	public string desc;

	[Tooltip("Marker 与配置项的映射键。由编辑器上下文分配,与 triggerId 无关,不进二进制")]
	public int editorUid;

	public DarkovVolumeTriggerConfig MIAONEDPMMA()
	{
		return new DarkovVolumeTriggerConfig
		{
			triggerId = triggerId,
			name = name,
			business = business,
			cutsceneId = cutsceneId,
			shape = shape,
			center = center,
			eulerAngles = eulerAngles,
			size = size,
			enabled = enabled,
			initiallyInactive = initiallyInactive,
			triggerMode = triggerMode,
			triggerPhase = triggerPhase,
			triggerCond = triggerCond,
			showCond = showCond,
			endCond = endCond,
			desc = desc
		};
	}
}
