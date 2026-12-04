using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-销毁子物体", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganDeSpawnChild : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public List<int> ChildIndexList = new List<int>();

	public override string name => $"复合机关销毁子物体，数量 : {ChildIndexList.Count}";
}
