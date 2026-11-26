using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayableSaveData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__saveData;

	[ProtoMember(1, Name = "play_id", IsRequired = true)]
	public uint playId { get; set; }

	[ProtoMember(2, Name = "sub_id", IsRequired = true)]
	public uint subId { get; set; }

	[ProtoMember(3, Name = "save_data")]
	public byte[] saveData
	{
		get
		{
			return __pbn__saveData;
		}
		set
		{
			__pbn__saveData = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSaveData(byte[] saveData)
	{
		if (!ProtoPoolBase.CheckDefault(saveData))
		{
			this.saveData = saveData;
		}
	}

	public bool ShouldSerializeSaveData()
	{
		return __pbn__saveData != null;
	}

	public void ResetSaveData()
	{
		__pbn__saveData = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		playId = 0u;
		subId = 0u;
		ResetSaveData();
	}
}
