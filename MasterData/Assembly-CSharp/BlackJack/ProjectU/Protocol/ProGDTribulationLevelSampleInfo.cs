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
	public ProGDTribulationLevelSampleInfo(ProGDTribulationLevelSampleInfo p1)
		: this()
	{
		LevelID_ = p1.LevelID_;
		BattleRecordInfos_ = p1.BattleRecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationLevelSampleInfo Clone()
	{
		return new ProGDTribulationLevelSampleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationLevelSampleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationLevelSampleInfo p1)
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
		num += BattleRecordInfos_.CalculateSize(_repeated_BattleRecordInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationLevelSampleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelID != 0)
			{
				LevelID = p1.LevelID;
			}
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
			case 18u:
				BattleRecordInfos_.AddEntriesFrom(p1, _repeated_BattleRecordInfos_codec);
				break;
			}
		}
	}
}
