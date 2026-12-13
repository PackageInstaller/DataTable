using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectActorAiTacticInfo : IMessage<ConfigDataSBSectActorAiTacticInfo>, IMessage, IEquatable<ConfigDataSBSectActorAiTacticInfo>, IDeepCloneable<ConfigDataSBSectActorAiTacticInfo>
{
	private static readonly MessageParser<ConfigDataSBSectActorAiTacticInfo> _parser = new MessageParser<ConfigDataSBSectActorAiTacticInfo>(() => new ConfigDataSBSectActorAiTacticInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BtNameFieldNumber = 3;

	private BtName BtName_;

	public const int AiTypeFieldNumber = 4;

	private TeamMemberAIType AiType_;

	public const int AiTypeParamFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AiTypeParam_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> AiTypeParam_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectActorAiTacticInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectActorAiTacticInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BtName BtName
	{
		get
		{
			return BtName_;
		}
		set
		{
			BtName_ = value;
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
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSBSectActorAiTacticInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectActorAiTacticInfo(ConfigDataSBSectActorAiTacticInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BtName_ = _1.BtName_;
		AiType_ = _1.AiType_;
		AiTypeParam_ = _1.AiTypeParam_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectActorAiTacticInfo Clone()
	{
		return new ConfigDataSBSectActorAiTacticInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectActorAiTacticInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectActorAiTacticInfo _1)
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
		if (BtName != _1.BtName)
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
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (BtName != BtName.BtName_Null)
		{
			num ^= BtName.GetHashCode();
		}
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			num ^= AiType.GetHashCode();
		}
		num ^= AiTypeParam_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (BtName != BtName.BtName_Null)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)BtName);
		}
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)AiType);
		}
		AiTypeParam_.WriteTo(_1, _repeated_AiTypeParam_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescStrKey);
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
		if (BtName != BtName.BtName_Null)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BtName);
		}
		if (AiType != TeamMemberAIType.TeamMemberAIType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AiType);
		}
		num += AiTypeParam_.CalculateSize(_repeated_AiTypeParam_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectActorAiTacticInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BtName != BtName.BtName_Null)
		{
			BtName = _1.BtName;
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
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				BtName_ = (BtName)_1.ReadEnum();
				break;
			case 32u:
				AiType_ = (TeamMemberAIType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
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
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
