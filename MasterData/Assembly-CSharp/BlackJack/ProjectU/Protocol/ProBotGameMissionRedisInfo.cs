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
	public ProBotGameMissionRedisInfo(ProBotGameMissionRedisInfo p1)
		: this()
	{
		UserIds_ = p1.UserIds_.Clone();
		Id_ = p1.Id_;
		IsComplete_ = p1.IsComplete_;
		TotalUsers_ = p1.TotalUsers_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameMissionRedisInfo Clone()
	{
		return new ProBotGameMissionRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameMissionRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameMissionRedisInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		if (TotalUsers != p1.TotalUsers)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsComplete);
		}
		if (TotalUsers != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TotalUsers);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBotGameMissionRedisInfo p1)
	{
		if (p1 != null)
		{
			UserIds_.Add(p1.UserIds_);
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsComplete)
			{
				IsComplete = p1.IsComplete;
			}
			if (p1.TotalUsers != 0)
			{
				TotalUsers = p1.TotalUsers;
			}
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
			case 10u:
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				IsComplete = p1.ReadBool();
				break;
			case 32u:
				TotalUsers = p1.ReadInt32();
				break;
			}
		}
	}
}
