using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SummonTimelinePlaySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__play;

	private ulong? __pbn__startTime;

	private bool? __pbn__isKeySummon;

	[ProtoMember(1, Name = "play")]
	public bool play
	{
		get
		{
			return __pbn__play == true;
		}
		set
		{
			__pbn__play = value;
		}
	}

	[ProtoMember(2, Name = "start_time")]
	public ulong startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(3, Name = "is_key_summon")]
	public bool isKeySummon
	{
		get
		{
			return __pbn__isKeySummon == true;
		}
		set
		{
			__pbn__isKeySummon = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlay(bool play)
	{
		if (!ProtoPoolBase.CheckDefault(play))
		{
			this.play = play;
		}
	}

	public bool ShouldSerializePlay()
	{
		return __pbn__play.HasValue;
	}

	public void ResetPlay()
	{
		__pbn__play = null;
	}

	public void SetStartTime(ulong startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetIsKeySummon(bool isKeySummon)
	{
		if (!ProtoPoolBase.CheckDefault(isKeySummon))
		{
			this.isKeySummon = isKeySummon;
		}
	}

	public bool ShouldSerializeIsKeySummon()
	{
		return __pbn__isKeySummon.HasValue;
	}

	public void ResetIsKeySummon()
	{
		__pbn__isKeySummon = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlay();
		ResetStartTime();
		ResetIsKeySummon();
	}
}
