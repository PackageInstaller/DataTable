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
	public ProPeakArenaCharacterSeasonInfo(ProPeakArenaCharacterSeasonInfo _1)
		: this()
	{
		StatisticDatas_ = _1.StatisticDatas_.Clone();
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterSeasonInfo Clone()
	{
		return new ProPeakArenaCharacterSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaCharacterSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaCharacterSeasonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!StatisticDatas.Equals(_1.StatisticDatas))
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		StatisticDatas_.WriteTo(_1, _map_StatisticDatas_codec);
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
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
	public void MergeFrom(ProPeakArenaCharacterSeasonInfo _1)
	{
		if (_1 != null)
		{
			StatisticDatas_.Add(_1.StatisticDatas_);
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				StatisticDatas_.AddEntriesFrom(_1, _map_StatisticDatas_codec);
				break;
			case 16u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
