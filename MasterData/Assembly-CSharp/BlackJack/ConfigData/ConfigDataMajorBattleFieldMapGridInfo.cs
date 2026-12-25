using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldMapGridInfo : IMessage<ConfigDataMajorBattleFieldMapGridInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldMapGridInfo>, IDeepCloneable<ConfigDataMajorBattleFieldMapGridInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldMapGridInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldMapGridInfo>(() => new ConfigDataMajorBattleFieldMapGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int KindFieldNumber = 4;

	private MajorBattleFieldGridKind Kind_;

	public const int XFieldNumber = 5;

	private int X_;

	public const int YFieldNumber = 6;

	private int Y_;

	public const int InitialOwnerFieldNumber = 7;

	private MajorBattleFieldInitialOwner InitialOwner_;

	public const int BattleSceneIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_BattleSceneIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> BattleSceneIds_ = CommonFields.DefaultInts;

	public const int EffectIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldMapGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldMapGridInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldGridKind Kind
	{
		get
		{
			return Kind_;
		}
		set
		{
			Kind_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldInitialOwner InitialOwner
	{
		get
		{
			return InitialOwner_;
		}
		set
		{
			InitialOwner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleSceneIds => BattleSceneIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapGridInfo(ConfigDataMajorBattleFieldMapGridInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapId_ = p1.MapId_;
		Kind_ = p1.Kind_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		InitialOwner_ = p1.InitialOwner_;
		BattleSceneIds_ = p1.BattleSceneIds_.Clone();
		EffectIds_ = p1.EffectIds_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapGridInfo Clone()
	{
		return new ConfigDataMajorBattleFieldMapGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldMapGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldMapGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (Kind != p1.Kind)
		{
			return false;
		}
		if (X != p1.X)
		{
			return false;
		}
		if (Y != p1.Y)
		{
			return false;
		}
		if (InitialOwner != p1.InitialOwner)
		{
			return false;
		}
		if (!BattleSceneIds_.Equals(p1.BattleSceneIds_))
		{
			return false;
		}
		if (!EffectIds_.Equals(p1.EffectIds_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (Kind != MajorBattleFieldGridKind.MajorBattleFieldGridKind_Unknow)
		{
			num ^= Kind.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (InitialOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Unknow)
		{
			num ^= InitialOwner.GetHashCode();
		}
		num ^= BattleSceneIds_.GetHashCode();
		num ^= EffectIds_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (Kind != MajorBattleFieldGridKind.MajorBattleFieldGridKind_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Kind);
		}
		if (X != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(X);
		}
		if (Y != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Y);
		}
		if (InitialOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Unknow)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)InitialOwner);
		}
		BattleSceneIds_.WriteTo(p1, _repeated_BattleSceneIds_codec);
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (Kind != MajorBattleFieldGridKind.MajorBattleFieldGridKind_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Kind);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (InitialOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InitialOwner);
		}
		num += BattleSceneIds_.CalculateSize(_repeated_BattleSceneIds_codec);
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldMapGridInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (p1.Kind != MajorBattleFieldGridKind.MajorBattleFieldGridKind_Unknow)
		{
			Kind = p1.Kind;
		}
		if (p1.X != 0)
		{
			X = p1.X;
		}
		if (p1.Y != 0)
		{
			Y = p1.Y;
		}
		if (p1.InitialOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Unknow)
		{
			InitialOwner = p1.InitialOwner;
		}
		if (BattleSceneIds_ == CommonFields.DefaultInts)
		{
			BattleSceneIds_ = CommonFields.TempInts;
			BattleSceneIds_.Add(p1.BattleSceneIds_);
			if (BattleSceneIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleSceneIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleSceneIds_.Add(p1.BattleSceneIds_);
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(p1.EffectIds_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				MapId = p1.ReadInt32();
				break;
			case 32u:
				Kind_ = (MajorBattleFieldGridKind)p1.ReadEnum();
				break;
			case 40u:
				X = p1.ReadInt32();
				break;
			case 48u:
				Y = p1.ReadInt32();
				break;
			case 56u:
				InitialOwner_ = (MajorBattleFieldInitialOwner)p1.ReadEnum();
				break;
			case 64u:
			case 66u:
				if (BattleSceneIds_ == CommonFields.DefaultInts)
				{
					BattleSceneIds_ = CommonFields.TempInts;
					BattleSceneIds_.AddEntriesFrom(p1, _repeated_BattleSceneIds_codec);
					if (BattleSceneIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleSceneIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleSceneIds_.AddEntriesFrom(p1, _repeated_BattleSceneIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
