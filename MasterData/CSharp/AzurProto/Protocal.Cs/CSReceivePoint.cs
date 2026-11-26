using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReceivePoint : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pointId;

	[ProtoMember(1, Name = "point_id")]
	public uint pointId
	{
		get
		{
			return __pbn__pointId.GetValueOrDefault();
		}
		set
		{
			__pbn__pointId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPointId(uint pointId)
	{
		if (!ProtoPoolBase.CheckDefault(pointId))
		{
			this.pointId = pointId;
		}
	}

	public bool ShouldSerializePointId()
	{
		return __pbn__pointId.HasValue;
	}

	public void ResetPointId()
	{
		__pbn__pointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPointId();
	}
}
