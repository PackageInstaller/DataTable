using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorAiInfo : IMessage<ConfigDataActorAiInfo>, IMessage, IEquatable<ConfigDataActorAiInfo>, IDeepCloneable<ConfigDataActorAiInfo>
{
	private static readonly MessageParser<ConfigDataActorAiInfo> _parser = new MessageParser<ConfigDataActorAiInfo>(() => new ConfigDataActorAiInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AiTypeFieldNumber = 3;

	private TeamMemberAIType AiType_;

	public const int AiTypeParamFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AiTypeParam_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AiTypeParam_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorAiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorAiInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TeamMemberAIType AiType
	{
		get
		{
			return AiType_;
		}
		set
		{
			AiType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AiTypeParam => AiTypeParam_;

	[DebuggerNonUserCode]
	public ConfigDataActorAiInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorAiInfo(ConfigDataActorAiInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AiType_ = _1.AiType_;
		AiTypeParam_ = _1.AiTypeParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorAiInfo Clone()
	{
		return new ConfigDataActorAiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorAiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorAiInfo _1)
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
		if (AiType != _1.AiType)
		{
			return false;
		}
		if (!AiTypeParam_.Equals(_1.AiTypeParam_))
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
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			num ^= AiType.GetHashCode();
		}
		num ^= AiTypeParam_.GetHashCode();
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
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)AiType);
		}
		AiTypeParam_.WriteTo(_1, _repeated_AiTypeParam_codec);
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
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AiType);
		}
		num += AiTypeParam_.CalculateSize(_repeated_AiTypeParam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorAiInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			AiType = _1.AiType;
		}
		if (AiTypeParam_ == CommonFields.DefaultInts)
		{
			AiTypeParam_ = CommonFields.TempInts;
			AiTypeParam_.Add(_1.AiTypeParam_);
			if (AiTypeParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AiTypeParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AiTypeParam_.Add(_1.AiTypeParam_);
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
				AiType_ = (TeamMemberAIType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (AiTypeParam_ == CommonFields.DefaultInts)
				{
					AiTypeParam_ = CommonFields.TempInts;
					AiTypeParam_.AddEntriesFrom(_1, _repeated_AiTypeParam_codec);
					if (AiTypeParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AiTypeParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AiTypeParam_.AddEntriesFrom(_1, _repeated_AiTypeParam_codec);
				}
				break;
			}
		}
	}
}
