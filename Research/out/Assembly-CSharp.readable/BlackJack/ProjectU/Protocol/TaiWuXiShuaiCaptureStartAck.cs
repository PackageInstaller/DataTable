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
	public TaiWuXiShuaiCaptureStartAck(TaiWuXiShuaiCaptureStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		CatchNodeState_ = ((p1.CatchNodeState_ != null) ? p1.CatchNodeState_.Clone() : null);
		CaptureSession_ = ((p1.CaptureSession_ != null) ? p1.CaptureSession_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartAck Clone()
	{
		return new TaiWuXiShuaiCaptureStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCaptureStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureStartAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!object.Equals(CatchNodeState, p1.CatchNodeState))
		{
			return false;
		}
		if (!object.Equals(CaptureSession, p1.CaptureSession))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (CatchNodeState_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CatchNodeState);
		}
		if (CaptureSession_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CaptureSession);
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
	public void MergeFrom(TaiWuXiShuaiCaptureStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.CatchNodeState_ != null)
		{
			if (CatchNodeState_ == null)
			{
				CatchNodeState_ = new ProTaiWuXiShuaiCatchNodeState();
			}
			CatchNodeState.MergeFrom(p1.CatchNodeState);
		}
		if (p1.CaptureSession_ != null)
		{
			if (CaptureSession_ == null)
			{
				CaptureSession_ = new ProTaiWuXiShuaiCaptureSessionInfo();
			}
			CaptureSession.MergeFrom(p1.CaptureSession);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				EntryId = p1.ReadInt32();
				break;
			case 26u:
				if (CatchNodeState_ == null)
				{
					CatchNodeState_ = new ProTaiWuXiShuaiCatchNodeState();
				}
				p1.ReadMessage(CatchNodeState_);
				break;
			case 34u:
				if (CaptureSession_ == null)
				{
					CaptureSession_ = new ProTaiWuXiShuaiCaptureSessionInfo();
				}
				p1.ReadMessage(CaptureSession_);
				break;
			}
		}
	}
}
