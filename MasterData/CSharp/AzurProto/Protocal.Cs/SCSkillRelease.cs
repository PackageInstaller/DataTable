using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCSkillRelease : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uintId;

	[ProtoMember(1, Name = "uint_id")]
	public ulong uintId
	{
		get
		{
			return __pbn__uintId.GetValueOrDefault();
		}
		set
		{
			__pbn__uintId = value;
		}
	}

	[ProtoMember(2, Name = "skill")]
	public SkillInfo skill { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUintId(ulong uintId)
	{
		if (!ProtoPoolBase.CheckDefault(uintId))
		{
			this.uintId = uintId;
		}
	}

	public bool ShouldSerializeUintId()
	{
		return __pbn__uintId.HasValue;
	}

	public void ResetUintId()
	{
		__pbn__uintId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUintId();
		if (skill != null)
		{
			ProtoFactory.Recycle(skill);
			skill = null;
		}
	}
}
