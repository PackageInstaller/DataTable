using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PartInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__id;

	private uint? __pbn__stocks;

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

	[ProtoMember(2, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(3, Name = "colors")]
	public List<ColorPair> colors { get; } = new List<ColorPair>();

	[ProtoMember(4, Name = "color_formular_ids")]
	public uint[] colorFormularIds { get; set; }

	[ProtoMember(5, Name = "stocks")]
	public uint stocks
	{
		get
		{
			return __pbn__stocks.GetValueOrDefault();
		}
		set
		{
			__pbn__stocks = value;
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

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetStocks(uint stocks)
	{
		if (!ProtoPoolBase.CheckDefault(stocks))
		{
			this.stocks = stocks;
		}
	}

	public bool ShouldSerializeStocks()
	{
		return __pbn__stocks.HasValue;
	}

	public void ResetStocks()
	{
		__pbn__stocks = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetId();
		foreach (ColorPair color in colors)
		{
			if (color != null)
			{
				ProtoFactory.Recycle(color);
			}
		}
		colors.Clear();
		colorFormularIds = null;
		ResetStocks();
	}
}
