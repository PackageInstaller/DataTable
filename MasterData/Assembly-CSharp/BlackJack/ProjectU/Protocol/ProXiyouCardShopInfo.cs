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
	public ProXiyouCardShopInfo(ProXiyouCardShopInfo p1)
		: this()
	{
		OpenedPackInfo_ = ((p1.OpenedPackInfo_ != null) ? p1.OpenedPackInfo_.Clone() : null);
		PackCoinCount_ = p1.PackCoinCount_;
		PackId2Count_ = p1.PackId2Count_.Clone();
		CustomizeCardTimes_ = p1.CustomizeCardTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouCardShopInfo Clone()
	{
		return new ProXiyouCardShopInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouCardShopInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouCardShopInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(OpenedPackInfo, p1.OpenedPackInfo))
		{
			return false;
		}
		if (PackCoinCount != p1.PackCoinCount)
		{
			return false;
		}
		if (!PackId2Count.Equals(p1.PackId2Count))
		{
			return false;
		}
		if (CustomizeCardTimes != p1.CustomizeCardTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (OpenedPackInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(OpenedPackInfo);
		}
		if (PackCoinCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PackCoinCount);
		}
		PackId2Count_.WriteTo(p1, _map_PackId2Count_codec);
		if (CustomizeCardTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CustomizeCardTimes);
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
	public void MergeFrom(ProXiyouCardShopInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.OpenedPackInfo_ != null)
		{
			if (OpenedPackInfo_ == null)
			{
				OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
			}
			OpenedPackInfo.MergeFrom(p1.OpenedPackInfo);
		}
		if (p1.PackCoinCount != 0)
		{
			PackCoinCount = p1.PackCoinCount;
		}
		PackId2Count_.Add(p1.PackId2Count_);
		if (p1.CustomizeCardTimes != 0)
		{
			CustomizeCardTimes = p1.CustomizeCardTimes;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (OpenedPackInfo_ == null)
				{
					OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
				}
				p1.ReadMessage(OpenedPackInfo_);
				break;
			case 16u:
				PackCoinCount = p1.ReadInt32();
				break;
			case 26u:
				PackId2Count_.AddEntriesFrom(p1, _map_PackId2Count_codec);
				break;
			case 32u:
				CustomizeCardTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
