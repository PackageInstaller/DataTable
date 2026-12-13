using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRaffle : IMessage<ProRaffle>, IMessage, IEquatable<ProRaffle>, IDeepCloneable<ProRaffle>
{
	private static readonly MessageParser<ProRaffle> _parser = new MessageParser<ProRaffle>(() => new ProRaffle());

	private UnknownFieldSet _unknownFields;

	public const int PinBallMachinesFieldNumber = 1;

	private static readonly FieldCodec<ProPinBallMachine> _repeated_PinBallMachines_codec = FieldCodec.ForMessage(10u, ProPinBallMachine.Parser);

	private readonly RepeatedField<ProPinBallMachine> PinBallMachines_ = new RepeatedField<ProPinBallMachine>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRaffle> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(320);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProPinBallMachine> PinBallMachines => PinBallMachines_;

	[DebuggerNonUserCode]
	public ProRaffle()
	{
	}

	[DebuggerNonUserCode]
	public ProRaffle(ProRaffle _1)
		: this()
	{
		PinBallMachines_ = _1.PinBallMachines_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRaffle Clone()
	{
		return new ProRaffle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRaffle);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRaffle _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!PinBallMachines_.Equals(_1.PinBallMachines_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PinBallMachines_.GetHashCode();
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
		PinBallMachines_.WriteTo(_1, _repeated_PinBallMachines_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PinBallMachines_.CalculateSize(_repeated_PinBallMachines_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRaffle _1)
	{
		if (_1 != null)
		{
			PinBallMachines_.Add(_1.PinBallMachines_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				PinBallMachines_.AddEntriesFrom(_1, _repeated_PinBallMachines_codec);
			}
		}
	}
}
