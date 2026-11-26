using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnhanceOrnament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__suc;

	[ProtoMember(1, Name = "suc")]
	public bool suc
	{
		get
		{
			return __pbn__suc == true;
		}
		set
		{
			__pbn__suc = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSuc(bool suc)
	{
		if (!ProtoPoolBase.CheckDefault(suc))
		{
			this.suc = suc;
		}
	}

	public bool ShouldSerializeSuc()
	{
		return __pbn__suc.HasValue;
	}

	public void ResetSuc()
	{
		__pbn__suc = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSuc();
	}
}
