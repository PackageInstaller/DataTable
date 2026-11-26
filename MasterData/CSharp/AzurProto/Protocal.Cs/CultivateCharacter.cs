using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CultivateCharacter : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__moodLevel;

	private uint? __pbn__result;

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

	[ProtoMember(2, Name = "result")]
	public uint result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(3, Name = "traits")]
	public uint[] traits { get; set; }

	[ProtoMember(4, Name = "attrs")]
	public List<CultivateFloatEntry> attrs { get; } = new List<CultivateFloatEntry>();

	[ProtoMember(5, Name = "extra_bases")]
	public List<GrowUpTrainAssistCharData> extraBases { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(6, Name = "companions")]
	public List<GrowUpTrainAssistCharData> companions { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(7, Name = "bonds")]
	public List<GrowUpTrainAssistCharData> bonds { get; } = new List<GrowUpTrainAssistCharData>();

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

	public void SetResult(uint result)
	{
		if (!ProtoPoolBase.CheckDefault(result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMoodLevel();
		ResetResult();
		traits = null;
		foreach (CultivateFloatEntry attr in attrs)
		{
			if (attr != null)
			{
				ProtoFactory.Recycle(attr);
			}
		}
		attrs.Clear();
		foreach (GrowUpTrainAssistCharData extraBasis in extraBases)
		{
			if (extraBasis != null)
			{
				ProtoFactory.Recycle(extraBasis);
			}
		}
		extraBases.Clear();
		foreach (GrowUpTrainAssistCharData companion in companions)
		{
			if (companion != null)
			{
				ProtoFactory.Recycle(companion);
			}
		}
		companions.Clear();
		foreach (GrowUpTrainAssistCharData bond in bonds)
		{
			if (bond != null)
			{
				ProtoFactory.Recycle(bond);
			}
		}
		bonds.Clear();
	}
}
