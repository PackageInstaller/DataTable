using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldDifficultyRedPoint : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__difficulty;

	private bool? __pbn__redpoint;

	[ProtoMember(1, Name = "difficulty")]
	public uint difficulty
	{
		get
		{
			return __pbn__difficulty.GetValueOrDefault();
		}
		set
		{
			__pbn__difficulty = value;
		}
	}

	[ProtoMember(2, Name = "redpoint")]
	public bool redpoint
	{
		get
		{
			return __pbn__redpoint == true;
		}
		set
		{
			__pbn__redpoint = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDifficulty(uint difficulty)
	{
		if (!ProtoPoolBase.CheckDefault(difficulty))
		{
			this.difficulty = difficulty;
		}
	}

	public bool ShouldSerializeDifficulty()
	{
		return __pbn__difficulty.HasValue;
	}

	public void ResetDifficulty()
	{
		__pbn__difficulty = null;
	}

	public void SetRedpoint(bool redpoint)
	{
		if (!ProtoPoolBase.CheckDefault(redpoint))
		{
			this.redpoint = redpoint;
		}
	}

	public bool ShouldSerializeRedpoint()
	{
		return __pbn__redpoint.HasValue;
	}

	public void ResetRedpoint()
	{
		__pbn__redpoint = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDifficulty();
		ResetRedpoint();
	}
}
