using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowBlessInfo : IMessage<ConfigDataBackFlowBlessInfo>, IMessage, IEquatable<ConfigDataBackFlowBlessInfo>, IDeepCloneable<ConfigDataBackFlowBlessInfo>
{
	public List<ConditionInfo> Conditions = new List<ConditionInfo>();

	private static readonly MessageParser<ConfigDataBackFlowBlessInfo> _parser = new MessageParser<ConfigDataBackFlowBlessInfo>(() => new ConfigDataBackFlowBlessInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FunTypeFieldNumber = 3;

	private BackFlowBlessFunType FunType_;

	public const int AssistIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AssistIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AssistIds_ = CommonFields.DefaultInts;

	public const int ConditionsForOpenFieldNumber = 5;

	private static readonly FieldCodec<BFBlessCondInfo> _repeated_ConditionsForOpen_codec = FieldCodec.ForMessage(42u, BFBlessCondInfo.Parser);

	private RepeatedField<BFBlessCondInfo> ConditionsForOpen_ = CommonFields.DefaultBFBlessCondInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowBlessInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowBlessInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BackFlowBlessFunType FunType
	{
		get
		{
			return FunType_;
		}
		set
		{
			FunType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AssistIds => AssistIds_;

	[DebuggerNonUserCode]
	public RepeatedField<BFBlessCondInfo> ConditionsForOpen => ConditionsForOpen_;

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessInfo(ConfigDataBackFlowBlessInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FunType_ = p1.FunType_;
		AssistIds_ = p1.AssistIds_.Clone();
		ConditionsForOpen_ = p1.ConditionsForOpen_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessInfo Clone()
	{
		return new ConfigDataBackFlowBlessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowBlessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowBlessInfo p1)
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
		if (FunType != p1.FunType)
		{
			return false;
		}
		if (!AssistIds_.Equals(p1.AssistIds_))
		{
			return false;
		}
		if (!ConditionsForOpen_.Equals(p1.ConditionsForOpen_))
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
		if (FunType != BackFlowBlessFunType.BackFlowBlessFunType_Unknow)
		{
			num ^= FunType.GetHashCode();
		}
		num ^= AssistIds_.GetHashCode();
		num ^= ConditionsForOpen_.GetHashCode();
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
		if (FunType != BackFlowBlessFunType.BackFlowBlessFunType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)FunType);
		}
		AssistIds_.WriteTo(p1, _repeated_AssistIds_codec);
		ConditionsForOpen_.WriteTo(p1, _repeated_ConditionsForOpen_codec);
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
		if (FunType != BackFlowBlessFunType.BackFlowBlessFunType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FunType);
		}
		num += AssistIds_.CalculateSize(_repeated_AssistIds_codec);
		num += ConditionsForOpen_.CalculateSize(_repeated_ConditionsForOpen_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowBlessInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FunType != BackFlowBlessFunType.BackFlowBlessFunType_Unknow)
		{
			FunType = p1.FunType;
		}
		if (AssistIds_ == CommonFields.DefaultInts)
		{
			AssistIds_ = CommonFields.TempInts;
			AssistIds_.Add(p1.AssistIds_);
			if (AssistIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AssistIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AssistIds_.Add(p1.AssistIds_);
		}
		if (ConditionsForOpen_ == CommonFields.DefaultBFBlessCondInfos)
		{
			ConditionsForOpen_ = CommonFields.TempBFBlessCondInfos;
			ConditionsForOpen_.Add(p1.ConditionsForOpen_);
			if (ConditionsForOpen_.Count != 0)
			{
				CommonFields.TempBFBlessCondInfos = new RepeatedField<BFBlessCondInfo>();
			}
			else
			{
				ConditionsForOpen_ = CommonFields.DefaultBFBlessCondInfos;
			}
		}
		else
		{
			ConditionsForOpen_.Add(p1.ConditionsForOpen_);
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
				FunType_ = (BackFlowBlessFunType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (AssistIds_ == CommonFields.DefaultInts)
				{
					AssistIds_ = CommonFields.TempInts;
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
					if (AssistIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AssistIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
				}
				break;
			case 42u:
				if (ConditionsForOpen_ == CommonFields.DefaultBFBlessCondInfos)
				{
					ConditionsForOpen_ = CommonFields.TempBFBlessCondInfos;
					ConditionsForOpen_.AddEntriesFrom(p1, _repeated_ConditionsForOpen_codec);
					if (ConditionsForOpen_.Count != 0)
					{
						CommonFields.TempBFBlessCondInfos = new RepeatedField<BFBlessCondInfo>();
					}
					else
					{
						ConditionsForOpen_ = CommonFields.DefaultBFBlessCondInfos;
					}
				}
				else
				{
					ConditionsForOpen_.AddEntriesFrom(p1, _repeated_ConditionsForOpen_codec);
				}
				break;
			}
		}
	}
}
