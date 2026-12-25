using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterLifeData : IMessage<ConfigDataCharacterLifeData>, IMessage, IEquatable<ConfigDataCharacterLifeData>, IDeepCloneable<ConfigDataCharacterLifeData>
{
	private static readonly MessageParser<ConfigDataCharacterLifeData> _parser = new MessageParser<ConfigDataCharacterLifeData>(() => new ConfigDataCharacterLifeData());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int VersionTagFieldNumber = 4;

	private int VersionTag_;

	public const int UnlockValueFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockValue_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockValue_ = CommonFields.DefaultConditionInfos;

	public const int SmallTitleStrKeyFieldNumber = 6;

	private string SmallTitleStrKey_ = "";

	public const int TitleStrKeyFieldNumber = 7;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 8;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterLifeData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterLifeDataReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockValue => UnlockValue_;

	[DebuggerNonUserCode]
	public string SmallTitleStrKey
	{
		get
		{
			return SmallTitleStrKey_;
		}
		set
		{
			SmallTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SmallTitle => ConfigDataUtils._0024Shb(SmallTitleStrKey);

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterLifeData()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterLifeData(ConfigDataCharacterLifeData p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		VersionTag_ = p1.VersionTag_;
		UnlockValue_ = p1.UnlockValue_.Clone();
		SmallTitleStrKey_ = p1.SmallTitleStrKey_;
		TitleStrKey_ = p1.TitleStrKey_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterLifeData Clone()
	{
		return new ConfigDataCharacterLifeData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterLifeData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterLifeData p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (!UnlockValue_.Equals(p1.UnlockValue_))
		{
			return false;
		}
		if (SmallTitleStrKey != p1.SmallTitleStrKey)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= UnlockValue_.GetHashCode();
		if (SmallTitleStrKey.Length != 0)
		{
			num ^= SmallTitleStrKey.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (VersionTag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(VersionTag);
		}
		UnlockValue_.WriteTo(p1, _repeated_UnlockValue_codec);
		if (SmallTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SmallTitleStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ContentStrKey);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += UnlockValue_.CalculateSize(_repeated_UnlockValue_codec);
		if (SmallTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallTitleStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterLifeData p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (UnlockValue_ == CommonFields.DefaultConditionInfos)
		{
			UnlockValue_ = CommonFields.TempConditionInfos;
			UnlockValue_.Add(p1.UnlockValue_);
			if (UnlockValue_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockValue_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockValue_.Add(p1.UnlockValue_);
		}
		if (p1.SmallTitleStrKey.Length != 0)
		{
			SmallTitleStrKey = p1.SmallTitleStrKey;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				VersionTag = p1.ReadInt32();
				break;
			case 42u:
				if (UnlockValue_ == CommonFields.DefaultConditionInfos)
				{
					UnlockValue_ = CommonFields.TempConditionInfos;
					UnlockValue_.AddEntriesFrom(p1, _repeated_UnlockValue_codec);
					if (UnlockValue_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockValue_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockValue_.AddEntriesFrom(p1, _repeated_UnlockValue_codec);
				}
				break;
			case 50u:
				SmallTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
