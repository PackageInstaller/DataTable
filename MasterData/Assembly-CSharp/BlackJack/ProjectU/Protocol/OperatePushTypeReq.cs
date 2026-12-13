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
	public OperatePushTypeReq(OperatePushTypeReq _1)
		: this()
	{
		IsOpenOperate_ = _1.IsOpenOperate_;
		PushType_ = _1.PushType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperatePushTypeReq Clone()
	{
		return new OperatePushTypeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OperatePushTypeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperatePushTypeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsOpenOperate != _1.IsOpenOperate)
		{
			return false;
		}
		if (PushType != _1.PushType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (IsOpenOperate)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsOpenOperate);
		}
		if (PushType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PushType);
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
	public void MergeFrom(OperatePushTypeReq _1)
	{
		if (_1 != null)
		{
			if (_1.IsOpenOperate)
			{
				IsOpenOperate = _1.IsOpenOperate;
			}
			if (_1.PushType != 0)
			{
				PushType = _1.PushType;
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
				IsOpenOperate = _1.ReadBool();
				break;
			case 16u:
				PushType = _1.ReadInt32();
				break;
			}
		}
	}
}
