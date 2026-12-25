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
	public ConfigDataCharacterStargazingInfo(ConfigDataCharacterStargazingInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StepKey_ = p1.StepKey_.Clone();
		StarStepKey_ = p1.StarStepKey_.Clone();
		StarStepTemplateId_ = p1.StarStepTemplateId_;
		StarStepTemplateFunc_ = p1.StarStepTemplateFunc_;
		ReplaceStarStepRule_ = p1.ReplaceStarStepRule_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingInfo Clone()
	{
		return new ConfigDataCharacterStargazingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterStargazingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingInfo p1)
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
		if (!StepKey_.Equals(p1.StepKey_))
		{
			return false;
		}
		if (!StarStepKey_.Equals(p1.StarStepKey_))
		{
			return false;
		}
		if (StarStepTemplateId != p1.StarStepTemplateId)
		{
			return false;
		}
		if (StarStepTemplateFunc != p1.StarStepTemplateFunc)
		{
			return false;
		}
		if (!ReplaceStarStepRule_.Equals(p1.ReplaceStarStepRule_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		StepKey_.WriteTo(p1, _repeated_StepKey_codec);
		StarStepKey_.WriteTo(p1, _repeated_StarStepKey_codec);
		if (StarStepTemplateId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StarStepTemplateId);
		}
		if (StarStepTemplateFunc != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StarStepTemplateFunc);
		}
		ReplaceStarStepRule_.WriteTo(p1, _repeated_ReplaceStarStepRule_codec);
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
	public void MergeFrom(ConfigDataCharacterStargazingInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (StepKey_ == CommonFields.DefaultInts)
		{
			StepKey_ = CommonFields.TempInts;
			StepKey_.Add(p1.StepKey_);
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
			StepKey_.Add(p1.StepKey_);
		}
		if (StarStepKey_ == CommonFields.DefaultInts)
		{
			StarStepKey_ = CommonFields.TempInts;
			StarStepKey_.Add(p1.StarStepKey_);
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
			StarStepKey_.Add(p1.StarStepKey_);
		}
		if (p1.StarStepTemplateId != 0)
		{
			StarStepTemplateId = p1.StarStepTemplateId;
		}
		if (p1.StarStepTemplateFunc != 0)
		{
			StarStepTemplateFunc = p1.StarStepTemplateFunc;
		}
		if (ReplaceStarStepRule_ == CommonFields.DefaultReplaceStarStepRuleInfos)
		{
			ReplaceStarStepRule_ = CommonFields.TempReplaceStarStepRuleInfos;
			ReplaceStarStepRule_.Add(p1.ReplaceStarStepRule_);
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
			ReplaceStarStepRule_.Add(p1.ReplaceStarStepRule_);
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
			case 26u:
				if (StepKey_ == CommonFields.DefaultInts)
				{
					StepKey_ = CommonFields.TempInts;
					StepKey_.AddEntriesFrom(p1, _repeated_StepKey_codec);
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
					StepKey_.AddEntriesFrom(p1, _repeated_StepKey_codec);
				}
				break;
			case 32u:
			case 34u:
				if (StarStepKey_ == CommonFields.DefaultInts)
				{
					StarStepKey_ = CommonFields.TempInts;
					StarStepKey_.AddEntriesFrom(p1, _repeated_StarStepKey_codec);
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
					StarStepKey_.AddEntriesFrom(p1, _repeated_StarStepKey_codec);
				}
				break;
			case 40u:
				StarStepTemplateId = p1.ReadInt32();
				break;
			case 48u:
				StarStepTemplateFunc = p1.ReadInt32();
				break;
			case 58u:
				if (ReplaceStarStepRule_ == CommonFields.DefaultReplaceStarStepRuleInfos)
				{
					ReplaceStarStepRule_ = CommonFields.TempReplaceStarStepRuleInfos;
					ReplaceStarStepRule_.AddEntriesFrom(p1, _repeated_ReplaceStarStepRule_codec);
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
					ReplaceStarStepRule_.AddEntriesFrom(p1, _repeated_ReplaceStarStepRule_codec);
				}
				break;
			}
		}
	}
}
