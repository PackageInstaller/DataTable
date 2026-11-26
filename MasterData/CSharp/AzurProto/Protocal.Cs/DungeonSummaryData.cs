using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonSummaryData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__currentDifficulty;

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

	[ProtoMember(2, Name = "current_difficulty")]
	public uint currentDifficulty
	{
		get
		{
			return __pbn__currentDifficulty.GetValueOrDefault();
		}
		set
		{
			__pbn__currentDifficulty = value;
		}
	}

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

	public void SetCurrentDifficulty(uint currentDifficulty)
	{
		if (!ProtoPoolBase.CheckDefault(currentDifficulty))
		{
			this.currentDifficulty = currentDifficulty;
		}
	}

	public bool ShouldSerializeCurrentDifficulty()
	{
		return __pbn__currentDifficulty.HasValue;
	}

	public void ResetCurrentDifficulty()
	{
		__pbn__currentDifficulty = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetCurrentDifficulty();
	}
}
