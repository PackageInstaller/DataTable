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

	public string SkillName => ConfigDataUtils._0024Shb(SkillNameStrKey);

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

	public string SkillDesc => ConfigDataUtils._0024Shb(SkillDescStrKey);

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

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo(ConfigDataGDTribulationLeaderSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		BufId_ = p1.BufId_;
		SkillIcon_ = p1.SkillIcon_;
		SkillNameStrKey_ = p1.SkillNameStrKey_;
		SkillDescStrKey_ = p1.SkillDescStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderSkillInfo Clone()
	{
		return new ConfigDataGDTribulationLeaderSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationLeaderSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationLeaderSkillInfo p1)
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
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (BufId != p1.BufId)
		{
			return false;
		}
		if (SkillIcon != p1.SkillIcon)
		{
			return false;
		}
		if (SkillNameStrKey != p1.SkillNameStrKey)
		{
			return false;
		}
		if (SkillDescStrKey != p1.SkillDescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (BufId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BufId);
		}
		if (SkillIcon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SkillIcon);
		}
		if (SkillNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SkillNameStrKey);
		}
		if (SkillDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SkillDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(UnlockDescStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationLeaderSkillInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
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
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (p1.BufId != 0)
		{
			BufId = p1.BufId;
		}
		if (p1.SkillIcon.Length != 0)
		{
			SkillIcon = p1.SkillIcon;
		}
		if (p1.SkillNameStrKey.Length != 0)
		{
			SkillNameStrKey = p1.SkillNameStrKey;
		}
		if (p1.SkillDescStrKey.Length != 0)
		{
			SkillDescStrKey = p1.SkillDescStrKey;
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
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
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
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
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 32u:
				BufId = p1.ReadInt32();
				break;
			case 42u:
				SkillIcon = string.Intern(p1.ReadString());
				break;
			case 50u:
				SkillNameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				SkillDescStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
