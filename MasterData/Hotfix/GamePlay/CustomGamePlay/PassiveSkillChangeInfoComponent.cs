using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PassiveSkillChangeInfoComponent : BaseComponent
{
	public List<PassiveSkillBase> AddPassiveSkillInfo = new List<PassiveSkillBase>();

	public List<FRemovePassiveSkillInfo> RemovePassiveSkillInfo = new List<FRemovePassiveSkillInfo>();

	public override void OnReset()
	{
		AddPassiveSkillInfo.Clear();
		RemovePassiveSkillInfo.Clear();
	}
}
