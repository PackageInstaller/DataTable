using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbyssReappearContent : IMessage<ConfigDataAbyssReappearContent>, IMessage, IEquatable<ConfigDataAbyssReappearContent>, IDeepCloneable<ConfigDataAbyssReappearContent>
{
	public static Dictionary<int, ConfigDataAbyssReappearContent> ActivityId2ContentDict = new Dictionary<int, ConfigDataAbyssReappearContent>();

	private static readonly MessageParser<ConfigDataAbyssReappearContent> _parser = new MessageParser<ConfigDataAbyssReappearContent>(() => new ConfigDataAbyssReappearContent());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int LevelIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LevelIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LevelIdList_ = CommonFields.DefaultInts;

	public const int UpCharacterInfoIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UpCharacterInfoIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UpCharacterInfoIdList_ = CommonFields.DefaultInts;

	public const int BossIdFieldNumber = 6;

	private int BossId_;

	public const int DamageEvaluateInfoListFieldNumber = 7;

	private static readonly FieldCodec<DamageStage> _repeated_DamageEvaluateInfoList_codec = FieldCodec.ForMessage(58u, DamageStage.Parser);

	private RepeatedField<DamageStage> DamageEvaluateInfoList_ = CommonFields.DefaultDamageStages;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbyssReappearContent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbyssReappearContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelIdList => LevelIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UpCharacterInfoIdList => UpCharacterInfoIdList_;

	[DebuggerNonUserCode]
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DamageStage> DamageEvaluateInfoList => DamageEvaluateInfoList_;

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearContent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearContent(ConfigDataAbyssReappearContent _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		LevelIdList_ = _1.LevelIdList_.Clone();
		UpCharacterInfoIdList_ = _1.UpCharacterInfoIdList_.Clone();
		BossId_ = _1.BossId_;
		DamageEvaluateInfoList_ = _1.DamageEvaluateInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearContent Clone()
	{
		return new ConfigDataAbyssReappearContent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbyssReappearContent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbyssReappearContent _1)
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
		if (!LevelIdList_.Equals(_1.LevelIdList_))
		{
			return false;
		}
		if (!UpCharacterInfoIdList_.Equals(_1.UpCharacterInfoIdList_))
		{
			return false;
		}
		if (BossId != _1.BossId)
		{
			return false;
		}
		if (!DamageEvaluateInfoList_.Equals(_1.DamageEvaluateInfoList_))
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
		num ^= LevelIdList_.GetHashCode();
		num ^= UpCharacterInfoIdList_.GetHashCode();
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		num ^= DamageEvaluateInfoList_.GetHashCode();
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
		LevelIdList_.WriteTo(_1, _repeated_LevelIdList_codec);
		UpCharacterInfoIdList_.WriteTo(_1, _repeated_UpCharacterInfoIdList_codec);
		if (BossId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BossId);
		}
		DamageEvaluateInfoList_.WriteTo(_1, _repeated_DamageEvaluateInfoList_codec);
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
		num += LevelIdList_.CalculateSize(_repeated_LevelIdList_codec);
		num += UpCharacterInfoIdList_.CalculateSize(_repeated_UpCharacterInfoIdList_codec);
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		num += DamageEvaluateInfoList_.CalculateSize(_repeated_DamageEvaluateInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbyssReappearContent _1)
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
		if (LevelIdList_ == CommonFields.DefaultInts)
		{
			LevelIdList_ = CommonFields.TempInts;
			LevelIdList_.Add(_1.LevelIdList_);
			if (LevelIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIdList_.Add(_1.LevelIdList_);
		}
		if (UpCharacterInfoIdList_ == CommonFields.DefaultInts)
		{
			UpCharacterInfoIdList_ = CommonFields.TempInts;
			UpCharacterInfoIdList_.Add(_1.UpCharacterInfoIdList_);
			if (UpCharacterInfoIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UpCharacterInfoIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UpCharacterInfoIdList_.Add(_1.UpCharacterInfoIdList_);
		}
		if (_1.BossId != 0)
		{
			BossId = _1.BossId;
		}
		if (DamageEvaluateInfoList_ == CommonFields.DefaultDamageStages)
		{
			DamageEvaluateInfoList_ = CommonFields.TempDamageStages;
			DamageEvaluateInfoList_.Add(_1.DamageEvaluateInfoList_);
			if (DamageEvaluateInfoList_.Count != 0)
			{
				CommonFields.TempDamageStages = new RepeatedField<DamageStage>();
			}
			else
			{
				DamageEvaluateInfoList_ = CommonFields.DefaultDamageStages;
			}
		}
		else
		{
			DamageEvaluateInfoList_.Add(_1.DamageEvaluateInfoList_);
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
				if (LevelIdList_ == CommonFields.DefaultInts)
				{
					LevelIdList_ = CommonFields.TempInts;
					LevelIdList_.AddEntriesFrom(_1, _repeated_LevelIdList_codec);
					if (LevelIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIdList_.AddEntriesFrom(_1, _repeated_LevelIdList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (UpCharacterInfoIdList_ == CommonFields.DefaultInts)
				{
					UpCharacterInfoIdList_ = CommonFields.TempInts;
					UpCharacterInfoIdList_.AddEntriesFrom(_1, _repeated_UpCharacterInfoIdList_codec);
					if (UpCharacterInfoIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UpCharacterInfoIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UpCharacterInfoIdList_.AddEntriesFrom(_1, _repeated_UpCharacterInfoIdList_codec);
				}
				break;
			case 48u:
				BossId = _1.ReadInt32();
				break;
			case 58u:
				if (DamageEvaluateInfoList_ == CommonFields.DefaultDamageStages)
				{
					DamageEvaluateInfoList_ = CommonFields.TempDamageStages;
					DamageEvaluateInfoList_.AddEntriesFrom(_1, _repeated_DamageEvaluateInfoList_codec);
					if (DamageEvaluateInfoList_.Count != 0)
					{
						CommonFields.TempDamageStages = new RepeatedField<DamageStage>();
					}
					else
					{
						DamageEvaluateInfoList_ = CommonFields.DefaultDamageStages;
					}
				}
				else
				{
					DamageEvaluateInfoList_.AddEntriesFrom(_1, _repeated_DamageEvaluateInfoList_codec);
				}
				break;
			}
		}
	}
}
