using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSurvivalInfo : IMessage<UserSurvivalInfo>, IMessage, IEquatable<UserSurvivalInfo>, IDeepCloneable<UserSurvivalInfo>
{
	private static readonly MessageParser<UserSurvivalInfo> _parser = new MessageParser<UserSurvivalInfo>(() => new UserSurvivalInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelSurvivalInfoFieldNumber = 1;

	private static readonly FieldCodec<UserSurvivalLevelInfo> _repeated_levelSurvivalInfo_codec = FieldCodec.ForMessage(10u, UserSurvivalLevelInfo.Parser);

	private readonly RepeatedField<UserSurvivalLevelInfo> levelSurvivalInfo_ = new RepeatedField<UserSurvivalLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSurvivalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSurvivalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserSurvivalLevelInfo> LevelSurvivalInfo => levelSurvivalInfo_;

	[DebuggerNonUserCode]
	public UserSurvivalInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserSurvivalInfo(UserSurvivalInfo other)
		: this()
	{
		levelSurvivalInfo_ = other.levelSurvivalInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSurvivalInfo Clone()
	{
		return new UserSurvivalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSurvivalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSurvivalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!levelSurvivalInfo_.Equals(other.levelSurvivalInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= levelSurvivalInfo_.GetHashCode();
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
		levelSurvivalInfo_.WriteTo(output, _repeated_levelSurvivalInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += levelSurvivalInfo_.CalculateSize(_repeated_levelSurvivalInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSurvivalInfo other)
	{
		if (other != null)
		{
			levelSurvivalInfo_.Add(other.levelSurvivalInfo_);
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
				levelSurvivalInfo_.AddEntriesFrom(input, _repeated_levelSurvivalInfo_codec);
			}
		}
	}
}
