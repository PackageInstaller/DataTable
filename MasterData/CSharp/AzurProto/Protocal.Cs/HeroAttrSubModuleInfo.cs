using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroAttrSubModuleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__subModuleId;

	[ProtoMember(1, Name = "sub_module_id")]
	public uint subModuleId
	{
		get
		{
			return __pbn__subModuleId.GetValueOrDefault();
		}
		set
		{
			__pbn__subModuleId = value;
		}
	}

	[ProtoMember(2, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(3, Name = "skills")]
	public FightSkillInfo skills { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSubModuleId(uint subModuleId)
	{
		if (!ProtoPoolBase.CheckDefault(subModuleId))
		{
			this.subModuleId = subModuleId;
		}
	}

	public bool ShouldSerializeSubModuleId()
	{
		return __pbn__subModuleId.HasValue;
	}

	public void ResetSubModuleId()
	{
		__pbn__subModuleId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSubModuleId();
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		if (skills != null)
		{
			ProtoFactory.Recycle(skills);
			skills = null;
		}
	}
}
