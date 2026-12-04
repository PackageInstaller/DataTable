using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyMissions : IMessage<SC_NotifyMissions>, IMessage, IEquatable<SC_NotifyMissions>, IDeepCloneable<SC_NotifyMissions>
{
	private static readonly MessageParser<SC_NotifyMissions> _parser = new MessageParser<SC_NotifyMissions>(() => new SC_NotifyMissions());

	private UnknownFieldSet _unknownFields;

	public const int MissionsFieldNumber = 1;

	private static readonly FieldCodec<MissionClient> _repeated_missions_codec = FieldCodec.ForMessage(10u, MissionClient.Parser);

	private readonly RepeatedField<MissionClient> missions_ = new RepeatedField<MissionClient>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyMissions> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<MissionClient> Missions => missions_;

	[DebuggerNonUserCode]
	public SC_NotifyMissions()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyMissions(SC_NotifyMissions other)
		: this()
	{
		missions_ = other.missions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyMissions Clone()
	{
		return new SC_NotifyMissions(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyMissions);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyMissions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!missions_.Equals(other.missions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= missions_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		missions_.WriteTo(output, _repeated_missions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += missions_.CalculateSize(_repeated_missions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyMissions other)
	{
		if (other != null)
		{
			missions_.Add(other.missions_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				missions_.AddEntriesFrom(input, _repeated_missions_codec);
			}
		}
	}
}
