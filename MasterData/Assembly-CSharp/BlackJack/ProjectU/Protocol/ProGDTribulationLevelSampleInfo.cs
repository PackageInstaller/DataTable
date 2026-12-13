using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationLevelSampleInfo : IMessage<ProGDTribulationLevelSampleInfo>, IMessage, IEquatable<ProGDTribulationLevelSampleInfo>, IDeepCloneable<ProGDTribulationLevelSampleInfo>
{
	private static readonly MessageParser<ProGDTribulationLevelSampleInfo> _parser = new MessageParser<ProGDTribulationLevelSampleInfo>(() => new ProGDTribulationLevelSampleInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIDFieldNumber = 1;

	private int LevelID_;

	public const int BattleRecordInfosFieldNumber = 2;

	private static readonly FieldCodec<ProGDTribulationBattleRecordInfo> _repeated_BattleRecordInfos_codec = FieldCodec.ForMessage(18u, ProGDTribulationBattleRecordInfo.Parser);

	private readonly RepeatedField<ProGDTribulationBattleRecordInfo> BattleRecordInfos_ = new RepeatedField<ProGDTribulationBattleRecordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationLevelSampleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProGDTribulationBattleRecordInfo> BattleRecordInfos => BattleRecordInfos_;

	[DebuggerNonUserCode]
	public ProGDTribulationLevelSampleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationLevelSampleInfo(ProGDTribulationLevelSampleInfo _1)
		: this()
	{
		LevelID_ = _1.LevelID_;
		BattleRecordInfos_ = _1.BattleRecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationLevelSampleInfo Clone()
	{
		return new ProGDTribulationLevelSampleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGDTribulationLevelSampleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationLevelSampleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelID != _1.LevelID)
		{
			return false;
		}
		if (!BattleRecordInfos_.Equals(_1.BattleRecordInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelID != 0)
		{
			num ^= LevelID.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelID);
		}
		BattleRecordInfos_.WriteTo(_1, _repeated_BattleRecordInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += BattleRecordInfos_.CalculateSize(_repeated_BattleRecordInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationLevelSampleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelID != 0)
			{
				LevelID = _1.LevelID;
			}
			BattleRecordInfos_.Add(_1.BattleRecordInfos_);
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
				LevelID = _1.ReadInt32();
				break;
			case 18u:
				BattleRecordInfos_.AddEntriesFrom(_1, _repeated_BattleRecordInfos_codec);
				break;
			}
		}
	}
}
