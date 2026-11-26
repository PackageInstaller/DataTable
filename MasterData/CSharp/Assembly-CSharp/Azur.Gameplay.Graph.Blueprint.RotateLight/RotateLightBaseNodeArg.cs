using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Name("光线机关-底座参数", 0)]
public class RotateLightBaseNodeArg
{
	[Name("旋转底座Id", 0)]
	public BBParameter<int> baseId;

	[Name("底座类型", 0)]
	public ERotateLightBaseItemType baseType;

	[Name("旋转速度", 0)]
	public BBParameter<float> rotateSpeed;

	[Name("球不可取出", 0)]
	public BBParameter<bool> notOutBall;

	[Name("球不可放入", 0)]
	public BBParameter<bool> notInBall;

	[Name("完成后禁用", 0)]
	public BBParameter<bool> disableOnCompleted;

	[Name("初始激活", 0)]
	public BBParameter<bool> startActive;

	[Name("关联球物件ID", 0)]
	[ShowIf("baseType", 0, false)]
	public BBParameter<int> initBallId;

	[Name("固定底座所关联的旋转底座ID", 0)]
	[ShowIf("baseType", 1, false)]
	public BBParameter<int> relatedBaseId;

	[Name("光线最远距离", 0)]
	public BBParameter<float> maxDis;

	[Name("默认指向水晶ID", 0)]
	public BBParameter<int> defaultID;

	[Name("正确ID列表", 0)]
	public BBParameter<List<int>> correctIdList;

	[Name("目标水晶ID列表组", 0)]
	public List<BBParameter<List<int>>> targetIDLists;
}
