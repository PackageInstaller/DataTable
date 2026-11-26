using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamMemberPetDuelGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heroId;

	[ProtoMember(1, Name = "hero_id")]
	public uint heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "pet_infos")]
	public List<TeamMemberPetDuel> petInfos { get; } = new List<TeamMemberPetDuel>();

	[ProtoMember(3, Name = "skills")]
	public List<UnitSkillInfo> skills { get; } = new List<UnitSkillInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(uint heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		foreach (TeamMemberPetDuel petInfo in petInfos)
		{
			if (petInfo != null)
			{
				ProtoFactory.Recycle(petInfo);
			}
		}
		petInfos.Clear();
		foreach (UnitSkillInfo skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
	}
}
