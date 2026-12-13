using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeCharacterDailyMissionInfo : IMessage<ConfigDataHomeCharacterDailyMissionInfo>, IMessage, IEquatable<ConfigDataHomeCharacterDailyMissionInfo>, IDeepCloneable<ConfigDataHomeCharacterDailyMissionInfo>
{
	private static readonly MessageParser<ConfigDataHomeCharacterDailyMissionInfo> _parser = new MessageParser<ConfigDataHomeCharacterDailyMissionInfo>(() => new ConfigDataHomeCharacterDailyMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsRepeatedFieldNumber = 3;

	private bool IsRepeated_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int ExpFieldNumber = 5;

	private int Exp_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeCharacterDailyMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeCharacterDailyMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsRepeated
	{
		get
		{
			return IsRepeated_;
		}
		set
		{
			IsRepeated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterDailyMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterDailyMissionInfo(ConfigDataHomeCharacterDailyMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsRepeated_ = _1.IsRepeated_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		Exp_ = _1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterDailyMissionInfo Clone()
	{
		return new ConfigDataHomeCharacterDailyMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeCharacterDailyMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharacterDailyMissionInfo _1)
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
		if (IsRepeated != _1.IsRepeated)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (Exp != _1.Exp)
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
		if (IsRepeated)
		{
			num ^= IsRepeated.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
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
		if (IsRepeated)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsRepeated);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		if (Exp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Exp);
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
		if (IsRepeated)
		{
			num += 2;
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeCharacterDailyMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsRepeated)
		{
			IsRepeated = _1.IsRepeated;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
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
				IsRepeated = _1.ReadBool();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
				Exp = _1.ReadInt32();
				break;
			}
		}
	}
}
