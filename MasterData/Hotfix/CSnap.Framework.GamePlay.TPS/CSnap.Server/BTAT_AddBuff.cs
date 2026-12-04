using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("添加Buff", 0)]
[Category("行为树/Buff")]
public class BTAT_AddBuff : BT_ActionTask
{
	[Name("Buff列表,层级填正数", 0)]
	public List<FBTAddBuffInfo> BuffIds = new List<FBTAddBuffInfo>();

	protected override void OnExecute()
	{
		base.OnExecute();
		foreach (FBTAddBuffInfo buffId in BuffIds)
		{
			if (buffId.Stack > 0)
			{
				BuffSpawnParam param = new BuffSpawnParam(buffId.BuffId, Context.OwnerEntity.ID, Context.OwnerEntity.ID, buffId.Stack);
				BuffUtils.AddBuffToEntity(Context.AttachedEntityWorld, param);
			}
		}
	}
}
