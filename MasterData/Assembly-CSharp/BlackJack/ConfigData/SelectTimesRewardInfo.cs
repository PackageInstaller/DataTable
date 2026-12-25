using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SelectTimesRewardInfo : IMessage<SelectTimesRewardInfo>, IMessage, IEquatable<SelectTimesRewardInfo>, IDeepCloneable<SelectTimesRewardInfo>
{
	private static readonly MessageParser<SelectTimesRewardInfo> _parser = new MessageParser<SelectTimesRewardInfo>(() => new SelectTimesRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int SelectTimesFieldNumber = 1;

	private int SelectTimes_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectTimesRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(184);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectTimes
	{
		get
		{
			return SelectTimes_;
		}
		set
		{
			SelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectTimesRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public SelectTimesRewardInfo(SelectTimesRewardInfo p1)
		: this()
	{
		SelectTimes_ = p1.SelectTimes_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectTimesRewardInfo Clone()
	{
		return new SelectTimesRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectTimesRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectTimesRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectTimes != p1.SelectTimes)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectTimes != 0)
		{
			num ^= SelectTimes.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (SelectTimes != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SelectTimes);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DropId);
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
		if (SelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimes);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectTimesRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SelectTimes != 0)
			{
				SelectTimes = p1.SelectTimes;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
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
				SelectTimes = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}
