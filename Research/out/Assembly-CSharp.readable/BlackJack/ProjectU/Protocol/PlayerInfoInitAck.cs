using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerInfoInitAck : IMessage<PlayerInfoInitAck>, IMessage, IEquatable<PlayerInfoInitAck>, IDeepCloneable<PlayerInfoInitAck>
{
	private static readonly MessageParser<PlayerInfoInitAck> _parser = new MessageParser<PlayerInfoInitAck>(() => new PlayerInfoInitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ServerCurrTimeFieldNumber = 2;

	private long ServerCurrTime_;

	public const int NeedCreateCharacterFieldNumber = 3;

	private bool NeedCreateCharacter_;

	public const int NickNameFieldNumber = 4;

	private string NickName_ = "";

	public const int GameUserIdFieldNumber = 5;

	private string GameUserId_ = "";

	public const int IsNeedBattleReportLogFieldNumber = 6;

	private bool IsNeedBattleReportLog_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerInfoInitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ServerCurrTime
	{
		get
		{
			return ServerCurrTime_;
		}
		set
		{
			ServerCurrTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedCreateCharacter
	{
		get
		{
			return NeedCreateCharacter_;
		}
		set
		{
			NeedCreateCharacter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NickName
	{
		get
		{
			return NickName_;
		}
		set
		{
			NickName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GameUserId
	{
		get
		{
			return GameUserId_;
		}
		set
		{
			GameUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsNeedBattleReportLog
	{
		get
		{
			return IsNeedBattleReportLog_;
		}
		set
		{
			IsNeedBattleReportLog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitAck()
	{
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitAck(PlayerInfoInitAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ServerCurrTime_ = p1.ServerCurrTime_;
		NeedCreateCharacter_ = p1.NeedCreateCharacter_;
		NickName_ = p1.NickName_;
		GameUserId_ = p1.GameUserId_;
		IsNeedBattleReportLog_ = p1.IsNeedBattleReportLog_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitAck Clone()
	{
		return new PlayerInfoInitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerInfoInitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerInfoInitAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ServerCurrTime != p1.ServerCurrTime)
		{
			return false;
		}
		if (NeedCreateCharacter != p1.NeedCreateCharacter)
		{
			return false;
		}
		if (NickName != p1.NickName)
		{
			return false;
		}
		if (GameUserId != p1.GameUserId)
		{
			return false;
		}
		if (IsNeedBattleReportLog != p1.IsNeedBattleReportLog)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ServerCurrTime != 0L)
		{
			num ^= ServerCurrTime.GetHashCode();
		}
		if (NeedCreateCharacter)
		{
			num ^= NeedCreateCharacter.GetHashCode();
		}
		if (NickName.Length != 0)
		{
			num ^= NickName.GetHashCode();
		}
		if (GameUserId.Length != 0)
		{
			num ^= GameUserId.GetHashCode();
		}
		if (IsNeedBattleReportLog)
		{
			num ^= IsNeedBattleReportLog.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ServerCurrTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ServerCurrTime);
		}
		if (NeedCreateCharacter)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(NeedCreateCharacter);
		}
		if (NickName.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NickName);
		}
		if (GameUserId.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(GameUserId);
		}
		if (IsNeedBattleReportLog)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsNeedBattleReportLog);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ServerCurrTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerCurrTime);
		}
		if (NeedCreateCharacter)
		{
			num += 2;
		}
		if (NickName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NickName);
		}
		if (GameUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GameUserId);
		}
		if (IsNeedBattleReportLog)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerInfoInitAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ServerCurrTime != 0L)
			{
				ServerCurrTime = p1.ServerCurrTime;
			}
			if (p1.NeedCreateCharacter)
			{
				NeedCreateCharacter = p1.NeedCreateCharacter;
			}
			if (p1.NickName.Length != 0)
			{
				NickName = p1.NickName;
			}
			if (p1.GameUserId.Length != 0)
			{
				GameUserId = p1.GameUserId;
			}
			if (p1.IsNeedBattleReportLog)
			{
				IsNeedBattleReportLog = p1.IsNeedBattleReportLog;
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				ServerCurrTime = p1.ReadInt64();
				break;
			case 24u:
				NeedCreateCharacter = p1.ReadBool();
				break;
			case 34u:
				NickName = p1.ReadString();
				break;
			case 42u:
				GameUserId = p1.ReadString();
				break;
			case 48u:
				IsNeedBattleReportLog = p1.ReadBool();
				break;
			}
		}
	}
}
