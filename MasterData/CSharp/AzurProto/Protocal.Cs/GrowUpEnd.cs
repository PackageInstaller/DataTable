using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEnd : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__state;

	private ulong? __pbn__historyTopRating;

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

	[ProtoMember(2, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(3, Name = "history_top_rating")]
	public ulong historyTopRating
	{
		get
		{
			return __pbn__historyTopRating.GetValueOrDefault();
		}
		set
		{
			__pbn__historyTopRating = value;
		}
	}

	[ProtoMember(4, Name = "chrs")]
	public List<GrowUpTrainAssistCharData> chrs { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(5, Name = "attrs")]
	public List<GrowUpTrainAttr> attrs { get; } = new List<GrowUpTrainAttr>();

	[ProtoMember(6, Name = "trails")]
	public List<GrowUpTrailData> trails { get; } = new List<GrowUpTrailData>();

	[ProtoMember(7, Name = "starting_ids")]
	public uint[] startingIds { get; set; }

	[ProtoMember(8, Name = "credit_card")]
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

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetHistoryTopRating(ulong historyTopRating)
	{
		if (!ProtoPoolBase.CheckDefault(historyTopRating))
		{
			this.historyTopRating = historyTopRating;
		}
	}

	public bool ShouldSerializeHistoryTopRating()
	{
		return __pbn__historyTopRating.HasValue;
	}

	public void ResetHistoryTopRating()
	{
		__pbn__historyTopRating = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetState();
		ResetHistoryTopRating();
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
