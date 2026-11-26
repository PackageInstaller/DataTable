using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpShopAllGoodData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__maxGoodNum;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "data")]
	public List<GrowUpShopGoodData> datas { get; } = new List<GrowUpShopGoodData>();

	[ProtoMember(3, Name = "max_good_num")]
	public uint maxGoodNum
	{
		get
		{
			return __pbn__maxGoodNum.GetValueOrDefault();
		}
		set
		{
			__pbn__maxGoodNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetMaxGoodNum(uint maxGoodNum)
	{
		if (!ProtoPoolBase.CheckDefault(maxGoodNum))
		{
			this.maxGoodNum = maxGoodNum;
		}
	}

	public bool ShouldSerializeMaxGoodNum()
	{
		return __pbn__maxGoodNum.HasValue;
	}

	public void ResetMaxGoodNum()
	{
		__pbn__maxGoodNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		foreach (GrowUpShopGoodData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
		ResetMaxGoodNum();
	}
}
