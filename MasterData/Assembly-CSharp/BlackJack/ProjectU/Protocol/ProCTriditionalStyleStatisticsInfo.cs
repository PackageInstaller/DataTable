using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCTriditionalStyleStatisticsInfo : IMessage<ProCTriditionalStyleStatisticsInfo>, IMessage, IEquatable<ProCTriditionalStyleStatisticsInfo>, IDeepCloneable<ProCTriditionalStyleStatisticsInfo>
{
	private static readonly MessageParser<ProCTriditionalStyleStatisticsInfo> _parser = new MessageParser<ProCTriditionalStyleStatisticsInfo>(() => new ProCTriditionalStyleStatisticsInfo());

	private UnknownFieldSet _unknownFields;

	public const int TotalWaveFieldNumber = 1;

	private int TotalWave_;

	public const int ExploreLevelFieldNumber = 2;

	private int ExploreLevel_;

	public const int WeaponBufNumFieldNumber = 3;

	private int WeaponBufNum_;

	public const int SecretItemBufNumFieldNumber = 4;

	private int SecretItemBufNum_;

	public const int HighLevelBufNumFieldNumber = 5;

	private int HighLevelBufNum_;

	public const int TotalScoreFieldNumber = 6;

	private int TotalScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCTriditionalStyleStatisticsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(190);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TotalWave
	{
		get
		{
			return TotalWave_;
		}
		set
		{
			TotalWave_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExploreLevel
	{
		get
		{
			return ExploreLevel_;
		}
		set
		{
			ExploreLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponBufNum
	{
		get
		{
			return WeaponBufNum_;
		}
		set
		{
			WeaponBufNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecretItemBufNum
	{
		get
		{
			return SecretItemBufNum_;
		}
		set
		{
			SecretItemBufNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighLevelBufNum
	{
		get
		{
			return HighLevelBufNum_;
		}
		set
		{
			HighLevelBufNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalScore
	{
		get
		{
			return TotalScore_;
		}
		set
		{
			TotalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleStatisticsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleStatisticsInfo(ProCTriditionalStyleStatisticsInfo _1)
		: this()
	{
		TotalWave_ = _1.TotalWave_;
		ExploreLevel_ = _1.ExploreLevel_;
		WeaponBufNum_ = _1.WeaponBufNum_;
		SecretItemBufNum_ = _1.SecretItemBufNum_;
		HighLevelBufNum_ = _1.HighLevelBufNum_;
		TotalScore_ = _1.TotalScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleStatisticsInfo Clone()
	{
		return new ProCTriditionalStyleStatisticsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCTriditionalStyleStatisticsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCTriditionalStyleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TotalWave != _1.TotalWave)
		{
			return false;
		}
		if (ExploreLevel != _1.ExploreLevel)
		{
			return false;
		}
		if (WeaponBufNum != _1.WeaponBufNum)
		{
			return false;
		}
		if (SecretItemBufNum != _1.SecretItemBufNum)
		{
			return false;
		}
		if (HighLevelBufNum != _1.HighLevelBufNum)
		{
			return false;
		}
		if (TotalScore != _1.TotalScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TotalWave != 0)
		{
			num ^= TotalWave.GetHashCode();
		}
		if (ExploreLevel != 0)
		{
			num ^= ExploreLevel.GetHashCode();
		}
		if (WeaponBufNum != 0)
		{
			num ^= WeaponBufNum.GetHashCode();
		}
		if (SecretItemBufNum != 0)
		{
			num ^= SecretItemBufNum.GetHashCode();
		}
		if (HighLevelBufNum != 0)
		{
			num ^= HighLevelBufNum.GetHashCode();
		}
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (TotalWave != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TotalWave);
		}
		if (ExploreLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ExploreLevel);
		}
		if (WeaponBufNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WeaponBufNum);
		}
		if (SecretItemBufNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SecretItemBufNum);
		}
		if (HighLevelBufNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HighLevelBufNum);
		}
		if (TotalScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalScore);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TotalWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalWave);
		}
		if (ExploreLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreLevel);
		}
		if (WeaponBufNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBufNum);
		}
		if (SecretItemBufNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecretItemBufNum);
		}
		if (HighLevelBufNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighLevelBufNum);
		}
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCTriditionalStyleStatisticsInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TotalWave != 0)
			{
				TotalWave = _1.TotalWave;
			}
			if (_1.ExploreLevel != 0)
			{
				ExploreLevel = _1.ExploreLevel;
			}
			if (_1.WeaponBufNum != 0)
			{
				WeaponBufNum = _1.WeaponBufNum;
			}
			if (_1.SecretItemBufNum != 0)
			{
				SecretItemBufNum = _1.SecretItemBufNum;
			}
			if (_1.HighLevelBufNum != 0)
			{
				HighLevelBufNum = _1.HighLevelBufNum;
			}
			if (_1.TotalScore != 0)
			{
				TotalScore = _1.TotalScore;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				TotalWave = _1.ReadInt32();
				break;
			case 16u:
				ExploreLevel = _1.ReadInt32();
				break;
			case 24u:
				WeaponBufNum = _1.ReadInt32();
				break;
			case 32u:
				SecretItemBufNum = _1.ReadInt32();
				break;
			case 40u:
				HighLevelBufNum = _1.ReadInt32();
				break;
			case 48u:
				TotalScore = _1.ReadInt32();
				break;
			}
		}
	}
}
