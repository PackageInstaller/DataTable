using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayableStep : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isStep;

	private uint? __pbn__finishStep;

	private uint? __pbn__playId;

	[ProtoMember(2, Name = "is_step")]
	public bool isStep
	{
		get
		{
			return __pbn__isStep == true;
		}
		set
		{
			__pbn__isStep = value;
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

	[ProtoMember(4, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(5, Name = "sub_datas")]
	public List<PlayableSubData> subDatas { get; } = new List<PlayableSubData>();

	[ProtoMember(6)]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsStep(bool isStep)
	{
		if (!ProtoPoolBase.CheckDefault(isStep))
		{
			this.isStep = isStep;
		}
	}

	public bool ShouldSerializeIsStep()
	{
		return __pbn__isStep.HasValue;
	}

	public void ResetIsStep()
	{
		__pbn__isStep = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsStep();
		ResetFinishStep();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		foreach (PlayableSubData subData in subDatas)
		{
			if (subData != null)
			{
				ProtoFactory.Recycle(subData);
			}
		}
		subDatas.Clear();
		ResetPlayId();
	}
}
