using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiCollectInfo : IMessage<ConfigDataTianDiCollectInfo>, IMessage, IEquatable<ConfigDataTianDiCollectInfo>, IDeepCloneable<ConfigDataTianDiCollectInfo>
{
	private static readonly MessageParser<ConfigDataTianDiCollectInfo> _parser = new MessageParser<ConfigDataTianDiCollectInfo>(() => new ConfigDataTianDiCollectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NewSectionFieldNumber = 3;

	private string NewSection_ = "";

	public const int UnLockConditionFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnLockCondition_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnLockCondition_ = CommonFields.DefaultConditionInfos;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 6;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiCollectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiCollectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NewSection
	{
		get
		{
			return NewSection_;
		}
		set
		{
			NewSection_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnLockCondition => UnLockCondition_;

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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
	public ConfigDataTianDiCollectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectInfo(ConfigDataTianDiCollectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NewSection_ = p1.NewSection_;
		UnLockCondition_ = p1.UnLockCondition_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectInfo Clone()
	{
		return new ConfigDataTianDiCollectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiCollectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiCollectInfo p1)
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
		if (NewSection != p1.NewSection)
		{
			return false;
		}
		if (!UnLockCondition_.Equals(p1.UnLockCondition_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (NewSection.Length != 0)
		{
			num ^= NewSection.GetHashCode();
		}
		num ^= UnLockCondition_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (NewSection.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(NewSection);
		}
		UnLockCondition_.WriteTo(p1, _repeated_UnLockCondition_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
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
		if (NewSection.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewSection);
		}
		num += UnLockCondition_.CalculateSize(_repeated_UnLockCondition_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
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
	public void MergeFrom(ConfigDataTianDiCollectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NewSection.Length != 0)
		{
			NewSection = p1.NewSection;
		}
		if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnLockCondition_ = CommonFields.TempConditionInfos;
			UnLockCondition_.Add(p1.UnLockCondition_);
			if (UnLockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnLockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnLockCondition_.Add(p1.UnLockCondition_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				NewSection = string.Intern(p1.ReadString());
				break;
			case 34u:
				if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnLockCondition_ = CommonFields.TempConditionInfos;
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
					if (UnLockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnLockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
				}
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
