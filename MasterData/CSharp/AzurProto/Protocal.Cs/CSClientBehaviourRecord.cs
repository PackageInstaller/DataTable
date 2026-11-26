using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSClientBehaviourRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__key;

	[ProtoMember(1, Name = "key")]
	public uint key
	{
		get
		{
			return __pbn__key.GetValueOrDefault();
		}
		set
		{
			__pbn__key = value;
		}
	}

	[ProtoMember(4, Name = "args")]
	public uint[] args { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKey(uint key)
	{
		if (!ProtoPoolBase.CheckDefault(key))
		{
			this.key = key;
		}
	}

	public bool ShouldSerializeKey()
	{
		return __pbn__key.HasValue;
	}

	public void ResetKey()
	{
		__pbn__key = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKey();
		args = null;
	}
}
