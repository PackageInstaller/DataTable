using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSDeleteSavePoint : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__saveId;

	[ProtoMember(1, Name = "save_id")]
	public uint saveId
	{
		get
		{
			return __pbn__saveId.GetValueOrDefault();
		}
		set
		{
			__pbn__saveId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSaveId(uint saveId)
	{
		if (!ProtoPoolBase.CheckDefault(saveId))
		{
			this.saveId = saveId;
		}
	}

	public bool ShouldSerializeSaveId()
	{
		return __pbn__saveId.HasValue;
	}

	public void ResetSaveId()
	{
		__pbn__saveId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSaveId();
	}
}
