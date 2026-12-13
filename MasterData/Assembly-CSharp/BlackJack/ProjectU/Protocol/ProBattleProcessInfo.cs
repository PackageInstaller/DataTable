using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleProcessInfo : IMessage<ProBattleProcessInfo>, IMessage, IEquatable<ProBattleProcessInfo>, IDeepCloneable<ProBattleProcessInfo>
{
	private static readonly MessageParser<ProBattleProcessInfo> _parser = new MessageParser<ProBattleProcessInfo>(() => new ProBattleProcessInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int ParamsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	public const int RandomSeedFieldNumber = 3;

	private int RandomSeed_;

	public const int ControllerIdFieldNumber = 4;

	private int ControllerId_;

	public const int FriendAidBattleInfoFieldNumber = 5;

	private ProFriendAidBattleInfo FriendAidBattleInfo_;

	public const int BotGameAidBattleInfosFieldNumber = 6;

	private static readonly FieldCodec<ProBotGameAidBattleInfo> _repeated_BotGameAidBattleInfos_codec = FieldCodec.ForMessage(50u, ProBotGameAidBattleInfo.Parser);

	private readonly RepeatedField<ProBotGameAidBattleInfo> BotGameAidBattleInfos_ = new RepeatedField<ProBotGameAidBattleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleProcessInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(73);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFriendAidBattleInfo FriendAidBattleInfo
	{
		get
		{
			return FriendAidBattleInfo_;
		}
		set
		{
			FriendAidBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBotGameAidBattleInfo> BotGameAidBattleInfos => BotGameAidBattleInfos_;

	[DebuggerNonUserCode]
	public ProBattleProcessInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleProcessInfo(ProBattleProcessInfo _1)
		: this()
	{
		BattleType_ = _1.BattleType_;
		Params_ = _1.Params_.Clone();
		RandomSeed_ = _1.RandomSeed_;
		ControllerId_ = _1.ControllerId_;
		FriendAidBattleInfo_ = ((_1.FriendAidBattleInfo_ != null) ? _1.FriendAidBattleInfo_.Clone() : null);
		BotGameAidBattleInfos_ = _1.BotGameAidBattleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleProcessInfo Clone()
	{
		return new ProBattleProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleProcessInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (RandomSeed != _1.RandomSeed)
		{
			return false;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!object.Equals(FriendAidBattleInfo, _1.FriendAidBattleInfo))
		{
			return false;
		}
		if (!BotGameAidBattleInfos_.Equals(_1.BotGameAidBattleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (FriendAidBattleInfo_ != null)
		{
			num ^= FriendAidBattleInfo.GetHashCode();
		}
		num ^= BotGameAidBattleInfos_.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleType);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (RandomSeed != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RandomSeed);
		}
		if (ControllerId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ControllerId);
		}
		if (FriendAidBattleInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(FriendAidBattleInfo);
		}
		BotGameAidBattleInfos_.WriteTo(_1, _repeated_BotGameAidBattleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (FriendAidBattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FriendAidBattleInfo);
		}
		num += BotGameAidBattleInfos_.CalculateSize(_repeated_BotGameAidBattleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleProcessInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		Params_.Add(_1.Params_);
		if (_1.RandomSeed != 0)
		{
			RandomSeed = _1.RandomSeed;
		}
		if (_1.ControllerId != 0)
		{
			ControllerId = _1.ControllerId;
		}
		if (_1.FriendAidBattleInfo_ != null)
		{
			if (FriendAidBattleInfo_ == null)
			{
				FriendAidBattleInfo_ = new ProFriendAidBattleInfo();
			}
			FriendAidBattleInfo.MergeFrom(_1.FriendAidBattleInfo);
		}
		BotGameAidBattleInfos_.Add(_1.BotGameAidBattleInfos_);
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
			case 8u:
				BattleType = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				break;
			case 24u:
				RandomSeed = _1.ReadInt32();
				break;
			case 32u:
				ControllerId = _1.ReadInt32();
				break;
			case 42u:
				if (FriendAidBattleInfo_ == null)
				{
					FriendAidBattleInfo_ = new ProFriendAidBattleInfo();
				}
				_1.ReadMessage(FriendAidBattleInfo_);
				break;
			case 50u:
				BotGameAidBattleInfos_.AddEntriesFrom(_1, _repeated_BotGameAidBattleInfos_codec);
				break;
			}
		}
	}
}
