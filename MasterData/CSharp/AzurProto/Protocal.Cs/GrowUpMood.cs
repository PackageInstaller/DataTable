using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpMood : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__moodLevel;

	[ProtoMember(1, Name = "mood_level")]
	public uint moodLevel
	{
		get
		{
			return __pbn__moodLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__moodLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMoodLevel(uint moodLevel)
	{
		if (!ProtoPoolBase.CheckDefault(moodLevel))
		{
			this.moodLevel = moodLevel;
		}
	}

	public bool ShouldSerializeMoodLevel()
	{
		return __pbn__moodLevel.HasValue;
	}

	public void ResetMoodLevel()
	{
		__pbn__moodLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMoodLevel();
	}
}
