using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChangeDungeonStatus : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__result;

	[ProtoMember(1, Name = "result")]
	public uint result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(2, Name = "obj_ids")]
	public uint[] objIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetResult(uint result)
	{
		if (!ProtoPoolBase.CheckDefault(result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetResult();
		objIds = null;
	}
}
