using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllMission : IMessage<SC_NotifyAllMission>, IMessage, IEquatable<SC_NotifyAllMission>, IDeepCloneable<SC_NotifyAllMission>
{
	private static readonly MessageParser<SC_NotifyAllMission> _parser = new MessageParser<SC_NotifyAllMission>(() => new SC_NotifyAllMission());

	private UnknownFieldSet _unknownFields;

	public const int MissionsFieldNumber = 1;

	private static readonly FieldCodec<MissionClient> _repeated_missions_codec = FieldCodec.ForMessage(10u, MissionClient.Parser);

	private readonly RepeatedField<MissionClient> missions_ = new RepeatedField<MissionClient>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<MissionClient> Missions => missions_;

	[DebuggerNonUserCode]
	public SC_NotifyAllMission()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllMission(SC_NotifyAllMission other)
		: this()
	{
		missions_ = other.missions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllMission Clone()
	{
		return new SC_NotifyAllMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllMission other)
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
	public void MergeFrom(SC_NotifyAllMission other)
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
