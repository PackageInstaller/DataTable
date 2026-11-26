using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2MemberGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__controlHero;

	[ProtoMember(1, Name = "control_hero")]
	public uint controlHero
	{
		get
		{
			return __pbn__controlHero.GetValueOrDefault();
		}
		set
		{
			__pbn__controlHero = value;
		}
	}

	[ProtoMember(2, Name = "hero_list")]
	public List<TeamV2Hero> heroLists { get; } = new List<TeamV2Hero>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetControlHero(uint controlHero)
	{
		if (!ProtoPoolBase.CheckDefault(controlHero))
		{
			this.controlHero = controlHero;
		}
	}

	public bool ShouldSerializeControlHero()
	{
		return __pbn__controlHero.HasValue;
	}

	public void ResetControlHero()
	{
		__pbn__controlHero = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetControlHero();
		foreach (TeamV2Hero heroList in heroLists)
		{
			if (heroList != null)
			{
				ProtoFactory.Recycle(heroList);
			}
		}
		heroLists.Clear();
	}
}
