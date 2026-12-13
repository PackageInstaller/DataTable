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

	private static readonly FieldCodec<ActorBufActiveCondType> _repeated_AttentionActiveCondTypeSet_codec = FieldCodec.ForEnum(34u, (ActorBufActiveCondType result) => (int)result, (int result) => (ActorBufActiveCondType)result);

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
	public ConfigDataBufActiveCondTypeAttenationInfo(ConfigDataBufActiveCondTypeAttenationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BufFuncType_ = _1.BufFuncType_;
		AttentionActiveCondTypeSet_ = _1.AttentionActiveCondTypeSet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBufActiveCondTypeAttenationInfo Clone()
	{
		return new ConfigDataBufActiveCondTypeAttenationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBufActiveCondTypeAttenationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBufActiveCondTypeAttenationInfo _1)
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
		if (BufFuncType != _1.BufFuncType)
		{
			return false;
		}
		if (!AttentionActiveCondTypeSet_.Equals(_1.AttentionActiveCondTypeSet_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BufFuncType != BufFuncType.BufFuncType_Common)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)BufFuncType);
		}
		AttentionActiveCondTypeSet_.WriteTo(_1, _repeated_AttentionActiveCondTypeSet_codec);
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
	public void MergeFrom(ConfigDataBufActiveCondTypeAttenationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BufFuncType != BufFuncType.BufFuncType_Common)
		{
			BufFuncType = _1.BufFuncType;
		}
		if (AttentionActiveCondTypeSet_ == CommonFields.DefaultActorBufActiveCondTypes)
		{
			AttentionActiveCondTypeSet_ = CommonFields.TempActorBufActiveCondTypes;
			AttentionActiveCondTypeSet_.Add(_1.AttentionActiveCondTypeSet_);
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
			AttentionActiveCondTypeSet_.Add(_1.AttentionActiveCondTypeSet_);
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
				BufFuncType_ = (BufFuncType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (AttentionActiveCondTypeSet_ == CommonFields.DefaultActorBufActiveCondTypes)
				{
					AttentionActiveCondTypeSet_ = CommonFields.TempActorBufActiveCondTypes;
					AttentionActiveCondTypeSet_.AddEntriesFrom(_1, _repeated_AttentionActiveCondTypeSet_codec);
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
					AttentionActiveCondTypeSet_.AddEntriesFrom(_1, _repeated_AttentionActiveCondTypeSet_codec);
				}
				break;
			}
		}
	}
}
