using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaCharacterTotalInfo : IMessage<ProPeakArenaCharacterTotalInfo>, IMessage, IEquatable<ProPeakArenaCharacterTotalInfo>, IDeepCloneable<ProPeakArenaCharacterTotalInfo>
{
	private static readonly MessageParser<ProPeakArenaCharacterTotalInfo> _parser = new MessageParser<ProPeakArenaCharacterTotalInfo>(() => new ProPeakArenaCharacterTotalInfo());

	private UnknownFieldSet _unknownFields;

	public const int EliteStatisticDatasFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_EliteStatisticDatas_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> EliteStatisticDatas_ = new MapField<int, int>();

	public const int EliteTaskRewardsFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_EliteTaskRewards_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> EliteTaskRewards_ = new MapField<int, int>();

	public const int UnlockBloodTitleIdFieldNumber = 3;

	private int UnlockBloodTitleId_;

	public const int CharIdFieldNumber = 4;

	private int CharId_;

	public const int ElitePointsFieldNumber = 5;

	private int ElitePoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaCharacterTotalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(75);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> EliteStatisticDatas => EliteStatisticDatas_;

	[DebuggerNonUserCode]
	public MapField<int, int> EliteTaskRewards => EliteTaskRewards_;

	[DebuggerNonUserCode]
	public int UnlockBloodTitleId
	{
		get
		{
			return UnlockBloodTitleId_;
		}
		set
		{
			UnlockBloodTitleId_ = value;
		}
	}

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
	public int ElitePoints
	{
		get
		{
			return ElitePoints_;
		}
		set
		{
			ElitePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterTotalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterTotalInfo(ProPeakArenaCharacterTotalInfo _1)
		: this()
	{
		EliteStatisticDatas_ = _1.EliteStatisticDatas_.Clone();
		EliteTaskRewards_ = _1.EliteTaskRewards_.Clone();
		UnlockBloodTitleId_ = _1.UnlockBloodTitleId_;
		CharId_ = _1.CharId_;
		ElitePoints_ = _1.ElitePoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaCharacterTotalInfo Clone()
	{
		return new ProPeakArenaCharacterTotalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaCharacterTotalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaCharacterTotalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!EliteStatisticDatas.Equals(_1.EliteStatisticDatas))
		{
			return false;
		}
		if (!EliteTaskRewards.Equals(_1.EliteTaskRewards))
		{
			return false;
		}
		if (UnlockBloodTitleId != _1.UnlockBloodTitleId)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (ElitePoints != _1.ElitePoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EliteStatisticDatas.GetHashCode();
		num ^= EliteTaskRewards.GetHashCode();
		if (UnlockBloodTitleId != 0)
		{
			num ^= UnlockBloodTitleId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (ElitePoints != 0)
		{
			num ^= ElitePoints.GetHashCode();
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
		EliteStatisticDatas_.WriteTo(_1, _map_EliteStatisticDatas_codec);
		EliteTaskRewards_.WriteTo(_1, _map_EliteTaskRewards_codec);
		if (UnlockBloodTitleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockBloodTitleId);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharId);
		}
		if (ElitePoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ElitePoints);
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
		num += EliteStatisticDatas_.CalculateSize(_map_EliteStatisticDatas_codec);
		num += EliteTaskRewards_.CalculateSize(_map_EliteTaskRewards_codec);
		if (UnlockBloodTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockBloodTitleId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (ElitePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElitePoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaCharacterTotalInfo _1)
	{
		if (_1 != null)
		{
			EliteStatisticDatas_.Add(_1.EliteStatisticDatas_);
			EliteTaskRewards_.Add(_1.EliteTaskRewards_);
			if (_1.UnlockBloodTitleId != 0)
			{
				UnlockBloodTitleId = _1.UnlockBloodTitleId;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.ElitePoints != 0)
			{
				ElitePoints = _1.ElitePoints;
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
				EliteStatisticDatas_.AddEntriesFrom(_1, _map_EliteStatisticDatas_codec);
				break;
			case 18u:
				EliteTaskRewards_.AddEntriesFrom(_1, _map_EliteTaskRewards_codec);
				break;
			case 24u:
				UnlockBloodTitleId = _1.ReadInt32();
				break;
			case 32u:
				CharId = _1.ReadInt32();
				break;
			case 40u:
				ElitePoints = _1.ReadInt32();
				break;
			}
		}
	}
}
