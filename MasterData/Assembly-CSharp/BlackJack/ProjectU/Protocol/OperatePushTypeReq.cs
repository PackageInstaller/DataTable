using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperatePushTypeReq : IMessage<OperatePushTypeReq>, IMessage, IEquatable<OperatePushTypeReq>, IDeepCloneable<OperatePushTypeReq>
{
	private static readonly MessageParser<OperatePushTypeReq> _parser = new MessageParser<OperatePushTypeReq>(() => new OperatePushTypeReq());

	private UnknownFieldSet _unknownFields;

	public const int IsOpenOperateFieldNumber = 1;

	private bool IsOpenOperate_;

	public const int PushTypeFieldNumber = 2;

	private int PushType_;

	[DebuggerNonUserCode]
	public static MessageParser<OperatePushTypeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PushReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public OperatePushTypeReq()
	{
	}

	[DebuggerNonUserCode]
	public OperatePushTypeReq(OperatePushTypeReq p1)
		: this()
	{
		IsOpenOperate_ = p1.IsOpenOperate_;
		PushType_ = p1.PushType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperatePushTypeReq Clone()
	{
		return new OperatePushTypeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OperatePushTypeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperatePushTypeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (IsOpenOperate)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsOpenOperate);
		}
		if (PushType != 0)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(OperatePushTypeReq p1)
	{
		if (p1 != null)
		{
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
				IsOpenOperate = p1.ReadBool();
				break;
			case 16u:
				PushType = p1.ReadInt32();
				break;
			}
		}
	}
}
