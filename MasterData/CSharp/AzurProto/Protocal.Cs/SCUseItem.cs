using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCUseItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__ret;

	[ProtoMember(1, Name = "ret")]
	public uint ret
	{
		get
		{
			return __pbn__ret.GetValueOrDefault();
		}
		set
		{
			__pbn__ret = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRet(uint ret)
	{
		if (!ProtoPoolBase.CheckDefault(ret))
		{
			this.ret = ret;
		}
	}

	public bool ShouldSerializeRet()
	{
		return __pbn__ret.HasValue;
	}

	public void ResetRet()
	{
		__pbn__ret = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRet();
	}
}
