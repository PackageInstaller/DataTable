using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanSetTopStateAck : IMessage<SoulPlanSetTopStateAck>, IMessage, IEquatable<SoulPlanSetTopStateAck>, IDeepCloneable<SoulPlanSetTopStateAck>
{
	private static readonly MessageParser<SoulPlanSetTopStateAck> _parser = new MessageParser<SoulPlanSetTopStateAck>(() => new SoulPlanSetTopStateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private int InstanceId_;

	public const int IsTopFieldNumber = 3;

	private bool IsTop_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanSetTopStateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(5);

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
	public SoulPlanSetTopStateAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateAck(SoulPlanSetTopStateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceId_ = p1.InstanceId_;
		IsTop_ = p1.IsTop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanSetTopStateAck Clone()
	{
		return new SoulPlanSetTopStateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulPlanSetTopStateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanSetTopStateAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (InstanceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(InstanceId);
		}
		if (IsTop)
		{
			p1.WriteRawTag(24);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SoulPlanSetTopStateAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				InstanceId = p1.ReadInt32();
				break;
			case 24u:
				IsTop = p1.ReadBool();
				break;
			}
		}
	}
}
