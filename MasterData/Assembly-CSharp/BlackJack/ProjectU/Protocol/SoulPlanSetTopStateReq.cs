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
	public SoulPlanSetTopStateReq(SoulPlanSetTopStateReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		IsTop_ = p1.IsTop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateReq Clone()
	{
		return new SoulPlanSetTopStateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulPlanSetTopStateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanSetTopStateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (IsTop != p1.IsTop)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(InstanceId);
		}
		if (IsTop)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsTop);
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
	public void MergeFrom(SoulPlanSetTopStateReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.IsTop)
			{
				IsTop = p1.IsTop;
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
				InstanceId = p1.ReadInt32();
				break;
			case 16u:
				IsTop = p1.ReadBool();
				break;
			}
		}
	}
}
