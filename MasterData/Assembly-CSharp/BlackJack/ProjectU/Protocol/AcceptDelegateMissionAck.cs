using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AcceptDelegateMissionAck : IMessage<AcceptDelegateMissionAck>, IMessage, IEquatable<AcceptDelegateMissionAck>, IDeepCloneable<AcceptDelegateMissionAck>
{
	private static readonly MessageParser<AcceptDelegateMissionAck> _parser = new MessageParser<AcceptDelegateMissionAck>(() => new AcceptDelegateMissionAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InfoFieldNumber = 2;

	private ProProcessingDelegateMissionInfo Info_;

	public const int AssistInfoFieldNumber = 3;

	private ProWaitCooperateDelegateMissionInfo AssistInfo_;

	public const int PendingInfoFieldNumber = 4;

	private ProPendingDelegateMissionInfo PendingInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<AcceptDelegateMissionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProProcessingDelegateMissionInfo Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWaitCooperateDelegateMissionInfo AssistInfo
	{
		get
		{
			return AssistInfo_;
		}
		set
		{
			AssistInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPendingDelegateMissionInfo PendingInfo
	{
		get
		{
			return PendingInfo_;
		}
		set
		{
			PendingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionAck()
	{
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionAck(AcceptDelegateMissionAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Info_ = ((_1.Info_ != null) ? _1.Info_.Clone() : null);
		AssistInfo_ = ((_1.AssistInfo_ != null) ? _1.AssistInfo_.Clone() : null);
		PendingInfo_ = ((_1.PendingInfo_ != null) ? _1.PendingInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionAck Clone()
	{
		return new AcceptDelegateMissionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AcceptDelegateMissionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AcceptDelegateMissionAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(Info, _1.Info))
		{
			return false;
		}
		if (!object.Equals(AssistInfo, _1.AssistInfo))
		{
			return false;
		}
		if (!object.Equals(PendingInfo, _1.PendingInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (AssistInfo_ != null)
		{
			num ^= AssistInfo.GetHashCode();
		}
		if (PendingInfo_ != null)
		{
			num ^= PendingInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Info_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Info);
		}
		if (AssistInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(AssistInfo);
		}
		if (PendingInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(PendingInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (AssistInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AssistInfo);
		}
		if (PendingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PendingInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AcceptDelegateMissionAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProProcessingDelegateMissionInfo();
			}
			Info.MergeFrom(_1.Info);
		}
		if (_1.AssistInfo_ != null)
		{
			if (AssistInfo_ == null)
			{
				AssistInfo_ = new ProWaitCooperateDelegateMissionInfo();
			}
			AssistInfo.MergeFrom(_1.AssistInfo);
		}
		if (_1.PendingInfo_ != null)
		{
			if (PendingInfo_ == null)
			{
				PendingInfo_ = new ProPendingDelegateMissionInfo();
			}
			PendingInfo.MergeFrom(_1.PendingInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (Info_ == null)
				{
					Info_ = new ProProcessingDelegateMissionInfo();
				}
				_1.ReadMessage(Info_);
				break;
			case 26u:
				if (AssistInfo_ == null)
				{
					AssistInfo_ = new ProWaitCooperateDelegateMissionInfo();
				}
				_1.ReadMessage(AssistInfo_);
				break;
			case 34u:
				if (PendingInfo_ == null)
				{
					PendingInfo_ = new ProPendingDelegateMissionInfo();
				}
				_1.ReadMessage(PendingInfo_);
				break;
			}
		}
	}
}
