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

	private static readonly FieldCodec<SimulationGameActorTagType> _repeated_Tags_codec = FieldCodec.ForEnum(42u, (SimulationGameActorTagType result) => (int)result, (int result) => (SimulationGameActorTagType)result);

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo(ConfigDataSimulationGameActorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		Gender_ = _1.Gender_;
		Tags_ = _1.Tags_.Clone();
		Begin_ = _1.Begin_;
		CharId_ = _1.CharId_;
		Charvoice_ = _1.Charvoice_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameActorInfo Clone()
	{
		return new ConfigDataSimulationGameActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameActorInfo _1)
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
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (Gender != _1.Gender)
		{
			return false;
		}
		if (!Tags_.Equals(_1.Tags_))
		{
			return false;
		}
		if (Begin != _1.Begin)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Charvoice != _1.Charvoice)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (Gender != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Gender);
		}
		Tags_.WriteTo(_1, _repeated_Tags_codec);
		if (Begin)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(Begin);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CharId);
		}
		if (Charvoice != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Charvoice);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
	public void MergeFrom(ConfigDataSimulationGameActorInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockConds_ = CommonFields.TempSGUnLockConds;
			UnlockConds_.Add(_1.UnlockConds_);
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
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.Gender != 0)
		{
			Gender = _1.Gender;
		}
		if (Tags_ == CommonFields.DefaultSimulationGameActorTagTypes)
		{
			Tags_ = CommonFields.TempSimulationGameActorTagTypes;
			Tags_.Add(_1.Tags_);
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
			Tags_.Add(_1.Tags_);
		}
		if (_1.Begin)
		{
			Begin = _1.Begin;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.Charvoice != 0)
		{
			Charvoice = _1.Charvoice;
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
				if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockConds_ = CommonFields.TempSGUnLockConds;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				Gender = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (Tags_ == CommonFields.DefaultSimulationGameActorTagTypes)
				{
					Tags_ = CommonFields.TempSimulationGameActorTagTypes;
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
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
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
				}
				break;
			case 48u:
				Begin = _1.ReadBool();
				break;
			case 56u:
				CharId = _1.ReadInt32();
				break;
			case 64u:
				Charvoice = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
