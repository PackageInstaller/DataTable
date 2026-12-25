using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperatePushTypeAck : IMessage<OperatePushTypeAck>, IMessage, IEquatable<OperatePushTypeAck>, IDeepCloneable<OperatePushTypeAck>
{
	private static readonly MessageParser<OperatePushTypeAck> _parser = new MessageParser<OperatePushTypeAck>(() => new OperatePushTypeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IsOpenOperateFieldNumber = 2;

	private bool IsOpenOperate_;

	public const int PushTypeFieldNumber = 3;

	private int PushType_;

	[DebuggerNonUserCode]
	public static MessageParser<OperatePushTypeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PushReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpenOperate
	{
		get
		{
			return IsOpenOperate_;
		}
		set
		{
			IsOpenOperate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PushType
	{
		get
		{
			return PushType_;
		}
		set
		{
			PushType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperatePushTypeAck()
	{
	}

	[DebuggerNonUserCode]
	public OperatePushTypeAck(OperatePushTypeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		IsOpenOperate_ = p1.IsOpenOperate_;
		PushType_ = p1.PushType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperatePushTypeAck Clone()
	{
		return new OperatePushTypeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OperatePushTypeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperatePushTypeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (IsOpenOperate != p1.IsOpenOperate)
		{
			return false;
		}
		if (PushType != p1.PushType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (IsOpenOperate)
		{
			num ^= IsOpenOperate.GetHashCode();
		}
		if (PushType != 0)
		{
			num ^= PushType.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (IsOpenOperate)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsOpenOperate);
		}
		if (PushType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PushType);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (IsOpenOperate)
		{
			num += 2;
		}
		if (PushType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PushType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OperatePushTypeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.IsOpenOperate)
			{
				IsOpenOperate = p1.IsOpenOperate;
			}
			if (p1.PushType != 0)
			{
				PushType = p1.PushType;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				IsOpenOperate = p1.ReadBool();
				break;
			case 24u:
				PushType = p1.ReadInt32();
				break;
			}
		}
	}
}
