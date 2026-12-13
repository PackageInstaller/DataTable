using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaMvpInfo : IMessage<ProPeakArenaMvpInfo>, IMessage, IEquatable<ProPeakArenaMvpInfo>, IDeepCloneable<ProPeakArenaMvpInfo>
{
	private static readonly MessageParser<ProPeakArenaMvpInfo> _parser = new MessageParser<ProPeakArenaMvpInfo>(() => new ProPeakArenaMvpInfo());

	private UnknownFieldSet _unknownFields;

	public const int MvpCharIdFieldNumber = 1;

	private int MvpCharId_;

	public const int MvpSkinIdFieldNumber = 2;

	private int MvpSkinId_;

	public const int MvpTypeFieldNumber = 3;

	private int MvpType_;

	public const int MvpScoreFieldNumber = 4;

	private int MvpScore_;

	public const int DamageRatioFieldNumber = 5;

	private int DamageRatio_;

	public const int DefendRatioFieldNumber = 6;

	private int DefendRatio_;

	public const int KillNumFieldNumber = 7;

	private int KillNum_;

	public const int KilledCharIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_KilledCharIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> KilledCharIds_ = new RepeatedField<int>();

	public const int UserIdFieldNumber = 9;

	private string UserId_ = "";

	public const int StarFieldNumber = 10;

	private int Star_;

	public const int UserNameFieldNumber = 11;

	private string UserName_ = "";

	public const int HeadIconFieldNumber = 12;

	private long HeadIcon_;

	public const int LevelFieldNumber = 13;

	private int Level_;

	public const int NameplateFieldNumber = 14;

	private int Nameplate_;

	public const int AchievementIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaMvpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(78);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MvpCharId
	{
		get
		{
			return MvpCharId_;
		}
		set
		{
			MvpCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MvpSkinId
	{
		get
		{
			return MvpSkinId_;
		}
		set
		{
			MvpSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MvpType
	{
		get
		{
			return MvpType_;
		}
		set
		{
			MvpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MvpScore
	{
		get
		{
			return MvpScore_;
		}
		set
		{
			MvpScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageRatio
	{
		get
		{
			return DamageRatio_;
		}
		set
		{
			DamageRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendRatio
	{
		get
		{
			return DefendRatio_;
		}
		set
		{
			DefendRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillNum
	{
		get
		{
			return KillNum_;
		}
		set
		{
			KillNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KilledCharIds => KilledCharIds_;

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
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return UserName_;
		}
		set
		{
			UserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Nameplate
	{
		get
		{
			return Nameplate_;
		}
		set
		{
			Nameplate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public ProPeakArenaMvpInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMvpInfo(ProPeakArenaMvpInfo _1)
		: this()
	{
		MvpCharId_ = _1.MvpCharId_;
		MvpSkinId_ = _1.MvpSkinId_;
		MvpType_ = _1.MvpType_;
		MvpScore_ = _1.MvpScore_;
		DamageRatio_ = _1.DamageRatio_;
		DefendRatio_ = _1.DefendRatio_;
		KillNum_ = _1.KillNum_;
		KilledCharIds_ = _1.KilledCharIds_.Clone();
		UserId_ = _1.UserId_;
		Star_ = _1.Star_;
		UserName_ = _1.UserName_;
		HeadIcon_ = _1.HeadIcon_;
		Level_ = _1.Level_;
		Nameplate_ = _1.Nameplate_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMvpInfo Clone()
	{
		return new ProPeakArenaMvpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaMvpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaMvpInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MvpCharId != _1.MvpCharId)
		{
			return false;
		}
		if (MvpSkinId != _1.MvpSkinId)
		{
			return false;
		}
		if (MvpType != _1.MvpType)
		{
			return false;
		}
		if (MvpScore != _1.MvpScore)
		{
			return false;
		}
		if (DamageRatio != _1.DamageRatio)
		{
			return false;
		}
		if (DefendRatio != _1.DefendRatio)
		{
			return false;
		}
		if (KillNum != _1.KillNum)
		{
			return false;
		}
		if (!KilledCharIds_.Equals(_1.KilledCharIds_))
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (UserName != _1.UserName)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Nameplate != _1.Nameplate)
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MvpCharId != 0)
		{
			num ^= MvpCharId.GetHashCode();
		}
		if (MvpSkinId != 0)
		{
			num ^= MvpSkinId.GetHashCode();
		}
		if (MvpType != 0)
		{
			num ^= MvpType.GetHashCode();
		}
		if (MvpScore != 0)
		{
			num ^= MvpScore.GetHashCode();
		}
		if (DamageRatio != 0)
		{
			num ^= DamageRatio.GetHashCode();
		}
		if (DefendRatio != 0)
		{
			num ^= DefendRatio.GetHashCode();
		}
		if (KillNum != 0)
		{
			num ^= KillNum.GetHashCode();
		}
		num ^= KilledCharIds_.GetHashCode();
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Nameplate != 0)
		{
			num ^= Nameplate.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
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
		if (MvpCharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MvpCharId);
		}
		if (MvpSkinId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MvpSkinId);
		}
		if (MvpType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MvpType);
		}
		if (MvpScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MvpScore);
		}
		if (DamageRatio != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DamageRatio);
		}
		if (DefendRatio != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DefendRatio);
		}
		if (KillNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(KillNum);
		}
		KilledCharIds_.WriteTo(_1, _repeated_KilledCharIds_codec);
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(UserId);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Star);
		}
		if (UserName.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(UserName);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(HeadIcon);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(Level);
		}
		if (Nameplate != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(Nameplate);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MvpCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpCharId);
		}
		if (MvpSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpSkinId);
		}
		if (MvpType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpType);
		}
		if (MvpScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpScore);
		}
		if (DamageRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageRatio);
		}
		if (DefendRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendRatio);
		}
		if (KillNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillNum);
		}
		num += KilledCharIds_.CalculateSize(_repeated_KilledCharIds_codec);
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Nameplate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nameplate);
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaMvpInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MvpCharId != 0)
			{
				MvpCharId = _1.MvpCharId;
			}
			if (_1.MvpSkinId != 0)
			{
				MvpSkinId = _1.MvpSkinId;
			}
			if (_1.MvpType != 0)
			{
				MvpType = _1.MvpType;
			}
			if (_1.MvpScore != 0)
			{
				MvpScore = _1.MvpScore;
			}
			if (_1.DamageRatio != 0)
			{
				DamageRatio = _1.DamageRatio;
			}
			if (_1.DefendRatio != 0)
			{
				DefendRatio = _1.DefendRatio;
			}
			if (_1.KillNum != 0)
			{
				KillNum = _1.KillNum;
			}
			KilledCharIds_.Add(_1.KilledCharIds_);
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Star != 0)
			{
				Star = _1.Star;
			}
			if (_1.UserName.Length != 0)
			{
				UserName = _1.UserName;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Nameplate != 0)
			{
				Nameplate = _1.Nameplate;
			}
			AchievementIds_.Add(_1.AchievementIds_);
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
				MvpCharId = _1.ReadInt32();
				break;
			case 16u:
				MvpSkinId = _1.ReadInt32();
				break;
			case 24u:
				MvpType = _1.ReadInt32();
				break;
			case 32u:
				MvpScore = _1.ReadInt32();
				break;
			case 40u:
				DamageRatio = _1.ReadInt32();
				break;
			case 48u:
				DefendRatio = _1.ReadInt32();
				break;
			case 56u:
				KillNum = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				KilledCharIds_.AddEntriesFrom(_1, _repeated_KilledCharIds_codec);
				break;
			case 74u:
				UserId = _1.ReadString();
				break;
			case 80u:
				Star = _1.ReadInt32();
				break;
			case 90u:
				UserName = _1.ReadString();
				break;
			case 96u:
				HeadIcon = _1.ReadInt64();
				break;
			case 104u:
				Level = _1.ReadInt32();
				break;
			case 112u:
				Nameplate = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			}
		}
	}
}
