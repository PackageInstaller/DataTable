using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ReceiveCampGroupRewardReq : IMessage<ReceiveCampGroupRewardReq>, IMessage, IEquatable<ReceiveCampGroupRewardReq>, IDeepCloneable<ReceiveCampGroupRewardReq>
{
	private static readonly MessageParser<ReceiveCampGroupRewardReq> _parser = new MessageParser<ReceiveCampGroupRewardReq>(() => new ReceiveCampGroupRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int CampGroupIdFieldNumber = 1;

	private int CampGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ReceiveCampGroupRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CampGroupId
	{
		get
		{
			return CampGroupId_;
		}
		set
		{
			CampGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReceiveCampGroupRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ReceiveCampGroupRewardReq(ReceiveCampGroupRewardReq _1)
		: this()
	{
		CampGroupId_ = _1.CampGroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveCampGroupRewardReq Clone()
	{
		return new ReceiveCampGroupRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ReceiveCampGroupRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveCampGroupRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CampGroupId != _1.CampGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CampGroupId != 0)
		{
			num ^= CampGroupId.GetHashCode();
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
		if (CampGroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CampGroupId);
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
		if (CampGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReceiveCampGroupRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.CampGroupId != 0)
			{
				CampGroupId = _1.CampGroupId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CampGroupId = _1.ReadInt32();
			}
		}
	}
}
