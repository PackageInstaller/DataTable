using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWuDaoCupEntryInfo : IMessage<ConfigDataWuDaoCupEntryInfo>, IMessage, IEquatable<ConfigDataWuDaoCupEntryInfo>, IDeepCloneable<ConfigDataWuDaoCupEntryInfo>
{
	private HashSet<int> m_sectIdSet;

	private HashSet<int> m_difficultySet;

	private static readonly MessageParser<ConfigDataWuDaoCupEntryInfo> _parser = new MessageParser<ConfigDataWuDaoCupEntryInfo>(() => new ConfigDataWuDaoCupEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int SectIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SectIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SectIds_ = CommonFields.DefaultInts;

	public const int ProsperityIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ProsperityIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ProsperityIds_ = CommonFields.DefaultInts;

	public const int DifficultiesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Difficulties_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Difficulties_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWuDaoCupEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWuDaoCupEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SectIds => SectIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ProsperityIds => ProsperityIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Difficulties => Difficulties_;

	public void BuildIndexes()
	{
		m_sectIdSet = new HashSet<int>(SectIds ?? new List<int>());
		m_difficultySet = new HashSet<int>(Difficulties ?? new List<int>());
	}

	public bool HasSect(int _1)
	{
		if (m_sectIdSet != null)
		{
			return m_sectIdSet.Contains(_1);
		}
		return false;
	}

	public bool HasDifficulty(int _1)
	{
		if (m_difficultySet != null)
		{
			return m_difficultySet.Contains(_1);
		}
		return false;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupEntryInfo(ConfigDataWuDaoCupEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		SectIds_ = _1.SectIds_.Clone();
		ProsperityIds_ = _1.ProsperityIds_.Clone();
		Difficulties_ = _1.Difficulties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupEntryInfo Clone()
	{
		return new ConfigDataWuDaoCupEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWuDaoCupEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupEntryInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (!SectIds_.Equals(_1.SectIds_))
		{
			return false;
		}
		if (!ProsperityIds_.Equals(_1.ProsperityIds_))
		{
			return false;
		}
		if (!Difficulties_.Equals(_1.Difficulties_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= SectIds_.GetHashCode();
		num ^= ProsperityIds_.GetHashCode();
		num ^= Difficulties_.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		SectIds_.WriteTo(_1, _repeated_SectIds_codec);
		ProsperityIds_.WriteTo(_1, _repeated_ProsperityIds_codec);
		Difficulties_.WriteTo(_1, _repeated_Difficulties_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += SectIds_.CalculateSize(_repeated_SectIds_codec);
		num += ProsperityIds_.CalculateSize(_repeated_ProsperityIds_codec);
		num += Difficulties_.CalculateSize(_repeated_Difficulties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWuDaoCupEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (SectIds_ == CommonFields.DefaultInts)
		{
			SectIds_ = CommonFields.TempInts;
			SectIds_.Add(_1.SectIds_);
			if (SectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SectIds_.Add(_1.SectIds_);
		}
		if (ProsperityIds_ == CommonFields.DefaultInts)
		{
			ProsperityIds_ = CommonFields.TempInts;
			ProsperityIds_.Add(_1.ProsperityIds_);
			if (ProsperityIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ProsperityIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ProsperityIds_.Add(_1.ProsperityIds_);
		}
		if (Difficulties_ == CommonFields.DefaultInts)
		{
			Difficulties_ = CommonFields.TempInts;
			Difficulties_.Add(_1.Difficulties_);
			if (Difficulties_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Difficulties_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Difficulties_.Add(_1.Difficulties_);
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SectIds_ == CommonFields.DefaultInts)
				{
					SectIds_ = CommonFields.TempInts;
					SectIds_.AddEntriesFrom(_1, _repeated_SectIds_codec);
					if (SectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SectIds_.AddEntriesFrom(_1, _repeated_SectIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ProsperityIds_ == CommonFields.DefaultInts)
				{
					ProsperityIds_ = CommonFields.TempInts;
					ProsperityIds_.AddEntriesFrom(_1, _repeated_ProsperityIds_codec);
					if (ProsperityIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ProsperityIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ProsperityIds_.AddEntriesFrom(_1, _repeated_ProsperityIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (Difficulties_ == CommonFields.DefaultInts)
				{
					Difficulties_ = CommonFields.TempInts;
					Difficulties_.AddEntriesFrom(_1, _repeated_Difficulties_codec);
					if (Difficulties_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Difficulties_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Difficulties_.AddEntriesFrom(_1, _repeated_Difficulties_codec);
				}
				break;
			}
		}
	}
}
