using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordPVPGradeExtraInfo : IMessage<ProBattleRecordPVPGradeExtraInfo>, IMessage, IEquatable<ProBattleRecordPVPGradeExtraInfo>, IDeepCloneable<ProBattleRecordPVPGradeExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordPVPGradeExtraInfo> _parser = new MessageParser<ProBattleRecordPVPGradeExtraInfo>(() => new ProBattleRecordPVPGradeExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int GradeInfosFieldNumber = 1;

	private static readonly FieldCodec<ProBiPVPGradeInfo> _repeated_GradeInfos_codec = FieldCodec.ForMessage(10u, ProBiPVPGradeInfo.Parser);

	private readonly RepeatedField<ProBiPVPGradeInfo> GradeInfos_ = new RepeatedField<ProBiPVPGradeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordPVPGradeExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBiPVPGradeInfo> GradeInfos => GradeInfos_;

	[DebuggerNonUserCode]
	public ProBattleRecordPVPGradeExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordPVPGradeExtraInfo(ProBattleRecordPVPGradeExtraInfo p1)
		: this()
	{
		GradeInfos_ = p1.GradeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordPVPGradeExtraInfo Clone()
	{
		return new ProBattleRecordPVPGradeExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordPVPGradeExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordPVPGradeExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GradeInfos_.Equals(p1.GradeInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GradeInfos_.GetHashCode();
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
		GradeInfos_.WriteTo(p1, _repeated_GradeInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GradeInfos_.CalculateSize(_repeated_GradeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordPVPGradeExtraInfo p1)
	{
		if (p1 != null)
		{
			GradeInfos_.Add(p1.GradeInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GradeInfos_.AddEntriesFrom(p1, _repeated_GradeInfos_codec);
			}
		}
	}
}
