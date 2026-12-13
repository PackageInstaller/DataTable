using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationBossBattleCompletedInfo : IMessage<ProGDTribulationBossBattleCompletedInfo>, IMessage, IEquatable<ProGDTribulationBossBattleCompletedInfo>, IDeepCloneable<ProGDTribulationBossBattleCompletedInfo>
{
	private static readonly MessageParser<ProGDTribulationBossBattleCompletedInfo> _parser = new MessageParser<ProGDTribulationBossBattleCompletedInfo>(() => new ProGDTribulationBossBattleCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelRecordInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGDTribulationLevelSampleInfo> _repeated_LevelRecordInfos_codec = FieldCodec.ForMessage(10u, ProGDTribulationLevelSampleInfo.Parser);

	private readonly RepeatedField<ProGDTribulationLevelSampleInfo> LevelRecordInfos_ = new RepeatedField<ProGDTribulationLevelSampleInfo>();

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationBossBattleCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationLevelSampleInfo> LevelRecordInfos => LevelRecordInfos_;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBossBattleCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBossBattleCompletedInfo(ProGDTribulationBossBattleCompletedInfo _1)
		: this()
	{
		LevelRecordInfos_ = _1.LevelRecordInfos_.Clone();
		UserId_ = _1.UserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBossBattleCompletedInfo Clone()
	{
		return new ProGDTribulationBossBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGDTribulationBossBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationBossBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!LevelRecordInfos_.Equals(_1.LevelRecordInfos_))
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LevelRecordInfos_.GetHashCode();
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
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
		LevelRecordInfos_.WriteTo(_1, _repeated_LevelRecordInfos_codec);
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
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
		num += LevelRecordInfos_.CalculateSize(_repeated_LevelRecordInfos_codec);
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationBossBattleCompletedInfo _1)
	{
		if (_1 != null)
		{
			LevelRecordInfos_.Add(_1.LevelRecordInfos_);
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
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
			case 10u:
				LevelRecordInfos_.AddEntriesFrom(_1, _repeated_LevelRecordInfos_codec);
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			}
		}
	}
}
