using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameActorInfo : IMessage<ConfigDataSimulationGameActorInfo>, IMessage, IEquatable<ConfigDataSimulationGameActorInfo>, IDeepCloneable<ConfigDataSimulationGameActorInfo>
{
	private static readonly MessageParser<ConfigDataSimulationGameActorInfo> _parser = new MessageParser<ConfigDataSimulationGameActorInfo>(() => new ConfigDataSimulationGameActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<SGUnLockCond> _repeated_UnlockConds_codec = FieldCodec.ForMessage(26u, SGUnLockCond.Parser);

	private RepeatedField<SGUnLockCond> UnlockConds_ = CommonFields.DefaultSGUnLockConds;

	public const int GenderFieldNumber = 4;

	private int Gender_;

	public const int TagsFieldNumber = 5;

	private static readonly FieldCodec<SimulationGameActorTagType> _repeated_Tags_codec = FieldCodec.ForEnum(42u, (SimulationGameActorTagType p1) => (int)p1, (int p1) => (SimulationGameActorTagType)p1);

	private RepeatedField<SimulationGameActorTagType> Tags_ = CommonFields.DefaultSimulationGameActorTagTypes;

	public const int BeginFieldNumber = 6;

	private bool Begin_;

	public const int CharIdFieldNumber = 7;

	private int CharId_;

	public const int CharvoiceFieldNumber = 8;

	private int Charvoice_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameActorInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SGUnLockCond> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int Gender
	{
		get
		{
			return Gender_;
		}
		set
		{
			Gender_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SimulationGameActorTagType> Tags => Tags_;

	[DebuggerNonUserCode]
	public bool Begin
	{
		get
		{
			return Begin_;
		}
		set
		{
			Begin_ = value;
		}
	}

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
	public int Charvoice
	{
		get
		{
			return Charvoice_;
		}
		set
		{
			Charvoice_ = value;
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo(ConfigDataSimulationGameActorInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		Gender_ = p1.Gender_;
		Tags_ = p1.Tags_.Clone();
		Begin_ = p1.Begin_;
		CharId_ = p1.CharId_;
		Charvoice_ = p1.Charvoice_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo Clone()
	{
		return new ConfigDataSimulationGameActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSimulationGameActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameActorInfo p1)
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
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (Gender != p1.Gender)
		{
			return false;
		}
		if (!Tags_.Equals(p1.Tags_))
		{
			return false;
		}
		if (Begin != p1.Begin)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Charvoice != p1.Charvoice)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (Gender != 0)
		{
			num ^= Gender.GetHashCode();
		}
		num ^= Tags_.GetHashCode();
		if (Begin)
		{
			num ^= Begin.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Charvoice != 0)
		{
			num ^= Charvoice.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (Gender != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Gender);
		}
		Tags_.WriteTo(p1, _repeated_Tags_codec);
		if (Begin)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(Begin);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CharId);
		}
		if (Charvoice != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Charvoice);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (Gender != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gender);
		}
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		if (Begin)
		{
			num += 2;
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Charvoice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Charvoice);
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
	public void MergeFrom(ConfigDataSimulationGameActorInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockConds_ = CommonFields.TempSGUnLockConds;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultSGUnLockConds;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.Gender != 0)
		{
			Gender = p1.Gender;
		}
		if (Tags_ == CommonFields.DefaultSimulationGameActorTagTypes)
		{
			Tags_ = CommonFields.TempSimulationGameActorTagTypes;
			Tags_.Add(p1.Tags_);
			if (Tags_.Count != 0)
			{
				CommonFields.TempSimulationGameActorTagTypes = new RepeatedField<SimulationGameActorTagType>();
			}
			else
			{
				Tags_ = CommonFields.DefaultSimulationGameActorTagTypes;
			}
		}
		else
		{
			Tags_.Add(p1.Tags_);
		}
		if (p1.Begin)
		{
			Begin = p1.Begin;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.Charvoice != 0)
		{
			Charvoice = p1.Charvoice;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
			case 26u:
				if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockConds_ = CommonFields.TempSGUnLockConds;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultSGUnLockConds;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				Gender = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (Tags_ == CommonFields.DefaultSimulationGameActorTagTypes)
				{
					Tags_ = CommonFields.TempSimulationGameActorTagTypes;
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
					if (Tags_.Count != 0)
					{
						CommonFields.TempSimulationGameActorTagTypes = new RepeatedField<SimulationGameActorTagType>();
					}
					else
					{
						Tags_ = CommonFields.DefaultSimulationGameActorTagTypes;
					}
				}
				else
				{
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
				}
				break;
			case 48u:
				Begin = p1.ReadBool();
				break;
			case 56u:
				CharId = p1.ReadInt32();
				break;
			case 64u:
				Charvoice = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
