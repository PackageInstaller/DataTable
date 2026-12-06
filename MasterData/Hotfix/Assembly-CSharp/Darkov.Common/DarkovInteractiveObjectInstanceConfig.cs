using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovInteractiveObjectInstanceConfig
{
	[HideInInspector]
	public string syncOriginId;

	[Tooltip("交互物实例唯一标识（关卡内唯一，不参与运行时逻辑）")]
	[Header("【Identity】")]
	public uint instanceId;

	[Tooltip("对应的交互物模板 ID")]
	public uint templateId;

	[Header("【Transform】")]
	[Tooltip("交互物实例的世界坐标")]
	public Vector3 position;

	[Tooltip("交互物实例的世界旋转（欧拉角）")]
	public Vector3 rotation;

	[Tooltip("交互物实例的 XYZ 缩放")]
	public Vector3 scale = Vector3.one;

	[Header("【Param Override】")]
	[Tooltip("用于覆盖模板默认参数的字符串（格式由模板或运行时解析）")]
	public string paramOverrides;

	[Tooltip("交互物创建条件，格式为 任务id:状态,任务id:状态")]
	public string spawnCondition;

	[Tooltip("是否作为关卡常态刷新交互物导出到 es_stage.interactive_object_data")]
	public bool normalRefresh = true;

	[Tooltip("是否将交互物实例 ID 导出到 es_stage.save_state_iobj_list")]
	public bool saveState;
}
