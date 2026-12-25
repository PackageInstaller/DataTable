using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerBattleStatistics : IMessage<ProPlayerBattleStatistics>, IMessage, IEquatable<ProPlayerBattleStatistics>, IDeepCloneable<ProPlayerBattleStatistics>
{
	private static readonly MessageParser<ProPlayerBattleStatistics> _parser = new MessageParser<ProPlayerBattleStatistics>(() => new ProPlayerBattleStatistics());

	private UnknownFieldSet _unknownFields;

	public const int CharStatisticsInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharacterBattleStatistics> _repeated_CharStatisticsInfos_codec = FieldCodec.ForMessage(10u, ProCharacterBattleStatistics.Parser);

	private readonly RepeatedField<ProCharacterBattleStatistics> CharStatisticsInfos_ = new RepeatedField<ProCharacterBattleStatistics>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerBattleStatistics> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(188);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterBattleStatistics> CharStatisticsInfos => CharStatisticsInfos_;

	[DebuggerNonUserCode]
	public ProPlayerBattleStatistics()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerBattleStatistics(ProPlayerBattleStatistics p1)
		: this()
	{
		CharStatisticsInfos_ = p1.CharStatisticsInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerBattleStatistics Clone()
	{
		return new ProPlayerBattleStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerBattleStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerBattleStatistics p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharStatisticsInfos_.Equals(p1.CharStatisticsInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharStatisticsInfos_.GetHashCode();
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
		CharStatisticsInfos_.WriteTo(p1, _repeated_CharStatisticsInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharStatisticsInfos_.CalculateSize(_repeated_CharStatisticsInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerBattleStatistics p1)
	{
		if (p1 != null)
		{
			CharStatisticsInfos_.Add(p1.CharStatisticsInfos_);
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
				CharStatisticsInfos_.AddEntriesFrom(p1, _repeated_CharStatisticsInfos_codec);
			}
		}
	}
}
