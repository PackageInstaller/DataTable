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
	public ProGDTribulationBossBattleCompletedInfo(ProGDTribulationBossBattleCompletedInfo p1)
		: this()
	{
		LevelRecordInfos_ = p1.LevelRecordInfos_.Clone();
		UserId_ = p1.UserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBossBattleCompletedInfo Clone()
	{
		return new ProGDTribulationBossBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationBossBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationBossBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!LevelRecordInfos_.Equals(p1.LevelRecordInfos_))
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		LevelRecordInfos_.WriteTo(p1, _repeated_LevelRecordInfos_codec);
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGDTribulationBossBattleCompletedInfo p1)
	{
		if (p1 != null)
		{
			LevelRecordInfos_.Add(p1.LevelRecordInfos_);
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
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
			case 10u:
				LevelRecordInfos_.AddEntriesFrom(p1, _repeated_LevelRecordInfos_codec);
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			}
		}
	}
}
