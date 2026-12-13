using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BackFlowHeadlinesReceiveRewardReq : IMessage<BackFlowHeadlinesReceiveRewardReq>, IMessage, IEquatable<BackFlowHeadlinesReceiveRewardReq>, IDeepCloneable<BackFlowHeadlinesReceiveRewardReq>
{
	private static readonly MessageParser<BackFlowHeadlinesReceiveRewardReq> _parser = new MessageParser<BackFlowHeadlinesReceiveRewardReq>(() => new BackFlowHeadlinesReceiveRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ConfIdFieldNumber = 1;

	private int ConfId_;

	[DebuggerNonUserCode]
	public static MessageParser<BackFlowHeadlinesReceiveRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BackFlowReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConfId
	{
		get
		{
			return ConfId_;
		}
		set
		{
			ConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BackFlowHeadlinesReceiveRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public BackFlowHeadlinesReceiveRewardReq(BackFlowHeadlinesReceiveRewardReq _1)
		: this()
	{
		ConfId_ = _1.ConfId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowHeadlinesReceiveRewardReq Clone()
	{
		return new BackFlowHeadlinesReceiveRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BackFlowHeadlinesReceiveRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowHeadlinesReceiveRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ConfId != _1.ConfId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConfId != 0)
		{
			num ^= ConfId.GetHashCode();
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
		if (ConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ConfId);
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
		if (ConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BackFlowHeadlinesReceiveRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.ConfId != 0)
			{
				ConfId = _1.ConfId;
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
				ConfId = _1.ReadInt32();
			}
		}
	}
}
