using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameCSSPlayerInfo : IMessage<ProBotGameCSSPlayerInfo>, IMessage, IEquatable<ProBotGameCSSPlayerInfo>, IDeepCloneable<ProBotGameCSSPlayerInfo>
{
	private static readonly MessageParser<ProBotGameCSSPlayerInfo> _parser = new MessageParser<ProBotGameCSSPlayerInfo>(() => new ProBotGameCSSPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int DisplayInfoFieldNumber = 1;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int JoinTimeFieldNumber = 3;

	private long JoinTime_;

	public const int UserIdFieldNumber = 4;

	private string UserId_ = "";

	public const int BottedInfoFieldNumber = 5;

	private ProBotGameBottedInfo BottedInfo_;

	public const int IsJoinFieldNumber = 6;

	private bool IsJoin_;

	public const int BestBattleDisplayInfoFieldNumber = 7;

	private ProBotGameBattleDisplayInfo BestBattleDisplayInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameCSSPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo DisplayInfo
	{
		get
		{
			return DisplayInfo_;
		}
		set
		{
			DisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JoinTime
	{
		get
		{
			return JoinTime_;
		}
		set
		{
			JoinTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo BottedInfo
	{
		get
		{
			return BottedInfo_;
		}
		set
		{
			BottedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsJoin
	{
		get
		{
			return IsJoin_;
		}
		set
		{
			IsJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo BestBattleDisplayInfo
	{
		get
		{
			return BestBattleDisplayInfo_;
		}
		set
		{
			BestBattleDisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSPlayerInfo(ProBotGameCSSPlayerInfo _1)
		: this()
	{
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		EntryId_ = _1.EntryId_;
		JoinTime_ = _1.JoinTime_;
		UserId_ = _1.UserId_;
		BottedInfo_ = ((_1.BottedInfo_ != null) ? _1.BottedInfo_.Clone() : null);
		IsJoin_ = _1.IsJoin_;
		BestBattleDisplayInfo_ = ((_1.BestBattleDisplayInfo_ != null) ? _1.BestBattleDisplayInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSPlayerInfo Clone()
	{
		return new ProBotGameCSSPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameCSSPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (JoinTime != _1.JoinTime)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!object.Equals(BottedInfo, _1.BottedInfo))
		{
			return false;
		}
		if (IsJoin != _1.IsJoin)
		{
			return false;
		}
		if (!object.Equals(BestBattleDisplayInfo, _1.BestBattleDisplayInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (JoinTime != 0L)
		{
			num ^= JoinTime.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (BottedInfo_ != null)
		{
			num ^= BottedInfo.GetHashCode();
		}
		if (IsJoin)
		{
			num ^= IsJoin.GetHashCode();
		}
		if (BestBattleDisplayInfo_ != null)
		{
			num ^= BestBattleDisplayInfo.GetHashCode();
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
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(DisplayInfo);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (JoinTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(JoinTime);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(UserId);
		}
		if (BottedInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(BottedInfo);
		}
		if (IsJoin)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsJoin);
		}
		if (BestBattleDisplayInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(BestBattleDisplayInfo);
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
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (JoinTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JoinTime);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (BottedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BottedInfo);
		}
		if (IsJoin)
		{
			num += 2;
		}
		if (BestBattleDisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BestBattleDisplayInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameCSSPlayerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.JoinTime != 0L)
		{
			JoinTime = _1.JoinTime;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.BottedInfo_ != null)
		{
			if (BottedInfo_ == null)
			{
				BottedInfo_ = new ProBotGameBottedInfo();
			}
			BottedInfo.MergeFrom(_1.BottedInfo);
		}
		if (_1.IsJoin)
		{
			IsJoin = _1.IsJoin;
		}
		if (_1.BestBattleDisplayInfo_ != null)
		{
			if (BestBattleDisplayInfo_ == null)
			{
				BestBattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
			}
			BestBattleDisplayInfo.MergeFrom(_1.BestBattleDisplayInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				JoinTime = _1.ReadInt64();
				break;
			case 34u:
				UserId = _1.ReadString();
				break;
			case 42u:
				if (BottedInfo_ == null)
				{
					BottedInfo_ = new ProBotGameBottedInfo();
				}
				_1.ReadMessage(BottedInfo_);
				break;
			case 48u:
				IsJoin = _1.ReadBool();
				break;
			case 58u:
				if (BestBattleDisplayInfo_ == null)
				{
					BestBattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
				}
				_1.ReadMessage(BestBattleDisplayInfo_);
				break;
			}
		}
	}
}
