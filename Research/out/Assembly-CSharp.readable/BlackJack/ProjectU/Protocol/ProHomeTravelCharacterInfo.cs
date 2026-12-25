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
	public ProHomeTravelCharacterInfo(ProHomeTravelCharacterInfo p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		DailyMission_ = p1.DailyMission_;
		DailyReceivedGiftCount_ = p1.DailyReceivedGiftCount_;
		ReceivedGiftStatisticalInfo_ = p1.ReceivedGiftStatisticalInfo_.Clone();
		ReceivedLevelRewards_ = p1.ReceivedLevelRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelCharacterInfo Clone()
	{
		return new ProHomeTravelCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (DailyMission != p1.DailyMission)
		{
			return false;
		}
		if (DailyReceivedGiftCount != p1.DailyReceivedGiftCount)
		{
			return false;
		}
		if (!ReceivedGiftStatisticalInfo_.Equals(p1.ReceivedGiftStatisticalInfo_))
		{
			return false;
		}
		if (!ReceivedLevelRewards_.Equals(p1.ReceivedLevelRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
		}
		if (DailyMission != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DailyMission);
		}
		if (DailyReceivedGiftCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DailyReceivedGiftCount);
		}
		ReceivedGiftStatisticalInfo_.WriteTo(p1, _repeated_ReceivedGiftStatisticalInfo_codec);
		ReceivedLevelRewards_.WriteTo(p1, _repeated_ReceivedLevelRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProHomeTravelCharacterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.DailyMission != 0)
			{
				DailyMission = p1.DailyMission;
			}
			if (p1.DailyReceivedGiftCount != 0)
			{
				DailyReceivedGiftCount = p1.DailyReceivedGiftCount;
			}
			ReceivedGiftStatisticalInfo_.Add(p1.ReceivedGiftStatisticalInfo_);
			ReceivedLevelRewards_.Add(p1.ReceivedLevelRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				CharacterId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Exp = p1.ReadInt32();
				break;
			case 32u:
				DailyMission = p1.ReadInt32();
				break;
			case 40u:
				DailyReceivedGiftCount = p1.ReadInt32();
				break;
			case 50u:
				ReceivedGiftStatisticalInfo_.AddEntriesFrom(p1, _repeated_ReceivedGiftStatisticalInfo_codec);
				break;
			case 56u:
			case 58u:
				ReceivedLevelRewards_.AddEntriesFrom(p1, _repeated_ReceivedLevelRewards_codec);
				break;
			}
		}
	}
}
