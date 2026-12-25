using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsSpiritLightSweepReq : IMessage<SecretsSpiritLightSweepReq>, IMessage, IEquatable<SecretsSpiritLightSweepReq>, IDeepCloneable<SecretsSpiritLightSweepReq>
{
	private static readonly MessageParser<SecretsSpiritLightSweepReq> _parser = new MessageParser<SecretsSpiritLightSweepReq>(() => new SecretsSpiritLightSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int SpiritLightIdFieldNumber = 2;

	private int SpiritLightId_;

	public const int NumFieldNumber = 3;

	private int Num_;

	[DebuggerNonUserCode]
	public static MessageParser<SecretsSpiritLightSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SpiritLightId
	{
		get
		{
			return SpiritLightId_;
		}
		set
		{
			SpiritLightId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Num
	{
		get
		{
			return Num_;
		}
		set
		{
			Num_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsSpiritLightSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public SecretsSpiritLightSweepReq(SecretsSpiritLightSweepReq p1)
		: this()
	{
		SpiritLightId_ = p1.SpiritLightId_;
		Num_ = p1.Num_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsSpiritLightSweepReq Clone()
	{
		return new SecretsSpiritLightSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsSpiritLightSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsSpiritLightSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SpiritLightId != p1.SpiritLightId)
		{
			return false;
		}
		if (Num != p1.Num)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SpiritLightId != 0)
		{
			num ^= SpiritLightId.GetHashCode();
		}
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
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
		if (SpiritLightId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SpiritLightId);
		}
		if (Num != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Num);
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
		if (SpiritLightId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpiritLightId);
		}
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsSpiritLightSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.SpiritLightId != 0)
			{
				SpiritLightId = p1.SpiritLightId;
			}
			if (p1.Num != 0)
			{
				Num = p1.Num;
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
			case 16u:
				SpiritLightId = p1.ReadInt32();
				break;
			case 24u:
				Num = p1.ReadInt32();
				break;
			}
		}
	}
}
