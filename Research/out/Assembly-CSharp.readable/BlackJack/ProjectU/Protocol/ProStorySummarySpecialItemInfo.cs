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
	public ProStorySummarySpecialItemInfo(ProStorySummarySpecialItemInfo p1)
		: this()
	{
		ItemId_ = p1.ItemId_;
		TotalNums_ = p1.TotalNums_;
		GotNums_ = p1.GotNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStorySummarySpecialItemInfo Clone()
	{
		return new ProStorySummarySpecialItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProStorySummarySpecialItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStorySummarySpecialItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (TotalNums != p1.TotalNums)
		{
			return false;
		}
		if (GotNums != p1.GotNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemId);
		}
		if (TotalNums != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TotalNums);
		}
		if (GotNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GotNums);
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
	public void MergeFrom(ProStorySummarySpecialItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.TotalNums != 0)
			{
				TotalNums = p1.TotalNums;
			}
			if (p1.GotNums != 0)
			{
				GotNums = p1.GotNums;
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
			case 8u:
				ItemId = p1.ReadInt32();
				break;
			case 16u:
				TotalNums = p1.ReadInt32();
				break;
			case 24u:
				GotNums = p1.ReadInt32();
				break;
			}
		}
	}
}
