using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLockGameFuncParam : IMessage<ProLockGameFuncParam>, IMessage, IEquatable<ProLockGameFuncParam>, IDeepCloneable<ProLockGameFuncParam>
{
	private static readonly MessageParser<ProLockGameFuncParam> _parser = new MessageParser<ProLockGameFuncParam>(() => new ProLockGameFuncParam());

	private UnknownFieldSet _unknownFields;

	public const int P1FieldNumber = 1;

	private int P1_;

	public const int P2FieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_P2_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> P2_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProLockGameFuncParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameFunctionLockReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> P2 => P2_;

	[DebuggerNonUserCode]
	public ProLockGameFuncParam()
	{
	}

	[DebuggerNonUserCode]
	public ProLockGameFuncParam(ProLockGameFuncParam p1)
		: this()
	{
		P1_ = p1.P1_;
		P2_ = p1.P2_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLockGameFuncParam Clone()
	{
		return new ProLockGameFuncParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLockGameFuncParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLockGameFuncParam p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (!P2_.Equals(p1.P2_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		num ^= P2_.GetHashCode();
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
		if (P1 != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(P1);
		}
		P2_.WriteTo(p1, _repeated_P2_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		num += P2_.CalculateSize(_repeated_P2_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProLockGameFuncParam p1)
	{
		if (p1 != null)
		{
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			P2_.Add(p1.P2_);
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
				P1 = p1.ReadInt32();
				break;
			case 18u:
				P2_.AddEntriesFrom(p1, _repeated_P2_codec);
				break;
			}
		}
	}
}
