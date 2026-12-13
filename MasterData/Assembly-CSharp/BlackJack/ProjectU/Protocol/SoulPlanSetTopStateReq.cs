using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanSetTopStateReq : IMessage<SoulPlanSetTopStateReq>, IMessage, IEquatable<SoulPlanSetTopStateReq>, IDeepCloneable<SoulPlanSetTopStateReq>
{
	private static readonly MessageParser<SoulPlanSetTopStateReq> _parser = new MessageParser<SoulPlanSetTopStateReq>(() => new SoulPlanSetTopStateReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private int InstanceId_;

	public const int IsTopFieldNumber = 2;

	private bool IsTop_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanSetTopStateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTop
	{
		get
		{
			return IsTop_;
		}
		set
		{
			IsTop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateReq(SoulPlanSetTopStateReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		IsTop_ = _1.IsTop_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateReq Clone()
	{
		return new SoulPlanSetTopStateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulPlanSetTopStateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanSetTopStateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (IsTop != _1.IsTop)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (IsTop)
		{
			num ^= IsTop.GetHashCode();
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
		if (InstanceId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(InstanceId);
		}
		if (IsTop)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsTop);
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
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		if (IsTop)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulPlanSetTopStateReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.IsTop)
			{
				IsTop = _1.IsTop;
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
				InstanceId = _1.ReadInt32();
				break;
			case 16u:
				IsTop = _1.ReadBool();
				break;
			}
		}
	}
}
