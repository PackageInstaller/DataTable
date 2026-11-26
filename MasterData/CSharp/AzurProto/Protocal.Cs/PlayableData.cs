using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayableData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	private uint? __pbn__finishStep;

	private uint? __pbn__status;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	[ProtoMember(3, Name = "finish_step")]
	public uint finishStep
	{
		get
		{
			return __pbn__finishStep.GetValueOrDefault();
		}
		set
		{
			__pbn__finishStep = value;
		}
	}

	[ProtoMember(4, Name = "sub_datas")]
	public List<PlayableSubData> subDatas { get; } = new List<PlayableSubData>();

	[ProtoMember(5, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(6, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public void SetFinishStep(uint finishStep)
	{
		if (!ProtoPoolBase.CheckDefault(finishStep))
		{
			this.finishStep = finishStep;
		}
	}

	public bool ShouldSerializeFinishStep()
	{
		return __pbn__finishStep.HasValue;
	}

	public void ResetFinishStep()
	{
		__pbn__finishStep = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayId();
		ResetFinishStep();
		foreach (PlayableSubData subData in subDatas)
		{
			if (subData != null)
			{
				ProtoFactory.Recycle(subData);
			}
		}
		subDatas.Clear();
		ResetStatus();
		ResetTime();
	}
}
