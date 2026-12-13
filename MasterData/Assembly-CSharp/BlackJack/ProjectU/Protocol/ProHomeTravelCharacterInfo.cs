using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelCharacterInfo : IMessage<ProHomeTravelCharacterInfo>, IMessage, IEquatable<ProHomeTravelCharacterInfo>, IDeepCloneable<ProHomeTravelCharacterInfo>
{
	private static readonly MessageParser<ProHomeTravelCharacterInfo> _parser = new MessageParser<ProHomeTravelCharacterInfo>(() => new ProHomeTravelCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int DailyMissionFieldNumber = 4;

	private int DailyMission_;

	public const int DailyReceivedGiftCountFieldNumber = 5;

	private int DailyReceivedGiftCount_;

	public const int ReceivedGiftStatisticalInfoFieldNumber = 6;

	private static readonly FieldCodec<ProDictionary> _repeated_ReceivedGiftStatisticalInfo_codec = FieldCodec.ForMessage(50u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ReceivedGiftStatisticalInfo_ = new RepeatedField<ProDictionary>();

	public const int ReceivedLevelRewardsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ReceivedLevelRewards_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> ReceivedLevelRewards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(287);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyMission
	{
		get
		{
			return DailyMission_;
		}
		set
		{
			DailyMission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyReceivedGiftCount
	{
		get
		{
			return DailyReceivedGiftCount_;
		}
		set
		{
			DailyReceivedGiftCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ReceivedGiftStatisticalInfo => ReceivedGiftStatisticalInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedLevelRewards => ReceivedLevelRewards_;

	[DebuggerNonUserCode]
	public ProHomeTravelCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelCharacterInfo(ProHomeTravelCharacterInfo _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		DailyMission_ = _1.DailyMission_;
		DailyReceivedGiftCount_ = _1.DailyReceivedGiftCount_;
		ReceivedGiftStatisticalInfo_ = _1.ReceivedGiftStatisticalInfo_.Clone();
		ReceivedLevelRewards_ = _1.ReceivedLevelRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelCharacterInfo Clone()
	{
		return new ProHomeTravelCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (DailyMission != _1.DailyMission)
		{
			return false;
		}
		if (DailyReceivedGiftCount != _1.DailyReceivedGiftCount)
		{
			return false;
		}
		if (!ReceivedGiftStatisticalInfo_.Equals(_1.ReceivedGiftStatisticalInfo_))
		{
			return false;
		}
		if (!ReceivedLevelRewards_.Equals(_1.ReceivedLevelRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (DailyMission != 0)
		{
			num ^= DailyMission.GetHashCode();
		}
		if (DailyReceivedGiftCount != 0)
		{
			num ^= DailyReceivedGiftCount.GetHashCode();
		}
		num ^= ReceivedGiftStatisticalInfo_.GetHashCode();
		num ^= ReceivedLevelRewards_.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
		}
		if (DailyMission != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DailyMission);
		}
		if (DailyReceivedGiftCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyReceivedGiftCount);
		}
		ReceivedGiftStatisticalInfo_.WriteTo(_1, _repeated_ReceivedGiftStatisticalInfo_codec);
		ReceivedLevelRewards_.WriteTo(_1, _repeated_ReceivedLevelRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (DailyMission != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyMission);
		}
		if (DailyReceivedGiftCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyReceivedGiftCount);
		}
		num += ReceivedGiftStatisticalInfo_.CalculateSize(_repeated_ReceivedGiftStatisticalInfo_codec);
		num += ReceivedLevelRewards_.CalculateSize(_repeated_ReceivedLevelRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeTravelCharacterInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.DailyMission != 0)
			{
				DailyMission = _1.DailyMission;
			}
			if (_1.DailyReceivedGiftCount != 0)
			{
				DailyReceivedGiftCount = _1.DailyReceivedGiftCount;
			}
			ReceivedGiftStatisticalInfo_.Add(_1.ReceivedGiftStatisticalInfo_);
			ReceivedLevelRewards_.Add(_1.ReceivedLevelRewards_);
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
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Exp = _1.ReadInt32();
				break;
			case 32u:
				DailyMission = _1.ReadInt32();
				break;
			case 40u:
				DailyReceivedGiftCount = _1.ReadInt32();
				break;
			case 50u:
				ReceivedGiftStatisticalInfo_.AddEntriesFrom(_1, _repeated_ReceivedGiftStatisticalInfo_codec);
				break;
			case 56u:
			case 58u:
				ReceivedLevelRewards_.AddEntriesFrom(_1, _repeated_ReceivedLevelRewards_codec);
				break;
			}
		}
	}
}
