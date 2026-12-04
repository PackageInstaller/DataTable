using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-随机投放子物体", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganSpawnRandChild : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public List<int> ChildIndexList = new List<int>();

	[Header("投放数量")]
	public BBParameter<int> Num = 1;

	public override string name
	{
		get
		{
			if (Num == null)
			{
				return "ERROR！！！复合机关随机投放子物体，没有指定投放数量！！！";
			}
			return $"复合机关随机投放子物体 \n 数量 : {Num.value} 随机范围数量:{ChildIndexList.Count}";
		}
	}
}
