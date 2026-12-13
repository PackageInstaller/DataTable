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
	public ProLockGameFuncParam(ProLockGameFuncParam _1)
		: this()
	{
		P1_ = _1.P1_;
		P2_ = _1.P2_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLockGameFuncParam Clone()
	{
		return new ProLockGameFuncParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProLockGameFuncParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLockGameFuncParam _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (!P2_.Equals(_1.P2_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (P1 != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(P1);
		}
		P2_.WriteTo(_1, _repeated_P2_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProLockGameFuncParam _1)
	{
		if (_1 != null)
		{
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			P2_.Add(_1.P2_);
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
				P1 = _1.ReadInt32();
				break;
			case 18u:
				P2_.AddEntriesFrom(_1, _repeated_P2_codec);
				break;
			}
		}
	}
}
