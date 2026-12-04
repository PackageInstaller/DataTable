using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查防御塔buff状态下受到攻击", 0)]
[Category("关卡Trigger/防御塔")]
public class Flow_Condition_CheckTurretAttackedWhileBuffed : Flow_Condition_Base
{
	[Header("防御塔唯一id")]
	public int UniqueId;

	[Header("buff列表")]
	public List<int> BuffList = new List<int>();

	[Header("设置间隔")]
	public int Interval;

	[Header("添加或取消监听")]
	public bool AddOrRemove = true;

	[Header("监听PlayerId参数")]
	public BBParameter<int> ParamPlayerId;

	public override string name
	{
		get
		{
			string text = "";
			foreach (int buff in BuffList)
			{
				text = text + buff + ",";
			}
			string arg = "";
			if (!AddOrRemove)
			{
				arg = "取消检查";
			}
			return $"{arg}检查防御塔Buff状态下受到攻击 UniqueId : {UniqueId} \nbuff:{text}";
		}
	}
}
