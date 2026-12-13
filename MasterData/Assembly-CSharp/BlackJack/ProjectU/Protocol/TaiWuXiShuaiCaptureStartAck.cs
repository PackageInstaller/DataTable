using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureStartAck : IMessage<TaiWuXiShuaiCaptureStartAck>, IMessage, IEquatable<TaiWuXiShuaiCaptureStartAck>, IDeepCloneable<TaiWuXiShuaiCaptureStartAck>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureStartAck> _parser = new MessageParser<TaiWuXiShuaiCaptureStartAck>(() => new TaiWuXiShuaiCaptureStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int CatchNodeStateFieldNumber = 3;

	private ProTaiWuXiShuaiCatchNodeState CatchNodeState_;

	public const int CaptureSessionFieldNumber = 4;

	private ProTaiWuXiShuaiCaptureSessionInfo CaptureSession_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(12);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCatchNodeState CatchNodeState
	{
		get
		{
			return CatchNodeState_;
		}
		set
		{
			CatchNodeState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo CaptureSession
	{
		get
		{
			return CaptureSession_;
		}
		set
		{
			CaptureSession_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartAck()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartAck(TaiWuXiShuaiCaptureStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		CatchNodeState_ = ((_1.CatchNodeState_ != null) ? _1.CatchNodeState_.Clone() : null);
		CaptureSession_ = ((_1.CaptureSession_ != null) ? _1.CaptureSession_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartAck Clone()
	{
		return new TaiWuXiShuaiCaptureStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCaptureStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureStartAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(CatchNodeState, _1.CatchNodeState))
		{
			return false;
		}
		if (!object.Equals(CaptureSession, _1.CaptureSession))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CatchNodeState_ != null)
		{
			num ^= CatchNodeState.GetHashCode();
		}
		if (CaptureSession_ != null)
		{
			num ^= CaptureSession.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (CatchNodeState_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CatchNodeState);
		}
		if (CaptureSession_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CaptureSession);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CatchNodeState_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CatchNodeState);
		}
		if (CaptureSession_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CaptureSession);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.CatchNodeState_ != null)
		{
			if (CatchNodeState_ == null)
			{
				CatchNodeState_ = new ProTaiWuXiShuaiCatchNodeState();
			}
			CatchNodeState.MergeFrom(_1.CatchNodeState);
		}
		if (_1.CaptureSession_ != null)
		{
			if (CaptureSession_ == null)
			{
				CaptureSession_ = new ProTaiWuXiShuaiCaptureSessionInfo();
			}
			CaptureSession.MergeFrom(_1.CaptureSession);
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
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 26u:
				if (CatchNodeState_ == null)
				{
					CatchNodeState_ = new ProTaiWuXiShuaiCatchNodeState();
				}
				_1.ReadMessage(CatchNodeState_);
				break;
			case 34u:
				if (CaptureSession_ == null)
				{
					CaptureSession_ = new ProTaiWuXiShuaiCaptureSessionInfo();
				}
				_1.ReadMessage(CaptureSession_);
				break;
			}
		}
	}
}
