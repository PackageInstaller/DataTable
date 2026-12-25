using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaCharacterSeasonInfo : IMessage<ProPeakArenaCharacterSeasonInfo>, IMessage, IEquatable<ProPeakArenaCharacterSeasonInfo>, IDeepCloneable<ProPeakArenaCharacterSeasonInfo>
{
	private static readonly MessageParser<ProPeakArenaCharacterSeasonInfo> _parser = new MessageParser<ProPeakArenaCharacterSeasonInfo>(() => new ProPeakArenaCharacterSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int StatisticDatasFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_StatisticDatas_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> StatisticDatas_ = new MapField<int, int>();

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaCharacterSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(73);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> StatisticDatas => StatisticDatas_;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterSeasonInfo(ProPeakArenaCharacterSeasonInfo p1)
		: this()
	{
		StatisticDatas_ = p1.StatisticDatas_.Clone();
		CharId_ = p1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterSeasonInfo Clone()
	{
		return new ProPeakArenaCharacterSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaCharacterSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaCharacterSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!StatisticDatas.Equals(p1.StatisticDatas))
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= StatisticDatas.GetHashCode();
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		StatisticDatas_.WriteTo(p1, _map_StatisticDatas_codec);
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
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
		num += StatisticDatas_.CalculateSize(_map_StatisticDatas_codec);
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaCharacterSeasonInfo p1)
	{
		if (p1 != null)
		{
			StatisticDatas_.Add(p1.StatisticDatas_);
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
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
				StatisticDatas_.AddEntriesFrom(p1, _map_StatisticDatas_codec);
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			}
		}
	}
}
