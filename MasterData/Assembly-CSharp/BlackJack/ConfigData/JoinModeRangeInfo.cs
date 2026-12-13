using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class JoinModeRangeInfo : IMessage<JoinModeRangeInfo>, IMessage, IEquatable<JoinModeRangeInfo>, IDeepCloneable<JoinModeRangeInfo>
{
	private static readonly MessageParser<JoinModeRangeInfo> _parser = new MessageParser<JoinModeRangeInfo>(() => new JoinModeRangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int StartFieldNumber = 1;

	private int Start_;

	public const int EndFieldNumber = 2;

	private int End_;

	public const int WeightFieldNumber = 3;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<JoinModeRangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(129);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Start
	{
		get
		{
			return Start_;
		}
		set
		{
			Start_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int End
	{
		get
		{
			return End_;
		}
		set
		{
			End_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JoinModeRangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public JoinModeRangeInfo(JoinModeRangeInfo _1)
		: this()
	{
		Start_ = _1.Start_;
		End_ = _1.End_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JoinModeRangeInfo Clone()
	{
		return new JoinModeRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JoinModeRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JoinModeRangeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Start != _1.Start)
		{
			return false;
		}
		if (End != _1.End)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Start != 0)
		{
			num ^= Start.GetHashCode();
		}
		if (End != 0)
		{
			num ^= End.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (Start != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Start);
		}
		if (End != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(End);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Weight);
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
		if (Start != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Start);
		}
		if (End != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(End);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JoinModeRangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Start != 0)
			{
				Start = _1.Start;
			}
			if (_1.End != 0)
			{
				End = _1.End;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				Start = _1.ReadInt32();
				break;
			case 16u:
				End = _1.ReadInt32();
				break;
			case 24u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
