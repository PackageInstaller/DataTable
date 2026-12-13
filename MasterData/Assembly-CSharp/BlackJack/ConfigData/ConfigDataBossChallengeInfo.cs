using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeInfo : IMessage<ConfigDataBossChallengeInfo>, IMessage, IEquatable<ConfigDataBossChallengeInfo>, IDeepCloneable<ConfigDataBossChallengeInfo>
{
	public List<ConfigDataBossChallengeLevelInfo> BossLevelInfos = new List<ConfigDataBossChallengeLevelInfo>();

	private static readonly MessageParser<ConfigDataBossChallengeInfo> _parser = new MessageParser<ConfigDataBossChallengeInfo>(() => new ConfigDataBossChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int EntryIdFieldNumber = 4;

	private int EntryId_;

	public const int ActorSignIdFieldNumber = 5;

	private ActorSign ActorSignId_;

	public const int BgImageStrFieldNumber = 6;

	private string BgImageStr_ = "";

	public const int BgSignImageStrFieldNumber = 7;

	private string BgSignImageStr_ = "";

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int InfoStrKeyFieldNumber = 9;

	private string InfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelList => LevelList_;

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
	public ActorSign ActorSignId
	{
		get
		{
			return ActorSignId_;
		}
		set
		{
			ActorSignId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BgImageStr
	{
		get
		{
			return BgImageStr_;
		}
		set
		{
			BgImageStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BgSignImageStr
	{
		get
		{
			return BgSignImageStr_;
		}
		set
		{
			BgSignImageStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string InfoStrKey
	{
		get
		{
			return InfoStrKey_;
		}
		set
		{
			InfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Info => ConfigDataUtils._0024kGb(InfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeInfo(ConfigDataBossChallengeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelList_ = _1.LevelList_.Clone();
		EntryId_ = _1.EntryId_;
		ActorSignId_ = _1.ActorSignId_;
		BgImageStr_ = _1.BgImageStr_;
		BgSignImageStr_ = _1.BgSignImageStr_;
		NameStrKey_ = _1.NameStrKey_;
		InfoStrKey_ = _1.InfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeInfo Clone()
	{
		return new ConfigDataBossChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBossChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (ActorSignId != _1.ActorSignId)
		{
			return false;
		}
		if (BgImageStr != _1.BgImageStr)
		{
			return false;
		}
		if (BgSignImageStr != _1.BgSignImageStr)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (InfoStrKey != _1.InfoStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= LevelList_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSignId.GetHashCode();
		}
		if (BgImageStr.Length != 0)
		{
			num ^= BgImageStr.GetHashCode();
		}
		if (BgSignImageStr.Length != 0)
		{
			num ^= BgSignImageStr.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (InfoStrKey.Length != 0)
		{
			num ^= InfoStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EntryId);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ActorSignId);
		}
		if (BgImageStr.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(BgImageStr);
		}
		if (BgSignImageStr.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(BgSignImageStr);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (InfoStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(InfoStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSignId);
		}
		if (BgImageStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BgImageStr);
		}
		if (BgSignImageStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BgSignImageStr);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (InfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBossChallengeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.ActorSignId != ActorSign.ActorSign_Unknow)
		{
			ActorSignId = _1.ActorSignId;
		}
		if (_1.BgImageStr.Length != 0)
		{
			BgImageStr = _1.BgImageStr;
		}
		if (_1.BgSignImageStr.Length != 0)
		{
			BgSignImageStr = _1.BgSignImageStr;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.InfoStrKey.Length != 0)
		{
			InfoStrKey = _1.InfoStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 32u:
				EntryId = _1.ReadInt32();
				break;
			case 40u:
				ActorSignId_ = (ActorSign)_1.ReadEnum();
				break;
			case 50u:
				BgImageStr = string.Intern(_1.ReadString());
				break;
			case 58u:
				BgSignImageStr = string.Intern(_1.ReadString());
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				InfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
