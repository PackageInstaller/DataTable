using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeBattleSceneInfo : IMessage<ConfigDataAbysslChallengeBattleSceneInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeBattleSceneInfo>, IDeepCloneable<ConfigDataAbysslChallengeBattleSceneInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeBattleSceneInfo> _parser = new MessageParser<ConfigDataAbysslChallengeBattleSceneInfo>(() => new ConfigDataAbysslChallengeBattleSceneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int MonsterSignActorFieldNumber = 4;

	private static readonly FieldCodec<ActorSign> _repeated_MonsterSignActor_codec = FieldCodec.ForEnum(34u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

	private RepeatedField<ActorSign> MonsterSignActor_ = CommonFields.DefaultActorSigns;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int MonsterPosFieldNumber = 6;

	private string MonsterPos_ = "";

	public const int EntryImagePathFieldNumber = 7;

	private string EntryImagePath_ = "";

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeBattleSceneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeBattleSceneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> MonsterSignActor => MonsterSignActor_;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MonsterPos
	{
		get
		{
			return MonsterPos_;
		}
		set
		{
			MonsterPos_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EntryImagePath
	{
		get
		{
			return EntryImagePath_;
		}
		set
		{
			EntryImagePath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataAbysslChallengeBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattleSceneInfo(ConfigDataAbysslChallengeBattleSceneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Desc_ = _1.Desc_;
		MonsterSignActor_ = _1.MonsterSignActor_.Clone();
		CharId_ = _1.CharId_;
		MonsterPos_ = _1.MonsterPos_;
		EntryImagePath_ = _1.EntryImagePath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattleSceneInfo Clone()
	{
		return new ConfigDataAbysslChallengeBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeBattleSceneInfo _1)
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
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (!MonsterSignActor_.Equals(_1.MonsterSignActor_))
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (MonsterPos != _1.MonsterPos)
		{
			return false;
		}
		if (EntryImagePath != _1.EntryImagePath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= MonsterSignActor_.GetHashCode();
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (MonsterPos.Length != 0)
		{
			num ^= MonsterPos.GetHashCode();
		}
		if (EntryImagePath.Length != 0)
		{
			num ^= EntryImagePath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Desc);
		}
		MonsterSignActor_.WriteTo(_1, _repeated_MonsterSignActor_codec);
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
		}
		if (MonsterPos.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MonsterPos);
		}
		if (EntryImagePath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(EntryImagePath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += MonsterSignActor_.CalculateSize(_repeated_MonsterSignActor_codec);
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (MonsterPos.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MonsterPos);
		}
		if (EntryImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EntryImagePath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeBattleSceneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
		{
			MonsterSignActor_ = CommonFields.TempActorSigns;
			MonsterSignActor_.Add(_1.MonsterSignActor_);
			if (MonsterSignActor_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				MonsterSignActor_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			MonsterSignActor_.Add(_1.MonsterSignActor_);
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.MonsterPos.Length != 0)
		{
			MonsterPos = _1.MonsterPos;
		}
		if (_1.EntryImagePath.Length != 0)
		{
			EntryImagePath = _1.EntryImagePath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
				{
					MonsterSignActor_ = CommonFields.TempActorSigns;
					MonsterSignActor_.AddEntriesFrom(_1, _repeated_MonsterSignActor_codec);
					if (MonsterSignActor_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						MonsterSignActor_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					MonsterSignActor_.AddEntriesFrom(_1, _repeated_MonsterSignActor_codec);
				}
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 50u:
				MonsterPos = string.Intern(_1.ReadString());
				break;
			case 58u:
				EntryImagePath = string.Intern(_1.ReadString());
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
