using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPCreateWorldUnitActionData : EEPCommonActionDataBase
{
	[Tooltip("TDWorldSpawner表中的ID")]
	public int spawnerId;

	[Tooltip("创建位置，留空则使用黑板中的EEP_FIND_POINT_KEY获取")]
	public Vector3 position = Vector3.zero;

	[Tooltip("创建旋转（欧拉角）")]
	public Vector3 rotation = Vector3.zero;

	[Tooltip("创建缩放，默认Vector3.zero会使用spawner的配置")]
	public Vector3 scale = Vector3.zero;

	[Tooltip("是否从黑板中的点位获取位置")]
	public bool usePoint;

	[Tooltip("如果usePoint为true，则使用此点位作为创建位置")]
	public WorldConst.EEEPPoint targetPoint;

	[Tooltip("可选，0则使用spawner的配置")]
	public int aiId;

	[Tooltip("可选，0则使用spawner的配置")]
	public int blueprintId;

	[Tooltip("可选，0则使用spawner的配置")]
	public int fsmId;

	[Tooltip("创建后播放的初始动作名称")]
	public string initAction = "";

	[Tooltip("是否将创建的单位保存到黑板")]
	public bool saveToBlackboard = true;

	[Tooltip("选择保存方式")]
	public EEEPCreateUnitSaveType saveType;

	[Tooltip("保存到黑板的键")]
	public WorldConst.EEEPBlackboardKey blackboardKey = WorldConst.EEEPBlackboardKey.CreatedEntityId;

	[Tooltip("保存到运行时实体枚举的键")]
	public WorldConst.EEEPRuntimeEntity runtimeEntityKey;
}
