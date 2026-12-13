using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForceCharacterInfo : IMessage<ConfigDataInnerForceCharacterInfo>, IMessage, IEquatable<ConfigDataInnerForceCharacterInfo>, IDeepCloneable<ConfigDataInnerForceCharacterInfo>
{
	private static readonly MessageParser<ConfigDataInnerForceCharacterInfo> _parser = new MessageParser<ConfigDataInnerForceCharacterInfo>(() => new ConfigDataInnerForceCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ArcaneSkillsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ArcaneSkills_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ArcaneSkills_ = CommonFields.DefaultInts;

	public const int RefinedTemplateIdFieldNumber = 4;

	private int RefinedTemplateId_;

	public const int NeedCharLevelFieldNumber = 5;

	private int NeedCharLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForceCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForceCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ArcaneSkills => ArcaneSkills_;

	[DebuggerNonUserCode]
	public int RefinedTemplateId
	{
		get
		{
			return RefinedTemplateId_;
		}
		set
		{
			RefinedTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedCharLevel
	{
		get
		{
			return NeedCharLevel_;
		}
		set
		{
			NeedCharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceCharacterInfo(ConfigDataInnerForceCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ArcaneSkills_ = _1.ArcaneSkills_.Clone();
		RefinedTemplateId_ = _1.RefinedTemplateId_;
		NeedCharLevel_ = _1.NeedCharLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceCharacterInfo Clone()
	{
		return new ConfigDataInnerForceCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInnerForceCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForceCharacterInfo _1)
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
		if (!ArcaneSkills_.Equals(_1.ArcaneSkills_))
		{
			return false;
		}
		if (RefinedTemplateId != _1.RefinedTemplateId)
		{
			return false;
		}
		if (NeedCharLevel != _1.NeedCharLevel)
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
		num ^= ArcaneSkills_.GetHashCode();
		if (RefinedTemplateId != 0)
		{
			num ^= RefinedTemplateId.GetHashCode();
		}
		if (NeedCharLevel != 0)
		{
			num ^= NeedCharLevel.GetHashCode();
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
		ArcaneSkills_.WriteTo(_1, _repeated_ArcaneSkills_codec);
		if (RefinedTemplateId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RefinedTemplateId);
		}
		if (NeedCharLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedCharLevel);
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
		num += ArcaneSkills_.CalculateSize(_repeated_ArcaneSkills_codec);
		if (RefinedTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefinedTemplateId);
		}
		if (NeedCharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedCharLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForceCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ArcaneSkills_ == CommonFields.DefaultInts)
		{
			ArcaneSkills_ = CommonFields.TempInts;
			ArcaneSkills_.Add(_1.ArcaneSkills_);
			if (ArcaneSkills_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ArcaneSkills_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ArcaneSkills_.Add(_1.ArcaneSkills_);
		}
		if (_1.RefinedTemplateId != 0)
		{
			RefinedTemplateId = _1.RefinedTemplateId;
		}
		if (_1.NeedCharLevel != 0)
		{
			NeedCharLevel = _1.NeedCharLevel;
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
				if (ArcaneSkills_ == CommonFields.DefaultInts)
				{
					ArcaneSkills_ = CommonFields.TempInts;
					ArcaneSkills_.AddEntriesFrom(_1, _repeated_ArcaneSkills_codec);
					if (ArcaneSkills_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ArcaneSkills_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ArcaneSkills_.AddEntriesFrom(_1, _repeated_ArcaneSkills_codec);
				}
				break;
			case 32u:
				RefinedTemplateId = _1.ReadInt32();
				break;
			case 40u:
				NeedCharLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
