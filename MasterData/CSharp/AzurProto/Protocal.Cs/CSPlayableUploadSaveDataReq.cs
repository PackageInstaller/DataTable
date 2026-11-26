using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayableUploadSaveDataReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "save_data")]
	public List<PlayableSaveData> saveDatas { get; } = new List<PlayableSaveData>();

	[ProtoMember(2, Name = "key_id", IsRequired = true)]
	public uint keyId { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayableSaveData saveData in saveDatas)
		{
			if (saveData != null)
			{
				ProtoFactory.Recycle(saveData);
			}
		}
		saveDatas.Clear();
		keyId = 0u;
	}
}
