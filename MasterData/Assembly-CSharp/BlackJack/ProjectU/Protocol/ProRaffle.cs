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
	public ProRaffle(ProRaffle p1)
		: this()
	{
		PinBallMachines_ = p1.PinBallMachines_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRaffle Clone()
	{
		return new ProRaffle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRaffle);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRaffle p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PinBallMachines_.Equals(p1.PinBallMachines_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		PinBallMachines_.WriteTo(p1, _repeated_PinBallMachines_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProRaffle p1)
	{
		if (p1 != null)
		{
			PinBallMachines_.Add(p1.PinBallMachines_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PinBallMachines_.AddEntriesFrom(p1, _repeated_PinBallMachines_codec);
			}
		}
	}
}
