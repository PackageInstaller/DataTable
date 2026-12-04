using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("添加作用域Buff", 0)]
[Category("行为树/Buff")]
public class BTCT_BuffKeeper : BTCT_StateKeeper
{
	[Name("Buff列表,层级为负数则移除Buff", 0)]
	public List<FBTAddBuffInfo> BuffIds = new List<FBTAddBuffInfo>();

	public override void ChangeState()
	{
		foreach (FBTAddBuffInfo buffId in BuffIds)
		{
			if (buffId.Stack > 0)
			{
				BuffSpawnParam param = new BuffSpawnParam(buffId.BuffId, Context.OwnerEntity.ID, Context.OwnerEntity.ID, buffId.Stack);
				BuffUtils.AddBuffToEntity(Context.AttachedEntityWorld, param);
			}
			else
			{
				BuffUtils.RemoveBuffFromEntity(Context.AttachedEntityWorld, buffId.BuffId, Context.OwnerEntity);
			}
		}
	}

	public override void RecoverState()
	{
		foreach (FBTAddBuffInfo buffId in BuffIds)
		{
			if (buffId.Stack > 0)
			{
				BuffUtils.RemoveBuffFromEntity(Context.AttachedEntityWorld, buffId.BuffId, Context.OwnerEntity);
				continue;
			}
			BuffSpawnParam param = new BuffSpawnParam(buffId.BuffId, Context.OwnerEntity.ID, Context.OwnerEntity.ID, buffId.Stack);
			BuffUtils.AddBuffToEntity(Context.AttachedEntityWorld, param);
		}
	}
}
