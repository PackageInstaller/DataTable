using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationLevelInfo : IMessage<ProGDTribulationLevelInfo>, IMessage, IEquatable<ProGDTribulationLevelInfo>, IDeepCloneable<ProGDTribulationLevelInfo>
{
	private static readonly MessageParser<ProGDTribulationLevelInfo> _parser = new MessageParser<ProGDTribulationLevelInfo>(() => new ProGDTribulationLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIDFieldNumber = 1;

	private int LevelID_;

	public const int FirstPassFieldNumber = 2;

	private bool FirstPass_;

	public const int LimitTreasureInfosFieldNumber = 3;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_LimitTreasureInfos_codec = FieldCodec.ForMessage(26u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> LimitTreasureInfos_ = new RepeatedField<ProInt2BoolPair>();

	public const int BattleRecordInfosFieldNumber = 4;

	private static readonly FieldCodec<ProGDTribulationBattleRecordInfo> _repeated_BattleRecordInfos_codec = FieldCodec.ForMessage(34u, ProGDTribulationBattleRecordInfo.Parser);

	private readonly RepeatedField<ProGDTribulationBattleRecordInfo> BattleRecordInfos_ = new RepeatedField<ProGDTribulationBattleRecordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelID
	{
		get
		{
			return LevelID_;
		}
		set
		{
			LevelID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstPass
	{
		get
		{
			return FirstPass_;
		}
		set
		{
			FirstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> LimitTreasureInfos => LimitTreasureInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationBattleRecordInfo> BattleRecordInfos => BattleRecordInfos_;

	[DebuggerNonUserCode]
	public ProGDTribulationLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationLevelInfo(ProGDTribulationLevelInfo p1)
		: this()
	{
		LevelID_ = p1.LevelID_;
		FirstPass_ = p1.FirstPass_;
		LimitTreasureInfos_ = p1.LimitTreasureInfos_.Clone();
		BattleRecordInfos_ = p1.BattleRecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationLevelInfo Clone()
	{
		return new ProGDTribulationLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelID != p1.LevelID)
		{
			return false;
		}
		if (FirstPass != p1.FirstPass)
		{
			return false;
		}
		if (!LimitTreasureInfos_.Equals(p1.LimitTreasureInfos_))
		{
			return false;
		}
		if (!BattleRecordInfos_.Equals(p1.BattleRecordInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelID != 0)
		{
			num ^= LevelID.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		num ^= LimitTreasureInfos_.GetHashCode();
		num ^= BattleRecordInfos_.GetHashCode();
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
		if (LevelID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelID);
		}
		if (FirstPass)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(FirstPass);
		}
		LimitTreasureInfos_.WriteTo(p1, _repeated_LimitTreasureInfos_codec);
		BattleRecordInfos_.WriteTo(p1, _repeated_BattleRecordInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelID);
		}
		if (FirstPass)
		{
			num += 2;
		}
		num += LimitTreasureInfos_.CalculateSize(_repeated_LimitTreasureInfos_codec);
		num += BattleRecordInfos_.CalculateSize(_repeated_BattleRecordInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelID != 0)
			{
				LevelID = p1.LevelID;
			}
			if (p1.FirstPass)
			{
				FirstPass = p1.FirstPass;
			}
			LimitTreasureInfos_.Add(p1.LimitTreasureInfos_);
			BattleRecordInfos_.Add(p1.BattleRecordInfos_);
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
				LevelID = p1.ReadInt32();
				break;
			case 16u:
				FirstPass = p1.ReadBool();
				break;
			case 26u:
				LimitTreasureInfos_.AddEntriesFrom(p1, _repeated_LimitTreasureInfos_codec);
				break;
			case 34u:
				BattleRecordInfos_.AddEntriesFrom(p1, _repeated_BattleRecordInfos_codec);
				break;
			}
		}
	}
}
