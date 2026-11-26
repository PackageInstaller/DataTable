using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerFaceInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__faceData;

	[ProtoMember(1, Name = "face_data")]
	public byte[] faceData
	{
		get
		{
			return __pbn__faceData;
		}
		set
		{
			__pbn__faceData = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFaceData(byte[] faceData)
	{
		if (!ProtoPoolBase.CheckDefault(faceData))
		{
			this.faceData = faceData;
		}
	}

	public bool ShouldSerializeFaceData()
	{
		return __pbn__faceData != null;
	}

	public void ResetFaceData()
	{
		__pbn__faceData = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFaceData();
	}
}
