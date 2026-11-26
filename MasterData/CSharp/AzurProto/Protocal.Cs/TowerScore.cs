using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TowerScore : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curScore;

	private uint? __pbn__scoreTime;

	[ProtoMember(1, Name = "cur_score")]
	public uint curScore
	{
		get
		{
			return __pbn__curScore.GetValueOrDefault();
		}
		set
		{
			__pbn__curScore = value;
		}
	}

	[ProtoMember(2, Name = "score_time")]
	public uint scoreTime
	{
		get
		{
			return __pbn__scoreTime.GetValueOrDefault();
		}
		set
		{
			__pbn__scoreTime = value;
		}
	}

	[ProtoMember(3, Name = "score_reward_record")]
	public uint[] scoreRewardRecords { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurScore(uint curScore)
	{
		if (!ProtoPoolBase.CheckDefault(curScore))
		{
			this.curScore = curScore;
		}
	}

	public bool ShouldSerializeCurScore()
	{
		return __pbn__curScore.HasValue;
	}

	public void ResetCurScore()
	{
		__pbn__curScore = null;
	}

	public void SetScoreTime(uint scoreTime)
	{
		if (!ProtoPoolBase.CheckDefault(scoreTime))
		{
			this.scoreTime = scoreTime;
		}
	}

	public bool ShouldSerializeScoreTime()
	{
		return __pbn__scoreTime.HasValue;
	}

	public void ResetScoreTime()
	{
		__pbn__scoreTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurScore();
		ResetScoreTime();
		scoreRewardRecords = null;
	}
}
