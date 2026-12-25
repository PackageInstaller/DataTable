using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopySweepReq : IMessage<SecretsDailyCopySweepReq>, IMessage, IEquatable<SecretsDailyCopySweepReq>, IDeepCloneable<SecretsDailyCopySweepReq>
{
	private static readonly MessageParser<SecretsDailyCopySweepReq> _parser = new MessageParser<SecretsDailyCopySweepReq>(() => new SecretsDailyCopySweepReq());

	private UnknownFieldSet _unknownFields;

	public const int CopyTypeFieldNumber = 1;

	private int CopyType_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int UseSweepItemFieldNumber = 3;

	private bool UseSweepItem_;

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopySweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(4);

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
	public bool UseSweepItem
	{
		get
		{
			return UseSweepItem_;
		}
		set
		{
			UseSweepItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepReq()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepReq(SecretsDailyCopySweepReq p1)
		: this()
	{
		CopyType_ = p1.CopyType_;
		SectionId_ = p1.SectionId_;
		UseSweepItem_ = p1.UseSweepItem_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepReq Clone()
	{
		return new SecretsDailyCopySweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsDailyCopySweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopySweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (UseSweepItem != p1.UseSweepItem)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (UseSweepItem)
		{
			num ^= UseSweepItem.GetHashCode();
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
		if (CopyType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SectionId);
		}
		if (UseSweepItem)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(UseSweepItem);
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (UseSweepItem)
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
	public void MergeFrom(SecretsDailyCopySweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.CopyType != 0)
			{
				CopyType = p1.CopyType;
			}
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
			}
			if (p1.UseSweepItem)
			{
				UseSweepItem = p1.UseSweepItem;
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
				CopyType = p1.ReadInt32();
				break;
			case 16u:
				SectionId = p1.ReadInt32();
				break;
			case 24u:
				UseSweepItem = p1.ReadBool();
				break;
			}
		}
	}
}
