using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpFinalWinStartList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__startingId;

	private ulong? __pbn__score;

	[ProtoMember(1, Name = "starting_id")]
	public uint startingId
	{
		get
		{
			return __pbn__startingId.GetValueOrDefault();
		}
		set
		{
			__pbn__startingId = value;
		}
	}

	[ProtoMember(2, Name = "score")]
	public ulong score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(3, Name = "assist_chars")]
	public List<GrowUpTrainAssistCharData> assistChars { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(4, Name = "finish_ends")]
	public uint[] finishEnds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStartingId(uint startingId)
	{
		if (!ProtoPoolBase.CheckDefault(startingId))
		{
			this.startingId = startingId;
		}
	}

	public bool ShouldSerializeStartingId()
	{
		return __pbn__startingId.HasValue;
	}

	public void ResetStartingId()
	{
		__pbn__startingId = null;
	}

	public void SetScore(ulong score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStartingId();
		ResetScore();
		foreach (GrowUpTrainAssistCharData assistChar in assistChars)
		{
			if (assistChar != null)
			{
				ProtoFactory.Recycle(assistChar);
			}
		}
		assistChars.Clear();
		finishEnds = null;
	}
}
