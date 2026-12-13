using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenMonsterRefinerNPCInfo : IMessage<ConfigDataSouShenMonsterRefinerNPCInfo>, IMessage, IEquatable<ConfigDataSouShenMonsterRefinerNPCInfo>, IDeepCloneable<ConfigDataSouShenMonsterRefinerNPCInfo>
{
	private static readonly MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo> _parser = new MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo>(() => new ConfigDataSouShenMonsterRefinerNPCInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MonsterRefinerFieldNumber = 3;

	private int MonsterRefiner_;

	public const int NPCCardGroupIdFieldNumber = 4;

	private int NPCCardGroupId_;

	public const int NpcCardActionIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NpcCardActionIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> NpcCardActionIdList_ = CommonFields.DefaultInts;

	public const int ActorAiFieldNumber = 6;

	private int ActorAi_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 8;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenMonsterRefinerNPCInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MonsterRefiner
	{
		get
		{
			return MonsterRefiner_;
		}
		set
		{
			MonsterRefiner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NPCCardGroupId
	{
		get
		{
			return NPCCardGroupId_;
		}
		set
		{
			NPCCardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NpcCardActionIdList => NpcCardActionIdList_;

	[DebuggerNonUserCode]
	public int ActorAi
	{
		get
		{
			return ActorAi_;
		}
		set
		{
			ActorAi_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo(ConfigDataSouShenMonsterRefinerNPCInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MonsterRefiner_ = _1.MonsterRefiner_;
		NPCCardGroupId_ = _1.NPCCardGroupId_;
		NpcCardActionIdList_ = _1.NpcCardActionIdList_.Clone();
		ActorAi_ = _1.ActorAi_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo Clone()
	{
		return new ConfigDataSouShenMonsterRefinerNPCInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenMonsterRefinerNPCInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMonsterRefinerNPCInfo _1)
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
		if (MonsterRefiner != _1.MonsterRefiner)
		{
			return false;
		}
		if (NPCCardGroupId != _1.NPCCardGroupId)
		{
			return false;
		}
		if (!NpcCardActionIdList_.Equals(_1.NpcCardActionIdList_))
		{
			return false;
		}
		if (ActorAi != _1.ActorAi)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (MonsterRefiner != 0)
		{
			num ^= MonsterRefiner.GetHashCode();
		}
		if (NPCCardGroupId != 0)
		{
			num ^= NPCCardGroupId.GetHashCode();
		}
		num ^= NpcCardActionIdList_.GetHashCode();
		if (ActorAi != 0)
		{
			num ^= ActorAi.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (MonsterRefiner != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MonsterRefiner);
		}
		if (NPCCardGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NPCCardGroupId);
		}
		NpcCardActionIdList_.WriteTo(_1, _repeated_NpcCardActionIdList_codec);
		if (ActorAi != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ActorAi);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescriptionStrKey);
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
		if (MonsterRefiner != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefiner);
		}
		if (NPCCardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCCardGroupId);
		}
		num += NpcCardActionIdList_.CalculateSize(_repeated_NpcCardActionIdList_codec);
		if (ActorAi != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorAi);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenMonsterRefinerNPCInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MonsterRefiner != 0)
		{
			MonsterRefiner = _1.MonsterRefiner;
		}
		if (_1.NPCCardGroupId != 0)
		{
			NPCCardGroupId = _1.NPCCardGroupId;
		}
		if (NpcCardActionIdList_ == CommonFields.DefaultInts)
		{
			NpcCardActionIdList_ = CommonFields.TempInts;
			NpcCardActionIdList_.Add(_1.NpcCardActionIdList_);
			if (NpcCardActionIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NpcCardActionIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NpcCardActionIdList_.Add(_1.NpcCardActionIdList_);
		}
		if (_1.ActorAi != 0)
		{
			ActorAi = _1.ActorAi;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				MonsterRefiner = _1.ReadInt32();
				break;
			case 32u:
				NPCCardGroupId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (NpcCardActionIdList_ == CommonFields.DefaultInts)
				{
					NpcCardActionIdList_ = CommonFields.TempInts;
					NpcCardActionIdList_.AddEntriesFrom(_1, _repeated_NpcCardActionIdList_codec);
					if (NpcCardActionIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NpcCardActionIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NpcCardActionIdList_.AddEntriesFrom(_1, _repeated_NpcCardActionIdList_codec);
				}
				break;
			case 48u:
				ActorAi = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
