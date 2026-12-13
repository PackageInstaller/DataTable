using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampDiaryMemory : IMessage<ConfigDataCampDiaryMemory>, IMessage, IEquatable<ConfigDataCampDiaryMemory>, IDeepCloneable<ConfigDataCampDiaryMemory>
{
	private static readonly MessageParser<ConfigDataCampDiaryMemory> _parser = new MessageParser<ConfigDataCampDiaryMemory>(() => new ConfigDataCampDiaryMemory());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MainRoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MainRoleIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MainRoleIds_ = CommonFields.DefaultInts;

	public const int HeroIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_HeroIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> HeroIds_ = CommonFields.DefaultInts;

	public const int ScenarioIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ScenarioIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ScenarioIds_ = CommonFields.DefaultInts;

	public const int PassengerIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PassengerIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PassengerIds_ = CommonFields.DefaultInts;

	public const int memoryIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_memoryIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> memoryIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampDiaryMemory> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampDiaryMemoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MainRoleIds => MainRoleIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HeroIds => HeroIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ScenarioIds => ScenarioIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassengerIds => PassengerIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> memoryIds => memoryIds_;

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryMemory()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryMemory(ConfigDataCampDiaryMemory _1)
		: this()
	{
		ID_ = _1.ID_;
		MainRoleIds_ = _1.MainRoleIds_.Clone();
		HeroIds_ = _1.HeroIds_.Clone();
		ScenarioIds_ = _1.ScenarioIds_.Clone();
		PassengerIds_ = _1.PassengerIds_.Clone();
		memoryIds_ = _1.memoryIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryMemory Clone()
	{
		return new ConfigDataCampDiaryMemory(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampDiaryMemory);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampDiaryMemory _1)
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
		if (!MainRoleIds_.Equals(_1.MainRoleIds_))
		{
			return false;
		}
		if (!HeroIds_.Equals(_1.HeroIds_))
		{
			return false;
		}
		if (!ScenarioIds_.Equals(_1.ScenarioIds_))
		{
			return false;
		}
		if (!PassengerIds_.Equals(_1.PassengerIds_))
		{
			return false;
		}
		if (!memoryIds_.Equals(_1.memoryIds_))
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
		num ^= MainRoleIds_.GetHashCode();
		num ^= HeroIds_.GetHashCode();
		num ^= ScenarioIds_.GetHashCode();
		num ^= PassengerIds_.GetHashCode();
		num ^= memoryIds_.GetHashCode();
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
		MainRoleIds_.WriteTo(_1, _repeated_MainRoleIds_codec);
		HeroIds_.WriteTo(_1, _repeated_HeroIds_codec);
		ScenarioIds_.WriteTo(_1, _repeated_ScenarioIds_codec);
		PassengerIds_.WriteTo(_1, _repeated_PassengerIds_codec);
		memoryIds_.WriteTo(_1, _repeated_memoryIds_codec);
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
		num += MainRoleIds_.CalculateSize(_repeated_MainRoleIds_codec);
		num += HeroIds_.CalculateSize(_repeated_HeroIds_codec);
		num += ScenarioIds_.CalculateSize(_repeated_ScenarioIds_codec);
		num += PassengerIds_.CalculateSize(_repeated_PassengerIds_codec);
		num += memoryIds_.CalculateSize(_repeated_memoryIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampDiaryMemory _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MainRoleIds_ == CommonFields.DefaultInts)
		{
			MainRoleIds_ = CommonFields.TempInts;
			MainRoleIds_.Add(_1.MainRoleIds_);
			if (MainRoleIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MainRoleIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MainRoleIds_.Add(_1.MainRoleIds_);
		}
		if (HeroIds_ == CommonFields.DefaultInts)
		{
			HeroIds_ = CommonFields.TempInts;
			HeroIds_.Add(_1.HeroIds_);
			if (HeroIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HeroIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HeroIds_.Add(_1.HeroIds_);
		}
		if (ScenarioIds_ == CommonFields.DefaultInts)
		{
			ScenarioIds_ = CommonFields.TempInts;
			ScenarioIds_.Add(_1.ScenarioIds_);
			if (ScenarioIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScenarioIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScenarioIds_.Add(_1.ScenarioIds_);
		}
		if (PassengerIds_ == CommonFields.DefaultInts)
		{
			PassengerIds_ = CommonFields.TempInts;
			PassengerIds_.Add(_1.PassengerIds_);
			if (PassengerIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PassengerIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PassengerIds_.Add(_1.PassengerIds_);
		}
		if (memoryIds_ == CommonFields.DefaultInts)
		{
			memoryIds_ = CommonFields.TempInts;
			memoryIds_.Add(_1.memoryIds_);
			if (memoryIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				memoryIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			memoryIds_.Add(_1.memoryIds_);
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
				if (MainRoleIds_ == CommonFields.DefaultInts)
				{
					MainRoleIds_ = CommonFields.TempInts;
					MainRoleIds_.AddEntriesFrom(_1, _repeated_MainRoleIds_codec);
					if (MainRoleIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MainRoleIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MainRoleIds_.AddEntriesFrom(_1, _repeated_MainRoleIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (HeroIds_ == CommonFields.DefaultInts)
				{
					HeroIds_ = CommonFields.TempInts;
					HeroIds_.AddEntriesFrom(_1, _repeated_HeroIds_codec);
					if (HeroIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HeroIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HeroIds_.AddEntriesFrom(_1, _repeated_HeroIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ScenarioIds_ == CommonFields.DefaultInts)
				{
					ScenarioIds_ = CommonFields.TempInts;
					ScenarioIds_.AddEntriesFrom(_1, _repeated_ScenarioIds_codec);
					if (ScenarioIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScenarioIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScenarioIds_.AddEntriesFrom(_1, _repeated_ScenarioIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (PassengerIds_ == CommonFields.DefaultInts)
				{
					PassengerIds_ = CommonFields.TempInts;
					PassengerIds_.AddEntriesFrom(_1, _repeated_PassengerIds_codec);
					if (PassengerIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PassengerIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PassengerIds_.AddEntriesFrom(_1, _repeated_PassengerIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (memoryIds_ == CommonFields.DefaultInts)
				{
					memoryIds_ = CommonFields.TempInts;
					memoryIds_.AddEntriesFrom(_1, _repeated_memoryIds_codec);
					if (memoryIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						memoryIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					memoryIds_.AddEntriesFrom(_1, _repeated_memoryIds_codec);
				}
				break;
			}
		}
	}
}
