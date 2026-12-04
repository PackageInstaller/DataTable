using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("移除Buff", 0)]
[Category("行为树/Buff")]
public class BTAT_RemoveBuff : BT_ActionTask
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
				BuffUtils.RemoveBuffFromEntity(Context.AttachedEntityWorld, buffId.BuffId, Context.OwnerEntity);
			}
		}
	}
}
