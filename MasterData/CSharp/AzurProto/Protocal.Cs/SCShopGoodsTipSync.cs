using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCShopGoodsTipSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isAll;

	[ProtoMember(1)]
	public uint[] tipInfos { get; set; }

	[ProtoMember(2)]
	public bool isAll
	{
		get
		{
			return __pbn__isAll == true;
		}
		set
		{
			__pbn__isAll = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsAll(bool isAll)
	{
		if (!ProtoPoolBase.CheckDefault(isAll))
		{
			this.isAll = isAll;
		}
	}

	public bool ShouldSerializeIsAll()
	{
		return __pbn__isAll.HasValue;
	}

	public void ResetIsAll()
	{
		__pbn__isAll = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		tipInfos = null;
		ResetIsAll();
	}
}
