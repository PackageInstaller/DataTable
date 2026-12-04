using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserMission : IMessage<UserMission>, IMessage, IEquatable<UserMission>, IDeepCloneable<UserMission>
{
	private static readonly MessageParser<UserMission> _parser = new MessageParser<UserMission>(() => new UserMission());

	private UnknownFieldSet _unknownFields;

	public const int MissionsFieldNumber = 1;

	private static readonly FieldCodec<Mission> _repeated_missions_codec = FieldCodec.ForMessage(10u, Mission.Parser);

	private readonly RepeatedField<Mission> missions_ = new RepeatedField<Mission>();

	public const int SystemIdCondIdMissIdMapFieldNumber = 2;

	private static readonly MapField<int, condId2MissId>.Codec _map_systemIdCondIdMissIdMap_codec = new MapField<int, condId2MissId>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, condId2MissId.Parser), 18u);

	private readonly MapField<int, condId2MissId> systemIdCondIdMissIdMap_ = new MapField<int, condId2MissId>();

	public const int VersionFieldNumber = 3;

	private int version_;

	[DebuggerNonUserCode]
	public static MessageParser<UserMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Mission> Missions => missions_;

	[DebuggerNonUserCode]
	public MapField<int, condId2MissId> SystemIdCondIdMissIdMap => systemIdCondIdMissIdMap_;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMission()
	{
	}

	[DebuggerNonUserCode]
	public UserMission(UserMission other)
		: this()
	{
		missions_ = other.missions_.Clone();
		systemIdCondIdMissIdMap_ = other.systemIdCondIdMissIdMap_.Clone();
		version_ = other.version_;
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
		if (!SystemIdCondIdMissIdMap.Equals(other.SystemIdCondIdMissIdMap))
		{
			return false;
		}
		if (Version != other.Version)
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
		num ^= SystemIdCondIdMissIdMap.GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		missions_.WriteTo(output, _repeated_missions_codec);
		systemIdCondIdMissIdMap_.WriteTo(output, _map_systemIdCondIdMissIdMap_codec);
		if (Version != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Version);
		}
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
		num += systemIdCondIdMissIdMap_.CalculateSize(_map_systemIdCondIdMissIdMap_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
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
			systemIdCondIdMissIdMap_.Add(other.systemIdCondIdMissIdMap_);
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				missions_.AddEntriesFrom(input, _repeated_missions_codec);
				break;
			case 18u:
				systemIdCondIdMissIdMap_.AddEntriesFrom(input, _map_systemIdCondIdMissIdMap_codec);
				break;
			case 24u:
				Version = input.ReadInt32();
				break;
			}
		}
	}
}
