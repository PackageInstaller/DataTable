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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(181);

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
	public SelectTimesRewardInfo(SelectTimesRewardInfo _1)
		: this()
	{
		SelectTimes_ = _1.SelectTimes_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectTimesRewardInfo Clone()
	{
		return new SelectTimesRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectTimesRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectTimesRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectTimes != _1.SelectTimes)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SelectTimes != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SelectTimes);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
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
	public void MergeFrom(SelectTimesRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SelectTimes != 0)
			{
				SelectTimes = _1.SelectTimes;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
				SelectTimes = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
