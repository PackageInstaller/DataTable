using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOrnamentGradeUp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__targetGuid;

	[ProtoMember(1, Name = "target_guid")]
	public uint targetGuid
	{
		get
		{
			return __pbn__targetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetGuid = value;
		}
	}

	[ProtoMember(2, Name = "material_guids")]
	public uint[] materialGuids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetGuid(uint targetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetGuid))
		{
			this.targetGuid = targetGuid;
		}
	}

	public bool ShouldSerializeTargetGuid()
	{
		return __pbn__targetGuid.HasValue;
	}

	public void ResetTargetGuid()
	{
		__pbn__targetGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetGuid();
		materialGuids = null;
	}
}
