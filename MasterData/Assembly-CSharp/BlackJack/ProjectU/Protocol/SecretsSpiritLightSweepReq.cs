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
	public SecretsSpiritLightSweepReq(SecretsSpiritLightSweepReq _1)
		: this()
	{
		SpiritLightId_ = _1.SpiritLightId_;
		Num_ = _1.Num_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsSpiritLightSweepReq Clone()
	{
		return new SecretsSpiritLightSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsSpiritLightSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsSpiritLightSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SpiritLightId != _1.SpiritLightId)
		{
			return false;
		}
		if (Num != _1.Num)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SpiritLightId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SpiritLightId);
		}
		if (Num != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Num);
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
	public void MergeFrom(SecretsSpiritLightSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.SpiritLightId != 0)
			{
				SpiritLightId = _1.SpiritLightId;
			}
			if (_1.Num != 0)
			{
				Num = _1.Num;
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
			case 16u:
				SpiritLightId = _1.ReadInt32();
				break;
			case 24u:
				Num = _1.ReadInt32();
				break;
			}
		}
	}
}
