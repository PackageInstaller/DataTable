using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("检测列表中的单位和Entity的命中距离是否符合规则，将首个符合规则的单位赋值给目标变量")]
[Name("Entity距离筛选器", 0)]
public class EntityListDistanceFilter : ActionTask
{
	[BlackboardOnly]
	[Name("EntityList", 0)]
	public BBParameter<List<EntityWrap>> listSource;

	public CompareMethod compareMethod;

	public BBParameter<float> distance;

	[BlackboardOnly]
	[Name("选取结果", 0)]
	[RequiredField]
	public BBParameter<AliveEntity> result;

	[Name("相等判断精确范围", 0)]
	public float precision = 0.05f;

	protected override void OnExecute()
	{
		if (listSource.value == null)
		{
			EndAction();
			return;
		}
		foreach (EntityWrap item in listSource.value)
		{
			if (item.entity.entity is AliveEntity value && OperationTools.Compare(entity.HitDistanceWith(item.entity), distance.value, compareMethod, precision))
			{
				result.value = value;
				break;
			}
		}
		EndAction();
	}
}
