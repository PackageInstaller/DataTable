using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameMissionRedisInfo : IMessage<ProBotGameMissionRedisInfo>, IMessage, IEquatable<ProBotGameMissionRedisInfo>, IDeepCloneable<ProBotGameMissionRedisInfo>
{
	private static readonly MessageParser<ProBotGameMissionRedisInfo> _parser = new MessageParser<ProBotGameMissionRedisInfo>(() => new ProBotGameMissionRedisInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int IsCompleteFieldNumber = 3;

	private bool IsComplete_;

	public const int TotalUsersFieldNumber = 4;

	private int TotalUsers_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameMissionRedisInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsComplete
	{
		get
		{
			return IsComplete_;
		}
		set
		{
			IsComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalUsers
	{
		get
		{
			return TotalUsers_;
		}
		set
		{
			TotalUsers_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameMissionRedisInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameMissionRedisInfo(ProBotGameMissionRedisInfo _1)
		: this()
	{
		UserIds_ = _1.UserIds_.Clone();
		Id_ = _1.Id_;
		IsComplete_ = _1.IsComplete_;
		TotalUsers_ = _1.TotalUsers_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameMissionRedisInfo Clone()
	{
		return new ProBotGameMissionRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameMissionRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameMissionRedisInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (IsComplete != _1.IsComplete)
		{
			return false;
		}
		if (TotalUsers != _1.TotalUsers)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserIds_.GetHashCode();
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
		}
		if (TotalUsers != 0)
		{
			num ^= TotalUsers.GetHashCode();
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
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsComplete);
		}
		if (TotalUsers != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalUsers);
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
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsComplete)
		{
			num += 2;
		}
		if (TotalUsers != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalUsers);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameMissionRedisInfo _1)
	{
		if (_1 != null)
		{
			UserIds_.Add(_1.UserIds_);
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsComplete)
			{
				IsComplete = _1.IsComplete;
			}
			if (_1.TotalUsers != 0)
			{
				TotalUsers = _1.TotalUsers;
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
			case 10u:
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
				break;
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 24u:
				IsComplete = _1.ReadBool();
				break;
			case 32u:
				TotalUsers = _1.ReadInt32();
				break;
			}
		}
	}
}
