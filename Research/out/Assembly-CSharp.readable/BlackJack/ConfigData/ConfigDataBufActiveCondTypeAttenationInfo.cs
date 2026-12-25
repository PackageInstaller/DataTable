using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBufActiveCondTypeAttenationInfo : IMessage<ConfigDataBufActiveCondTypeAttenationInfo>, IMessage, IEquatable<ConfigDataBufActiveCondTypeAttenationInfo>, IDeepCloneable<ConfigDataBufActiveCondTypeAttenationInfo>
{
	private static readonly MessageParser<ConfigDataBufActiveCondTypeAttenationInfo> _parser = new MessageParser<ConfigDataBufActiveCondTypeAttenationInfo>(() => new ConfigDataBufActiveCondTypeAttenationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufFuncTypeFieldNumber = 3;

	private BufFuncType BufFuncType_;

	public const int AttentionActiveCondTypeSetFieldNumber = 4;

	private static readonly FieldCodec<ActorBufActiveCondType> _repeated_AttentionActiveCondTypeSet_codec = FieldCodec.ForEnum(34u, (ActorBufActiveCondType p1) => (int)p1, (int p1) => (ActorBufActiveCondType)p1);

	private RepeatedField<ActorBufActiveCondType> AttentionActiveCondTypeSet_ = CommonFields.DefaultActorBufActiveCondTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBufActiveCondTypeAttenationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBufActiveCondTypeAttenationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BufFuncType BufFuncType
	{
		get
		{
			return BufFuncType_;
		}
		set
		{
			BufFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActorBufActiveCondType> AttentionActiveCondTypeSet => AttentionActiveCondTypeSet_;

	[DebuggerNonUserCode]
	public ConfigDataBufActiveCondTypeAttenationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBufActiveCondTypeAttenationInfo(ConfigDataBufActiveCondTypeAttenationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufFuncType_ = p1.BufFuncType_;
		AttentionActiveCondTypeSet_ = p1.AttentionActiveCondTypeSet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBufActiveCondTypeAttenationInfo Clone()
	{
		return new ConfigDataBufActiveCondTypeAttenationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBufActiveCondTypeAttenationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBufActiveCondTypeAttenationInfo p1)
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
		if (BufFuncType != p1.BufFuncType)
		{
			return false;
		}
		if (!AttentionActiveCondTypeSet_.Equals(p1.AttentionActiveCondTypeSet_))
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
		if (BufFuncType != BufFuncType.BufFuncType_Common)
		{
			num ^= BufFuncType.GetHashCode();
		}
		num ^= AttentionActiveCondTypeSet_.GetHashCode();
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
		if (BufFuncType != BufFuncType.BufFuncType_Common)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BufFuncType);
		}
		AttentionActiveCondTypeSet_.WriteTo(p1, _repeated_AttentionActiveCondTypeSet_codec);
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
		if (BufFuncType != BufFuncType.BufFuncType_Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BufFuncType);
		}
		num += AttentionActiveCondTypeSet_.CalculateSize(_repeated_AttentionActiveCondTypeSet_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBufActiveCondTypeAttenationInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BufFuncType != BufFuncType.BufFuncType_Common)
		{
			BufFuncType = p1.BufFuncType;
		}
		if (AttentionActiveCondTypeSet_ == CommonFields.DefaultActorBufActiveCondTypes)
		{
			AttentionActiveCondTypeSet_ = CommonFields.TempActorBufActiveCondTypes;
			AttentionActiveCondTypeSet_.Add(p1.AttentionActiveCondTypeSet_);
			if (AttentionActiveCondTypeSet_.Count != 0)
			{
				CommonFields.TempActorBufActiveCondTypes = new RepeatedField<ActorBufActiveCondType>();
			}
			else
			{
				AttentionActiveCondTypeSet_ = CommonFields.DefaultActorBufActiveCondTypes;
			}
		}
		else
		{
			AttentionActiveCondTypeSet_.Add(p1.AttentionActiveCondTypeSet_);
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
				BufFuncType_ = (BufFuncType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (AttentionActiveCondTypeSet_ == CommonFields.DefaultActorBufActiveCondTypes)
				{
					AttentionActiveCondTypeSet_ = CommonFields.TempActorBufActiveCondTypes;
					AttentionActiveCondTypeSet_.AddEntriesFrom(p1, _repeated_AttentionActiveCondTypeSet_codec);
					if (AttentionActiveCondTypeSet_.Count != 0)
					{
						CommonFields.TempActorBufActiveCondTypes = new RepeatedField<ActorBufActiveCondType>();
					}
					else
					{
						AttentionActiveCondTypeSet_ = CommonFields.DefaultActorBufActiveCondTypes;
					}
				}
				else
				{
					AttentionActiveCondTypeSet_.AddEntriesFrom(p1, _repeated_AttentionActiveCondTypeSet_codec);
				}
				break;
			}
		}
	}
}
