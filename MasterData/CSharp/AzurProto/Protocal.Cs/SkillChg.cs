using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillChg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private bool? __pbn__forceFlush;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "skill_info")]
	public List<SkillCD> skillInfoes { get; } = new List<SkillCD>();

	[ProtoMember(3, Name = "force_flush")]
	public bool forceFlush
	{
		get
		{
			return __pbn__forceFlush == true;
		}
		set
		{
			__pbn__forceFlush = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetForceFlush(bool forceFlush)
	{
		if (!ProtoPoolBase.CheckDefault(forceFlush))
		{
			this.forceFlush = forceFlush;
		}
	}

	public bool ShouldSerializeForceFlush()
	{
		return __pbn__forceFlush.HasValue;
	}

	public void ResetForceFlush()
	{
		__pbn__forceFlush = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		foreach (SkillCD skillInfo in skillInfoes)
		{
			if (skillInfo != null)
			{
				ProtoFactory.Recycle(skillInfo);
			}
		}
		skillInfoes.Clear();
		ResetForceFlush();
	}
}
