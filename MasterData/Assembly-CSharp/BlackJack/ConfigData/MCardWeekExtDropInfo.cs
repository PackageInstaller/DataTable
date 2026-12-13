using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MCardWeekExtDropInfo : IMessage<MCardWeekExtDropInfo>, IMessage, IEquatable<MCardWeekExtDropInfo>, IDeepCloneable<MCardWeekExtDropInfo>
{
	private static readonly MessageParser<MCardWeekExtDropInfo> _parser = new MessageParser<MCardWeekExtDropInfo>(() => new MCardWeekExtDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int StartWeekFieldNumber = 1;

	private int StartWeek_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<MCardWeekExtDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(147);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartWeek
	{
		get
		{
			return StartWeek_;
		}
		set
		{
			StartWeek_ = value;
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
	public MCardWeekExtDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public MCardWeekExtDropInfo(MCardWeekExtDropInfo _1)
		: this()
	{
		StartWeek_ = _1.StartWeek_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MCardWeekExtDropInfo Clone()
	{
		return new MCardWeekExtDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MCardWeekExtDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MCardWeekExtDropInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StartWeek != _1.StartWeek)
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
		if (StartWeek != 0)
		{
			num ^= StartWeek.GetHashCode();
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
		if (StartWeek != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StartWeek);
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
		if (StartWeek != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWeek);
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
	public void MergeFrom(MCardWeekExtDropInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StartWeek != 0)
			{
				StartWeek = _1.StartWeek;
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
				StartWeek = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
