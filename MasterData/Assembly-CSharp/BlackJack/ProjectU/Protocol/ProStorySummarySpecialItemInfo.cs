using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStorySummarySpecialItemInfo : IMessage<ProStorySummarySpecialItemInfo>, IMessage, IEquatable<ProStorySummarySpecialItemInfo>, IDeepCloneable<ProStorySummarySpecialItemInfo>
{
	private static readonly MessageParser<ProStorySummarySpecialItemInfo> _parser = new MessageParser<ProStorySummarySpecialItemInfo>(() => new ProStorySummarySpecialItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int TotalNumsFieldNumber = 2;

	private int TotalNums_;

	public const int GotNumsFieldNumber = 3;

	private int GotNums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProStorySummarySpecialItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalNums
	{
		get
		{
			return TotalNums_;
		}
		set
		{
			TotalNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotNums
	{
		get
		{
			return GotNums_;
		}
		set
		{
			GotNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProStorySummarySpecialItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProStorySummarySpecialItemInfo(ProStorySummarySpecialItemInfo _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		TotalNums_ = _1.TotalNums_;
		GotNums_ = _1.GotNums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStorySummarySpecialItemInfo Clone()
	{
		return new ProStorySummarySpecialItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStorySummarySpecialItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStorySummarySpecialItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (TotalNums != _1.TotalNums)
		{
			return false;
		}
		if (GotNums != _1.GotNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (TotalNums != 0)
		{
			num ^= TotalNums.GetHashCode();
		}
		if (GotNums != 0)
		{
			num ^= GotNums.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
		}
		if (TotalNums != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TotalNums);
		}
		if (GotNums != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GotNums);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (TotalNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalNums);
		}
		if (GotNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStorySummarySpecialItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.TotalNums != 0)
			{
				TotalNums = _1.TotalNums;
			}
			if (_1.GotNums != 0)
			{
				GotNums = _1.GotNums;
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
			case 8u:
				ItemId = _1.ReadInt32();
				break;
			case 16u:
				TotalNums = _1.ReadInt32();
				break;
			case 24u:
				GotNums = _1.ReadInt32();
				break;
			}
		}
	}
}
