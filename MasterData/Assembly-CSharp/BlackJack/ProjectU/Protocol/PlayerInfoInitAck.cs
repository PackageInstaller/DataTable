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
	public PlayerInfoInitAck(PlayerInfoInitAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ServerCurrTime_ = _1.ServerCurrTime_;
		NeedCreateCharacter_ = _1.NeedCreateCharacter_;
		NickName_ = _1.NickName_;
		GameUserId_ = _1.GameUserId_;
		IsNeedBattleReportLog_ = _1.IsNeedBattleReportLog_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitAck Clone()
	{
		return new PlayerInfoInitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerInfoInitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerInfoInitAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ServerCurrTime != _1.ServerCurrTime)
		{
			return false;
		}
		if (NeedCreateCharacter != _1.NeedCreateCharacter)
		{
			return false;
		}
		if (NickName != _1.NickName)
		{
			return false;
		}
		if (GameUserId != _1.GameUserId)
		{
			return false;
		}
		if (IsNeedBattleReportLog != _1.IsNeedBattleReportLog)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ServerCurrTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(ServerCurrTime);
		}
		if (NeedCreateCharacter)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(NeedCreateCharacter);
		}
		if (NickName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NickName);
		}
		if (GameUserId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(GameUserId);
		}
		if (IsNeedBattleReportLog)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsNeedBattleReportLog);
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
	public void MergeFrom(PlayerInfoInitAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ServerCurrTime != 0L)
			{
				ServerCurrTime = _1.ServerCurrTime;
			}
			if (_1.NeedCreateCharacter)
			{
				NeedCreateCharacter = _1.NeedCreateCharacter;
			}
			if (_1.NickName.Length != 0)
			{
				NickName = _1.NickName;
			}
			if (_1.GameUserId.Length != 0)
			{
				GameUserId = _1.GameUserId;
			}
			if (_1.IsNeedBattleReportLog)
			{
				IsNeedBattleReportLog = _1.IsNeedBattleReportLog;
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ServerCurrTime = _1.ReadInt64();
				break;
			case 24u:
				NeedCreateCharacter = _1.ReadBool();
				break;
			case 34u:
				NickName = _1.ReadString();
				break;
			case 42u:
				GameUserId = _1.ReadString();
				break;
			case 48u:
				IsNeedBattleReportLog = _1.ReadBool();
				break;
			}
		}
	}
}
