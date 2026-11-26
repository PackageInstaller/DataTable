using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ClientControlData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "values")]
	public List<BlackboardValue> values { get; } = new List<BlackboardValue>();

	[ProtoMember(3, Name = "info")]
	public List<HateInfo> infoes { get; } = new List<HateInfo>();

	[ProtoMember(4, Name = "summon_data")]
	public SummonControlData summonData { get; set; }

	[ProtoMember(5, Name = "skill_cds")]
	public List<SkillCD> skillCds { get; } = new List<SkillCD>();

	[ProtoMember(6, Name = "skill_data")]
	public SkillControlData skillData { get; set; }

	[ProtoMember(7, Name = "monster_data")]
	public MonsterControlData monsterData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		foreach (BlackboardValue value in values)
		{
			if (value != null)
			{
				ProtoFactory.Recycle(value);
			}
		}
		values.Clear();
		foreach (HateInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
		if (summonData != null)
		{
			ProtoFactory.Recycle(summonData);
			summonData = null;
		}
		foreach (SkillCD skillCd in skillCds)
		{
			if (skillCd != null)
			{
				ProtoFactory.Recycle(skillCd);
			}
		}
		skillCds.Clear();
		if (skillData != null)
		{
			ProtoFactory.Recycle(skillData);
			skillData = null;
		}
		if (monsterData != null)
		{
			ProtoFactory.Recycle(monsterData);
			monsterData = null;
		}
	}
}
