using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildTalentTree : IMessage<ConfigDataGuildTalentTree>, IMessage, IEquatable<ConfigDataGuildTalentTree>, IDeepCloneable<ConfigDataGuildTalentTree>
{
	private static readonly MessageParser<ConfigDataGuildTalentTree> _parser = new MessageParser<ConfigDataGuildTalentTree>(() => new ConfigDataGuildTalentTree());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int NodeLocationFieldNumber = 4;

	private int NodeLocation_;

	public const int PrerequestsFieldNumber = 5;

	private static readonly FieldCodec<Prerequest> _repeated_Prerequests_codec = FieldCodec.ForMessage(42u, Prerequest.Parser);

	private RepeatedField<Prerequest> Prerequests_ = CommonFields.DefaultPrerequests;

	public const int LevelExpFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_LevelExp_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> LevelExp_ = CommonFields.DefaultInts;

	public const int EffectIDFieldNumber = 7;

	private GuildTalentTreeEffectType EffectID_;

	public const int EffectValueFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EffectValue_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> EffectValue_ = CommonFields.DefaultInts;

	public const int InfoFieldNumber = 9;

	private string Info_ = "";

	public const int IconPathFieldNumber = 10;

	private string IconPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildTalentTree> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildTalentTreeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NodeLocation
	{
		get
		{
			return NodeLocation_;
		}
		set
		{
			NodeLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Prerequest> Prerequests => Prerequests_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelExp => LevelExp_;

	[DebuggerNonUserCode]
	public GuildTalentTreeEffectType EffectID
	{
		get
		{
			return EffectID_;
		}
		set
		{
			EffectID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectValue => EffectValue_;

	[DebuggerNonUserCode]
	public string Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IconPath
	{
		get
		{
			return IconPath_;
		}
		set
		{
			IconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildTalentTree()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildTalentTree(ConfigDataGuildTalentTree _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		NodeLocation_ = _1.NodeLocation_;
		Prerequests_ = _1.Prerequests_.Clone();
		LevelExp_ = _1.LevelExp_.Clone();
		EffectID_ = _1.EffectID_;
		EffectValue_ = _1.EffectValue_.Clone();
		Info_ = _1.Info_;
		IconPath_ = _1.IconPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildTalentTree Clone()
	{
		return new ConfigDataGuildTalentTree(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildTalentTree);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildTalentTree _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (NodeLocation != _1.NodeLocation)
		{
			return false;
		}
		if (!Prerequests_.Equals(_1.Prerequests_))
		{
			return false;
		}
		if (!LevelExp_.Equals(_1.LevelExp_))
		{
			return false;
		}
		if (EffectID != _1.EffectID)
		{
			return false;
		}
		if (!EffectValue_.Equals(_1.EffectValue_))
		{
			return false;
		}
		if (Info != _1.Info)
		{
			return false;
		}
		if (IconPath != _1.IconPath)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (NodeLocation != 0)
		{
			num ^= NodeLocation.GetHashCode();
		}
		num ^= Prerequests_.GetHashCode();
		num ^= LevelExp_.GetHashCode();
		if (EffectID != GuildTalentTreeEffectType.GuildTalentTreeEffectType_Unknow)
		{
			num ^= EffectID.GetHashCode();
		}
		num ^= EffectValue_.GetHashCode();
		if (Info.Length != 0)
		{
			num ^= Info.GetHashCode();
		}
		if (IconPath.Length != 0)
		{
			num ^= IconPath.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (NodeLocation != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NodeLocation);
		}
		Prerequests_.WriteTo(_1, _repeated_Prerequests_codec);
		LevelExp_.WriteTo(_1, _repeated_LevelExp_codec);
		if (EffectID != GuildTalentTreeEffectType.GuildTalentTreeEffectType_Unknow)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)EffectID);
		}
		EffectValue_.WriteTo(_1, _repeated_EffectValue_codec);
		if (Info.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Info);
		}
		if (IconPath.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(IconPath);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (NodeLocation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeLocation);
		}
		num += Prerequests_.CalculateSize(_repeated_Prerequests_codec);
		num += LevelExp_.CalculateSize(_repeated_LevelExp_codec);
		if (EffectID != GuildTalentTreeEffectType.GuildTalentTreeEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectID);
		}
		num += EffectValue_.CalculateSize(_repeated_EffectValue_codec);
		if (Info.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Info);
		}
		if (IconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildTalentTree _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.NodeLocation != 0)
		{
			NodeLocation = _1.NodeLocation;
		}
		if (Prerequests_ == CommonFields.DefaultPrerequests)
		{
			Prerequests_ = CommonFields.TempPrerequests;
			Prerequests_.Add(_1.Prerequests_);
			if (Prerequests_.Count != 0)
			{
				CommonFields.TempPrerequests = new RepeatedField<Prerequest>();
			}
			else
			{
				Prerequests_ = CommonFields.DefaultPrerequests;
			}
		}
		else
		{
			Prerequests_.Add(_1.Prerequests_);
		}
		if (LevelExp_ == CommonFields.DefaultInts)
		{
			LevelExp_ = CommonFields.TempInts;
			LevelExp_.Add(_1.LevelExp_);
			if (LevelExp_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelExp_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelExp_.Add(_1.LevelExp_);
		}
		if (_1.EffectID != GuildTalentTreeEffectType.GuildTalentTreeEffectType_Unknow)
		{
			EffectID = _1.EffectID;
		}
		if (EffectValue_ == CommonFields.DefaultInts)
		{
			EffectValue_ = CommonFields.TempInts;
			EffectValue_.Add(_1.EffectValue_);
			if (EffectValue_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectValue_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectValue_.Add(_1.EffectValue_);
		}
		if (_1.Info.Length != 0)
		{
			Info = _1.Info;
		}
		if (_1.IconPath.Length != 0)
		{
			IconPath = _1.IconPath;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				NodeLocation = _1.ReadInt32();
				break;
			case 42u:
				if (Prerequests_ == CommonFields.DefaultPrerequests)
				{
					Prerequests_ = CommonFields.TempPrerequests;
					Prerequests_.AddEntriesFrom(_1, _repeated_Prerequests_codec);
					if (Prerequests_.Count != 0)
					{
						CommonFields.TempPrerequests = new RepeatedField<Prerequest>();
					}
					else
					{
						Prerequests_ = CommonFields.DefaultPrerequests;
					}
				}
				else
				{
					Prerequests_.AddEntriesFrom(_1, _repeated_Prerequests_codec);
				}
				break;
			case 48u:
			case 50u:
				if (LevelExp_ == CommonFields.DefaultInts)
				{
					LevelExp_ = CommonFields.TempInts;
					LevelExp_.AddEntriesFrom(_1, _repeated_LevelExp_codec);
					if (LevelExp_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelExp_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelExp_.AddEntriesFrom(_1, _repeated_LevelExp_codec);
				}
				break;
			case 56u:
				EffectID_ = (GuildTalentTreeEffectType)_1.ReadEnum();
				break;
			case 64u:
			case 66u:
				if (EffectValue_ == CommonFields.DefaultInts)
				{
					EffectValue_ = CommonFields.TempInts;
					EffectValue_.AddEntriesFrom(_1, _repeated_EffectValue_codec);
					if (EffectValue_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectValue_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectValue_.AddEntriesFrom(_1, _repeated_EffectValue_codec);
				}
				break;
			case 74u:
				Info = string.Intern(_1.ReadString());
				break;
			case 82u:
				IconPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
