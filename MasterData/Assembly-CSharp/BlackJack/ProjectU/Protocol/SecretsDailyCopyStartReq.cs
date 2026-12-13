using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopyStartReq : IMessage<SecretsDailyCopyStartReq>, IMessage, IEquatable<SecretsDailyCopyStartReq>, IDeepCloneable<SecretsDailyCopyStartReq>
{
	private static readonly MessageParser<SecretsDailyCopyStartReq> _parser = new MessageParser<SecretsDailyCopyStartReq>(() => new SecretsDailyCopyStartReq());

	private UnknownFieldSet _unknownFields;

	public const int CopyTypeFieldNumber = 1;

	private int CopyType_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int CliqueMissionIdFieldNumber = 3;

	private int CliqueMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopyStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CliqueMissionId
	{
		get
		{
			return CliqueMissionId_;
		}
		set
		{
			CliqueMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartReq()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartReq(SecretsDailyCopyStartReq _1)
		: this()
	{
		CopyType_ = _1.CopyType_;
		SectionId_ = _1.SectionId_;
		CliqueMissionId_ = _1.CliqueMissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartReq Clone()
	{
		return new SecretsDailyCopyStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsDailyCopyStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (CliqueMissionId != _1.CliqueMissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CopyType != 0)
		{
			num ^= CopyType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (CliqueMissionId != 0)
		{
			num ^= CliqueMissionId.GetHashCode();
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
		if (CopyType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SectionId);
		}
		if (CliqueMissionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CliqueMissionId);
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (CliqueMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsDailyCopyStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.CopyType != 0)
			{
				CopyType = _1.CopyType;
			}
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			if (_1.CliqueMissionId != 0)
			{
				CliqueMissionId = _1.CliqueMissionId;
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
				CopyType = _1.ReadInt32();
				break;
			case 16u:
				SectionId = _1.ReadInt32();
				break;
			case 24u:
				CliqueMissionId = _1.ReadInt32();
				break;
			}
		}
	}
}
