using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RefreshCooperateDelegateMissionReq : IMessage<RefreshCooperateDelegateMissionReq>, IMessage, IEquatable<RefreshCooperateDelegateMissionReq>, IDeepCloneable<RefreshCooperateDelegateMissionReq>
{
	private static readonly MessageParser<RefreshCooperateDelegateMissionReq> _parser = new MessageParser<RefreshCooperateDelegateMissionReq>(() => new RefreshCooperateDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int DelegateMissionIdFieldNumber = 1;

	private int DelegateMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<RefreshCooperateDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RefreshCooperateDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public RefreshCooperateDelegateMissionReq(RefreshCooperateDelegateMissionReq p1)
		: this()
	{
		DelegateMissionId_ = p1.DelegateMissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RefreshCooperateDelegateMissionReq Clone()
	{
		return new RefreshCooperateDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RefreshCooperateDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RefreshCooperateDelegateMissionReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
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
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DelegateMissionId);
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
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RefreshCooperateDelegateMissionReq p1)
	{
		if (p1 != null)
		{
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				DelegateMissionId = p1.ReadInt32();
			}
		}
	}
}
