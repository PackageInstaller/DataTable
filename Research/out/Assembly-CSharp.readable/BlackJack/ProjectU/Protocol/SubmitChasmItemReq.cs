using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SubmitChasmItemReq : IMessage<SubmitChasmItemReq>, IMessage, IEquatable<SubmitChasmItemReq>, IDeepCloneable<SubmitChasmItemReq>
{
	private static readonly MessageParser<SubmitChasmItemReq> _parser = new MessageParser<SubmitChasmItemReq>(() => new SubmitChasmItemReq());

	private UnknownFieldSet _unknownFields;

	public const int SubmitItemCoutFieldNumber = 1;

	private int SubmitItemCout_;

	public const int ChasmIdFieldNumber = 2;

	private int ChasmId_;

	[DebuggerNonUserCode]
	public static MessageParser<SubmitChasmItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SubmitItemCout
	{
		get
		{
			return SubmitItemCout_;
		}
		set
		{
			SubmitItemCout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemReq()
	{
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemReq(SubmitChasmItemReq p1)
		: this()
	{
		SubmitItemCout_ = p1.SubmitItemCout_;
		ChasmId_ = p1.ChasmId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemReq Clone()
	{
		return new SubmitChasmItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SubmitChasmItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SubmitChasmItemReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SubmitItemCout != p1.SubmitItemCout)
		{
			return false;
		}
		if (ChasmId != p1.ChasmId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SubmitItemCout != 0)
		{
			num ^= SubmitItemCout.GetHashCode();
		}
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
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
		if (SubmitItemCout != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SubmitItemCout);
		}
		if (ChasmId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChasmId);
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
		if (SubmitItemCout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubmitItemCout);
		}
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SubmitChasmItemReq p1)
	{
		if (p1 != null)
		{
			if (p1.SubmitItemCout != 0)
			{
				SubmitItemCout = p1.SubmitItemCout;
			}
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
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
				SubmitItemCout = p1.ReadInt32();
				break;
			case 16u:
				ChasmId = p1.ReadInt32();
				break;
			}
		}
	}
}
