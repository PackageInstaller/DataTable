using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEndData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private ulong? __pbn__topRating;

	[ProtoMember(1, Name = "id")]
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

	[ProtoMember(2, Name = "top_rating")]
	public ulong topRating
	{
		get
		{
			return __pbn__topRating.GetValueOrDefault();
		}
		set
		{
			__pbn__topRating = value;
		}
	}

	[ProtoMember(3, Name = "chrs")]
	public List<GrowUpTrainAssistCharData> chrs { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(4, Name = "attrs")]
	public List<GrowUpTrainAttr> attrs { get; } = new List<GrowUpTrainAttr>();

	[ProtoMember(5, Name = "trails")]
	public List<GrowUpTrailData> trails { get; } = new List<GrowUpTrailData>();

	[ProtoMember(6, Name = "starting_ids")]
	public uint[] startingIds { get; set; }

	[ProtoMember(7, Name = "credit_card")]
	public ActivityCreditCardBase creditCard { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetTopRating(ulong topRating)
	{
		if (!ProtoPoolBase.CheckDefault(topRating))
		{
			this.topRating = topRating;
		}
	}

	public bool ShouldSerializeTopRating()
	{
		return __pbn__topRating.HasValue;
	}

	public void ResetTopRating()
	{
		__pbn__topRating = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetTopRating();
		foreach (GrowUpTrainAssistCharData chr in chrs)
		{
			if (chr != null)
			{
				ProtoFactory.Recycle(chr);
			}
		}
		chrs.Clear();
		foreach (GrowUpTrainAttr attr in attrs)
		{
			if (attr != null)
			{
				ProtoFactory.Recycle(attr);
			}
		}
		attrs.Clear();
		foreach (GrowUpTrailData trail in trails)
		{
			if (trail != null)
			{
				ProtoFactory.Recycle(trail);
			}
		}
		trails.Clear();
		startingIds = null;
		if (creditCard != null)
		{
			ProtoFactory.Recycle(creditCard);
			creditCard = null;
		}
	}
}
