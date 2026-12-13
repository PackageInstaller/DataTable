using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGlobalEventEffectInfo : IMessage<ConfigDataGlobalEventEffectInfo>, IMessage, IEquatable<ConfigDataGlobalEventEffectInfo>, IDeepCloneable<ConfigDataGlobalEventEffectInfo>
{
	private static readonly MessageParser<ConfigDataGlobalEventEffectInfo> _parser = new MessageParser<ConfigDataGlobalEventEffectInfo>(() => new ConfigDataGlobalEventEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectTypeFieldNumber = 3;

	private GlobalEventEffectType EffectType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int P3FieldNumber = 6;

	private string P3_ = "";

	public const int P4FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_P4_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> P4_ = CommonFields.DefaultInts;

	public const int ReplaceRuleFieldNumber = 8;

	private GlobalEventEffectReplaceRule ReplaceRule_;

	public const int PriorityFieldNumber = 9;

	private int Priority_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGlobalEventEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGlobalEventEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GlobalEventEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> P4 => P4_;

	[DebuggerNonUserCode]
	public GlobalEventEffectReplaceRule ReplaceRule
	{
		get
		{
			return ReplaceRule_;
		}
		set
		{
			ReplaceRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGlobalEventEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGlobalEventEffectInfo(ConfigDataGlobalEventEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectType_ = _1.EffectType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		P4_ = _1.P4_.Clone();
		ReplaceRule_ = _1.ReplaceRule_;
		Priority_ = _1.Priority_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGlobalEventEffectInfo Clone()
	{
		return new ConfigDataGlobalEventEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGlobalEventEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGlobalEventEffectInfo _1)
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
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		if (!P4_.Equals(_1.P4_))
		{
			return false;
		}
		if (ReplaceRule != _1.ReplaceRule)
		{
			return false;
		}
		if (Priority != _1.Priority)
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
		if (EffectType != GlobalEventEffectType.GlobalEventEffectType_None)
		{
			num ^= EffectType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3.Length != 0)
		{
			num ^= P3.GetHashCode();
		}
		num ^= P4_.GetHashCode();
		if (ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
		{
			num ^= ReplaceRule.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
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
		if (EffectType != GlobalEventEffectType.GlobalEventEffectType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EffectType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P2);
		}
		if (P3.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(P3);
		}
		P4_.WriteTo(_1, _repeated_P4_codec);
		if (ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)ReplaceRule);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Priority);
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
		if (EffectType != GlobalEventEffectType.GlobalEventEffectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(P3);
		}
		num += P4_.CalculateSize(_repeated_P4_codec);
		if (ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ReplaceRule);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGlobalEventEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EffectType != GlobalEventEffectType.GlobalEventEffectType_None)
		{
			EffectType = _1.EffectType;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (_1.P3.Length != 0)
		{
			P3 = _1.P3;
		}
		if (P4_ == CommonFields.DefaultInts)
		{
			P4_ = CommonFields.TempInts;
			P4_.Add(_1.P4_);
			if (P4_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P4_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P4_.Add(_1.P4_);
		}
		if (_1.ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
		{
			ReplaceRule = _1.ReplaceRule;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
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
				EffectType_ = (GlobalEventEffectType)_1.ReadEnum();
				break;
			case 32u:
				P1 = _1.ReadInt32();
				break;
			case 40u:
				P2 = _1.ReadInt32();
				break;
			case 50u:
				P3 = string.Intern(_1.ReadString());
				break;
			case 56u:
			case 58u:
				if (P4_ == CommonFields.DefaultInts)
				{
					P4_ = CommonFields.TempInts;
					P4_.AddEntriesFrom(_1, _repeated_P4_codec);
					if (P4_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P4_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P4_.AddEntriesFrom(_1, _repeated_P4_codec);
				}
				break;
			case 64u:
				ReplaceRule_ = (GlobalEventEffectReplaceRule)_1.ReadEnum();
				break;
			case 72u:
				Priority = _1.ReadInt32();
				break;
			}
		}
	}
}
