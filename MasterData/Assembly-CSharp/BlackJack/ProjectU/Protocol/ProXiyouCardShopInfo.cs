using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouCardShopInfo : IMessage<ProXiyouCardShopInfo>, IMessage, IEquatable<ProXiyouCardShopInfo>, IDeepCloneable<ProXiyouCardShopInfo>
{
	private static readonly MessageParser<ProXiyouCardShopInfo> _parser = new MessageParser<ProXiyouCardShopInfo>(() => new ProXiyouCardShopInfo());

	private UnknownFieldSet _unknownFields;

	public const int OpenedPackInfoFieldNumber = 1;

	private ProXiyouOpenedCardPackInfo OpenedPackInfo_;

	public const int PackCoinCountFieldNumber = 2;

	private int PackCoinCount_;

	public const int PackId2CountFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_PackId2Count_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> PackId2Count_ = new MapField<int, int>();

	public const int CustomizeCardTimesFieldNumber = 4;

	private int CustomizeCardTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouCardShopInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(369);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProXiyouOpenedCardPackInfo OpenedPackInfo
	{
		get
		{
			return OpenedPackInfo_;
		}
		set
		{
			OpenedPackInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PackCoinCount
	{
		get
		{
			return PackCoinCount_;
		}
		set
		{
			PackCoinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> PackId2Count => PackId2Count_;

	[DebuggerNonUserCode]
	public int CustomizeCardTimes
	{
		get
		{
			return CustomizeCardTimes_;
		}
		set
		{
			CustomizeCardTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouCardShopInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouCardShopInfo(ProXiyouCardShopInfo _1)
		: this()
	{
		OpenedPackInfo_ = ((_1.OpenedPackInfo_ != null) ? _1.OpenedPackInfo_.Clone() : null);
		PackCoinCount_ = _1.PackCoinCount_;
		PackId2Count_ = _1.PackId2Count_.Clone();
		CustomizeCardTimes_ = _1.CustomizeCardTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouCardShopInfo Clone()
	{
		return new ProXiyouCardShopInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouCardShopInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouCardShopInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(OpenedPackInfo, _1.OpenedPackInfo))
		{
			return false;
		}
		if (PackCoinCount != _1.PackCoinCount)
		{
			return false;
		}
		if (!PackId2Count.Equals(_1.PackId2Count))
		{
			return false;
		}
		if (CustomizeCardTimes != _1.CustomizeCardTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpenedPackInfo_ != null)
		{
			num ^= OpenedPackInfo.GetHashCode();
		}
		if (PackCoinCount != 0)
		{
			num ^= PackCoinCount.GetHashCode();
		}
		num ^= PackId2Count.GetHashCode();
		if (CustomizeCardTimes != 0)
		{
			num ^= CustomizeCardTimes.GetHashCode();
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
		if (OpenedPackInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(OpenedPackInfo);
		}
		if (PackCoinCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PackCoinCount);
		}
		PackId2Count_.WriteTo(_1, _map_PackId2Count_codec);
		if (CustomizeCardTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CustomizeCardTimes);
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
		if (OpenedPackInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OpenedPackInfo);
		}
		if (PackCoinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackCoinCount);
		}
		num += PackId2Count_.CalculateSize(_map_PackId2Count_codec);
		if (CustomizeCardTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomizeCardTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouCardShopInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.OpenedPackInfo_ != null)
		{
			if (OpenedPackInfo_ == null)
			{
				OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
			}
			OpenedPackInfo.MergeFrom(_1.OpenedPackInfo);
		}
		if (_1.PackCoinCount != 0)
		{
			PackCoinCount = _1.PackCoinCount;
		}
		PackId2Count_.Add(_1.PackId2Count_);
		if (_1.CustomizeCardTimes != 0)
		{
			CustomizeCardTimes = _1.CustomizeCardTimes;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (OpenedPackInfo_ == null)
				{
					OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
				}
				_1.ReadMessage(OpenedPackInfo_);
				break;
			case 16u:
				PackCoinCount = _1.ReadInt32();
				break;
			case 26u:
				PackId2Count_.AddEntriesFrom(_1, _map_PackId2Count_codec);
				break;
			case 32u:
				CustomizeCardTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
