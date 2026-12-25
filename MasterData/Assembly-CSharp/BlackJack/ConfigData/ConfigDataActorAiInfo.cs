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
	public ConfigDataActorAiInfo(ConfigDataActorAiInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AiType_ = p1.AiType_;
		AiTypeParam_ = p1.AiTypeParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorAiInfo Clone()
	{
		return new ConfigDataActorAiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActorAiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorAiInfo p1)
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
		if (AiType != p1.AiType)
		{
			return false;
		}
		if (!AiTypeParam_.Equals(p1.AiTypeParam_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)AiType);
		}
		AiTypeParam_.WriteTo(p1, _repeated_AiTypeParam_codec);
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
	public void MergeFrom(ConfigDataActorAiInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			AiType = p1.AiType;
		}
		if (AiTypeParam_ == CommonFields.DefaultInts)
		{
			AiTypeParam_ = CommonFields.TempInts;
			AiTypeParam_.Add(p1.AiTypeParam_);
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
			AiTypeParam_.Add(p1.AiTypeParam_);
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
				AiType_ = (TeamMemberAIType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (AiTypeParam_ == CommonFields.DefaultInts)
				{
					AiTypeParam_ = CommonFields.TempInts;
					AiTypeParam_.AddEntriesFrom(p1, _repeated_AiTypeParam_codec);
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
					AiTypeParam_.AddEntriesFrom(p1, _repeated_AiTypeParam_codec);
				}
				break;
			}
		}
	}
}
