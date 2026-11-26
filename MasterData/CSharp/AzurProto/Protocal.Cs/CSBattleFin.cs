using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBattleFin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__res;

	[ProtoMember(1, Name = "res")]
	public uint res
	{
		get
		{
			return __pbn__res.GetValueOrDefault();
		}
		set
		{
			__pbn__res = value;
		}
	}

	[ProtoMember(2, Name = "heros")]
	public List<GroupHero> heros { get; } = new List<GroupHero>();

	[ProtoMember(10, Name = "kill_cond")]
	public List<BattleConditionKill> killConds { get; } = new List<BattleConditionKill>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRes(uint res)
	{
		if (!ProtoPoolBase.CheckDefault(res))
		{
			this.res = res;
		}
	}

	public bool ShouldSerializeRes()
	{
		return __pbn__res.HasValue;
	}

	public void ResetRes()
	{
		__pbn__res = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRes();
		foreach (GroupHero hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		foreach (BattleConditionKill killCond in killConds)
		{
			if (killCond != null)
			{
				ProtoFactory.Recycle(killCond);
			}
		}
		killConds.Clear();
	}
}
