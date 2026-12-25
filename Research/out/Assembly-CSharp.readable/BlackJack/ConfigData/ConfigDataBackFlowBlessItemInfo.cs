using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowBlessItemInfo : IMessage<ConfigDataBackFlowBlessItemInfo>, IMessage, IEquatable<ConfigDataBackFlowBlessItemInfo>, IDeepCloneable<ConfigDataBackFlowBlessItemInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowBlessItemInfo> _parser = new MessageParser<ConfigDataBackFlowBlessItemInfo>(() => new ConfigDataBackFlowBlessItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConds_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConds_ = CommonFields.DefaultConditionInfos;

	public const int FunBlessFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FunBless_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FunBless_ = CommonFields.DefaultInts;

	public const int BGFieldNumber = 5;

	private string BG_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowBlessItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowBlessItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FunBless => FunBless_;

	[DebuggerNonUserCode]
	public string BG
	{
		get
		{
			return BG_;
		}
		set
		{
			BG_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessItemInfo(ConfigDataBackFlowBlessItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		FunBless_ = p1.FunBless_.Clone();
		BG_ = p1.BG_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowBlessItemInfo Clone()
	{
		return new ConfigDataBackFlowBlessItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowBlessItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowBlessItemInfo p1)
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
		if (!FunBless_.Equals(p1.FunBless_))
		{
			return false;
		}
		if (BG != p1.BG)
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
		num ^= FunBless_.GetHashCode();
		if (BG.Length != 0)
		{
			num ^= BG.GetHashCode();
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
		FunBless_.WriteTo(p1, _repeated_FunBless_codec);
		if (BG.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(BG);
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
		num += FunBless_.CalculateSize(_repeated_FunBless_codec);
		if (BG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BG);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowBlessItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (FunBless_ == CommonFields.DefaultInts)
		{
			FunBless_ = CommonFields.TempInts;
			FunBless_.Add(p1.FunBless_);
			if (FunBless_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FunBless_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FunBless_.Add(p1.FunBless_);
		}
		if (p1.BG.Length != 0)
		{
			BG = p1.BG;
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
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (FunBless_ == CommonFields.DefaultInts)
				{
					FunBless_ = CommonFields.TempInts;
					FunBless_.AddEntriesFrom(p1, _repeated_FunBless_codec);
					if (FunBless_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FunBless_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FunBless_.AddEntriesFrom(p1, _repeated_FunBless_codec);
				}
				break;
			case 42u:
				BG = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
