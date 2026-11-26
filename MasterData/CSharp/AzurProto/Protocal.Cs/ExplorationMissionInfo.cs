using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExplorationMissionInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__explorationId;

	private uint? __pbn__num;

	private bool? __pbn__complete;

	[ProtoMember(1, Name = "exploration_id")]
	public uint explorationId
	{
		get
		{
			return __pbn__explorationId.GetValueOrDefault();
		}
		set
		{
			__pbn__explorationId = value;
		}
	}

	[ProtoMember(2, Name = "num")]
	public uint num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	[ProtoMember(3, Name = "complete")]
	public bool complete
	{
		get
		{
			return __pbn__complete == true;
		}
		set
		{
			__pbn__complete = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetExplorationId(uint explorationId)
	{
		if (!ProtoPoolBase.CheckDefault(explorationId))
		{
			this.explorationId = explorationId;
		}
	}

	public bool ShouldSerializeExplorationId()
	{
		return __pbn__explorationId.HasValue;
	}

	public void ResetExplorationId()
	{
		__pbn__explorationId = null;
	}

	public void SetNum(uint num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public void SetComplete(bool complete)
	{
		if (!ProtoPoolBase.CheckDefault(complete))
		{
			this.complete = complete;
		}
	}

	public bool ShouldSerializeComplete()
	{
		return __pbn__complete.HasValue;
	}

	public void ResetComplete()
	{
		__pbn__complete = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetExplorationId();
		ResetNum();
		ResetComplete();
	}
}
