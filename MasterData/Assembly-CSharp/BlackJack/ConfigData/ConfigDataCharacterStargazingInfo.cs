using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterStargazingInfo : IMessage<ConfigDataCharacterStargazingInfo>, IMessage, IEquatable<ConfigDataCharacterStargazingInfo>, IDeepCloneable<ConfigDataCharacterStargazingInfo>
{
	private static readonly MessageParser<ConfigDataCharacterStargazingInfo> _parser = new MessageParser<ConfigDataCharacterStargazingInfo>(() => new ConfigDataCharacterStargazingInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StepKeyFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_StepKey_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> StepKey_ = CommonFields.DefaultInts;

	public const int StarStepKeyFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_StarStepKey_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> StarStepKey_ = CommonFields.DefaultInts;

	public const int StarStepTemplateIdFieldNumber = 5;

	private int StarStepTemplateId_;

	public const int StarStepTemplateFuncFieldNumber = 6;

	private int StarStepTemplateFunc_;

	public const int ReplaceStarStepRuleFieldNumber = 7;

	private static readonly FieldCodec<ReplaceStarStepRuleInfo> _repeated_ReplaceStarStepRule_codec = FieldCodec.ForMessage(58u, ReplaceStarStepRuleInfo.Parser);

	private RepeatedField<ReplaceStarStepRuleInfo> ReplaceStarStepRule_ = CommonFields.DefaultReplaceStarStepRuleInfos;

	public List<ConfigDataStarStepTemplateInfo> StarLevelTemplateInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterStargazingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterStargazingInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> StepKey => StepKey_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarStepKey => StarStepKey_;

	[DebuggerNonUserCode]
	public int StarStepTemplateId
	{
		get
		{
			return StarStepTemplateId_;
		}
		set
		{
			StarStepTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarStepTemplateFunc
	{
		get
		{
			return StarStepTemplateFunc_;
		}
		set
		{
			StarStepTemplateFunc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ReplaceStarStepRuleInfo> ReplaceStarStepRule => ReplaceStarStepRule_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingInfo(ConfigDataCharacterStargazingInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StepKey_ = _1.StepKey_.Clone();
		StarStepKey_ = _1.StarStepKey_.Clone();
		StarStepTemplateId_ = _1.StarStepTemplateId_;
		StarStepTemplateFunc_ = _1.StarStepTemplateFunc_;
		ReplaceStarStepRule_ = _1.ReplaceStarStepRule_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingInfo Clone()
	{
		return new ConfigDataCharacterStargazingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterStargazingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingInfo _1)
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
		if (!StepKey_.Equals(_1.StepKey_))
		{
			return false;
		}
		if (!StarStepKey_.Equals(_1.StarStepKey_))
		{
			return false;
		}
		if (StarStepTemplateId != _1.StarStepTemplateId)
		{
			return false;
		}
		if (StarStepTemplateFunc != _1.StarStepTemplateFunc)
		{
			return false;
		}
		if (!ReplaceStarStepRule_.Equals(_1.ReplaceStarStepRule_))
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
		num ^= StepKey_.GetHashCode();
		num ^= StarStepKey_.GetHashCode();
		if (StarStepTemplateId != 0)
		{
			num ^= StarStepTemplateId.GetHashCode();
		}
		if (StarStepTemplateFunc != 0)
		{
			num ^= StarStepTemplateFunc.GetHashCode();
		}
		num ^= ReplaceStarStepRule_.GetHashCode();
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
		StepKey_.WriteTo(_1, _repeated_StepKey_codec);
		StarStepKey_.WriteTo(_1, _repeated_StarStepKey_codec);
		if (StarStepTemplateId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StarStepTemplateId);
		}
		if (StarStepTemplateFunc != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StarStepTemplateFunc);
		}
		ReplaceStarStepRule_.WriteTo(_1, _repeated_ReplaceStarStepRule_codec);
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
		num += StepKey_.CalculateSize(_repeated_StepKey_codec);
		num += StarStepKey_.CalculateSize(_repeated_StarStepKey_codec);
		if (StarStepTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarStepTemplateId);
		}
		if (StarStepTemplateFunc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarStepTemplateFunc);
		}
		num += ReplaceStarStepRule_.CalculateSize(_repeated_ReplaceStarStepRule_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterStargazingInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (StepKey_ == CommonFields.DefaultInts)
		{
			StepKey_ = CommonFields.TempInts;
			StepKey_.Add(_1.StepKey_);
			if (StepKey_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StepKey_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StepKey_.Add(_1.StepKey_);
		}
		if (StarStepKey_ == CommonFields.DefaultInts)
		{
			StarStepKey_ = CommonFields.TempInts;
			StarStepKey_.Add(_1.StarStepKey_);
			if (StarStepKey_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarStepKey_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarStepKey_.Add(_1.StarStepKey_);
		}
		if (_1.StarStepTemplateId != 0)
		{
			StarStepTemplateId = _1.StarStepTemplateId;
		}
		if (_1.StarStepTemplateFunc != 0)
		{
			StarStepTemplateFunc = _1.StarStepTemplateFunc;
		}
		if (ReplaceStarStepRule_ == CommonFields.DefaultReplaceStarStepRuleInfos)
		{
			ReplaceStarStepRule_ = CommonFields.TempReplaceStarStepRuleInfos;
			ReplaceStarStepRule_.Add(_1.ReplaceStarStepRule_);
			if (ReplaceStarStepRule_.Count != 0)
			{
				CommonFields.TempReplaceStarStepRuleInfos = new RepeatedField<ReplaceStarStepRuleInfo>();
			}
			else
			{
				ReplaceStarStepRule_ = CommonFields.DefaultReplaceStarStepRuleInfos;
			}
		}
		else
		{
			ReplaceStarStepRule_.Add(_1.ReplaceStarStepRule_);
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
				if (StepKey_ == CommonFields.DefaultInts)
				{
					StepKey_ = CommonFields.TempInts;
					StepKey_.AddEntriesFrom(_1, _repeated_StepKey_codec);
					if (StepKey_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StepKey_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StepKey_.AddEntriesFrom(_1, _repeated_StepKey_codec);
				}
				break;
			case 32u:
			case 34u:
				if (StarStepKey_ == CommonFields.DefaultInts)
				{
					StarStepKey_ = CommonFields.TempInts;
					StarStepKey_.AddEntriesFrom(_1, _repeated_StarStepKey_codec);
					if (StarStepKey_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarStepKey_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarStepKey_.AddEntriesFrom(_1, _repeated_StarStepKey_codec);
				}
				break;
			case 40u:
				StarStepTemplateId = _1.ReadInt32();
				break;
			case 48u:
				StarStepTemplateFunc = _1.ReadInt32();
				break;
			case 58u:
				if (ReplaceStarStepRule_ == CommonFields.DefaultReplaceStarStepRuleInfos)
				{
					ReplaceStarStepRule_ = CommonFields.TempReplaceStarStepRuleInfos;
					ReplaceStarStepRule_.AddEntriesFrom(_1, _repeated_ReplaceStarStepRule_codec);
					if (ReplaceStarStepRule_.Count != 0)
					{
						CommonFields.TempReplaceStarStepRuleInfos = new RepeatedField<ReplaceStarStepRuleInfo>();
					}
					else
					{
						ReplaceStarStepRule_ = CommonFields.DefaultReplaceStarStepRuleInfos;
					}
				}
				else
				{
					ReplaceStarStepRule_.AddEntriesFrom(_1, _repeated_ReplaceStarStepRule_codec);
				}
				break;
			}
		}
	}
}
