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
	public JoinModeRangeInfo(JoinModeRangeInfo p1)
		: this()
	{
		Start_ = p1.Start_;
		End_ = p1.End_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JoinModeRangeInfo Clone()
	{
		return new JoinModeRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JoinModeRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JoinModeRangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Start != p1.Start)
		{
			return false;
		}
		if (End != p1.End)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Start != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Start);
		}
		if (End != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(End);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Weight);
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
	public void MergeFrom(JoinModeRangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Start != 0)
			{
				Start = p1.Start;
			}
			if (p1.End != 0)
			{
				End = p1.End;
			}
			if (p1.Weight != 0)
			{
				Weight = p1.Weight;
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
				Start = p1.ReadInt32();
				break;
			case 16u:
				End = p1.ReadInt32();
				break;
			case 24u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
