using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationLeaderSkillInfo : IMessage<ConfigDataGDTribulationLeaderSkillInfo>, IMessage, IEquatable<ConfigDataGDTribulationLeaderSkillInfo>, IDeepCloneable<ConfigDataGDTribulationLeaderSkillInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationLeaderSkillInfo> _parser = new MessageParser<ConfigDataGDTribulationLeaderSkillInfo>(() => new ConfigDataGDTribulationLeaderSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int BufIdFieldNumber = 4;

	private int BufId_;

	public const int SkillIconFieldNumber = 5;

	private string SkillIcon_ = "";

	public const int SkillNameStrKeyFieldNumber = 6;

	private string SkillNameStrKey_ = "";

	public const int SkillDescStrKeyFieldNumber = 7;

	private string SkillDescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 8;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationLeaderSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationLeaderSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public int BufId
	{
		get
		{
			return BufId_;
		}
		set
		{
			BufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SkillIcon
	{
		get
		{
			return SkillIcon_;
		}
		set
		{
			SkillIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SkillNameStrKey
	{
		get
		{
			return SkillNameStrKey_;
		}
		set
		{
			SkillNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillName => ConfigDataUtils._0024MGb(SkillNameStrKey);

	[DebuggerNonUserCode]
	public string SkillDescStrKey
	{
		get
		{
			return SkillDescStrKey_;
		}
		set
		{
			SkillDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillDesc => ConfigDataUtils._0024MGb(SkillDescStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024MGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo(ConfigDataGDTribulationLeaderSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		BufId_ = _1.BufId_;
		SkillIcon_ = _1.SkillIcon_;
		SkillNameStrKey_ = _1.SkillNameStrKey_;
		SkillDescStrKey_ = _1.SkillDescStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo Clone()
	{
		return new ConfigDataGDTribulationLeaderSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationLeaderSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationLeaderSkillInfo _1)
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
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (BufId != _1.BufId)
		{
			return false;
		}
		if (SkillIcon != _1.SkillIcon)
		{
			return false;
		}
		if (SkillNameStrKey != _1.SkillNameStrKey)
		{
			return false;
		}
		if (SkillDescStrKey != _1.SkillDescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
		num ^= UnlockCond_.GetHashCode();
		if (BufId != 0)
		{
			num ^= BufId.GetHashCode();
		}
		if (SkillIcon.Length != 0)
		{
			num ^= SkillIcon.GetHashCode();
		}
		if (SkillNameStrKey.Length != 0)
		{
			num ^= SkillNameStrKey.GetHashCode();
		}
		if (SkillDescStrKey.Length != 0)
		{
			num ^= SkillDescStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (BufId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BufId);
		}
		if (SkillIcon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(SkillIcon);
		}
		if (SkillNameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SkillNameStrKey);
		}
		if (SkillDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SkillDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnlockDescStrKey);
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
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (BufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId);
		}
		if (SkillIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillIcon);
		}
		if (SkillNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillNameStrKey);
		}
		if (SkillDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationLeaderSkillInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.BufId != 0)
		{
			BufId = _1.BufId;
		}
		if (_1.SkillIcon.Length != 0)
		{
			SkillIcon = _1.SkillIcon;
		}
		if (_1.SkillNameStrKey.Length != 0)
		{
			SkillNameStrKey = _1.SkillNameStrKey;
		}
		if (_1.SkillDescStrKey.Length != 0)
		{
			SkillDescStrKey = _1.SkillDescStrKey;
		}
		if (_1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = _1.UnlockDescStrKey;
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
			case 26u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 32u:
				BufId = _1.ReadInt32();
				break;
			case 42u:
				SkillIcon = string.Intern(_1.ReadString());
				break;
			case 50u:
				SkillNameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				SkillDescStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
