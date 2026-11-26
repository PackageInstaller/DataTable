using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelArenaScoreInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__camp;

	private uint? __pbn__score;

	[ProtoMember(1, Name = "camp")]
	public uint camp
	{
		get
		{
			return __pbn__camp.GetValueOrDefault();
		}
		set
		{
			__pbn__camp = value;
		}
	}

	[ProtoMember(2, Name = "score")]
	public uint score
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCamp(uint camp)
	{
		if (!ProtoPoolBase.CheckDefault(camp))
		{
			this.camp = camp;
		}
	}

	public bool ShouldSerializeCamp()
	{
		return __pbn__camp.HasValue;
	}

	public void ResetCamp()
	{
		__pbn__camp = null;
	}

	public void SetScore(uint score)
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
		ResetCamp();
		ResetScore();
	}
}
