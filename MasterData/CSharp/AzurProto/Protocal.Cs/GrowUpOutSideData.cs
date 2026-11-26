using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpOutSideData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__progressId;

	private uint? __pbn__level;

	[ProtoMember(1, Name = "progress_id")]
	public uint progressId
	{
		get
		{
			return __pbn__progressId.GetValueOrDefault();
		}
		set
		{
			__pbn__progressId = value;
		}
	}

	[ProtoMember(2, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProgressId(uint progressId)
	{
		if (!ProtoPoolBase.CheckDefault(progressId))
		{
			this.progressId = progressId;
		}
	}

	public bool ShouldSerializeProgressId()
	{
		return __pbn__progressId.HasValue;
	}

	public void ResetProgressId()
	{
		__pbn__progressId = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProgressId();
		ResetLevel();
	}
}
