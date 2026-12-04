using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserMission : IMessage<UserMission>, IMessage, IEquatable<UserMission>, IDeepCloneable<UserMission>
{
	private static readonly MessageParser<UserMission> _parser = new MessageParser<UserMission>(() => new UserMission());

	private UnknownFieldSet _unknownFields;

	public const int MissionsFieldNumber = 1;

	private static readonly FieldCodec<Mission> _repeated_missions_codec = FieldCodec.ForMessage(10u, Mission.Parser);

	private readonly RepeatedField<Mission> missions_ = new RepeatedField<Mission>();

	[DebuggerNonUserCode]
	public static MessageParser<UserMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Mission> Missions => missions_;

	[DebuggerNonUserCode]
	public UserMission()
	{
	}

	[DebuggerNonUserCode]
	public UserMission(UserMission other)
		: this()
	{
		missions_ = other.missions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMission Clone()
	{
		return new UserMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMission other)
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
	public void MergeFrom(UserMission other)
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
