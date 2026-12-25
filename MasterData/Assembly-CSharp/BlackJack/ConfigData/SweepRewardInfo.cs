using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SweepRewardInfo : IMessage<SweepRewardInfo>, IMessage, IEquatable<SweepRewardInfo>, IDeepCloneable<SweepRewardInfo>
{
	private static readonly MessageParser<SweepRewardInfo> _parser = new MessageParser<SweepRewardInfo>(() => new SweepRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int NumFieldNumber = 1;

	private int Num_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<SweepRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(214);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Num
	{
		get
		{
			return Num_;
		}
		set
		{
			Num_ = value;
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
	public SweepRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public SweepRewardInfo(SweepRewardInfo p1)
		: this()
	{
		Num_ = p1.Num_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SweepRewardInfo Clone()
	{
		return new SweepRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SweepRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SweepRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Num != p1.Num)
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
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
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
		if (Num != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Num);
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
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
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
	public void MergeFrom(SweepRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Num != 0)
			{
				Num = p1.Num;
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
				Num = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}
