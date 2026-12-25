using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleExtCharsInfo : IMessage<ConfigDataCTriditionalStyleExtCharsInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleExtCharsInfo>, IDeepCloneable<ConfigDataCTriditionalStyleExtCharsInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleExtCharsInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleExtCharsInfo>(() => new ConfigDataCTriditionalStyleExtCharsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int CharIdFieldNumber = 4;

	private int CharId_;

	public const int CharBufGroupListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CharBufGroupList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CharBufGroupList_ = CommonFields.DefaultInts;

	public const int CharAssistListFieldNumber = 6;

	private static readonly FieldCodec<BattleAssistTargetInfo> _repeated_CharAssistList_codec = FieldCodec.ForMessage(50u, BattleAssistTargetInfo.Parser);

	private RepeatedField<BattleAssistTargetInfo> CharAssistList_ = CommonFields.DefaultBattleAssistTargetInfos;

	public const int BuffDescStrKeyFieldNumber = 7;

	private string BuffDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleExtCharsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleExtCharsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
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
	public RepeatedField<int> CharBufGroupList => CharBufGroupList_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleAssistTargetInfo> CharAssistList => CharAssistList_;

	[DebuggerNonUserCode]
	public string BuffDescStrKey
	{
		get
		{
			return BuffDescStrKey_;
		}
		set
		{
			BuffDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDesc => ConfigDataUtils._0024Shb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtCharsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtCharsInfo(ConfigDataCTriditionalStyleExtCharsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		CharId_ = p1.CharId_;
		CharBufGroupList_ = p1.CharBufGroupList_.Clone();
		CharAssistList_ = p1.CharAssistList_.Clone();
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtCharsInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExtCharsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleExtCharsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExtCharsInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!CharBufGroupList_.Equals(p1.CharBufGroupList_))
		{
			return false;
		}
		if (!CharAssistList_.Equals(p1.CharAssistList_))
		{
			return false;
		}
		if (BuffDescStrKey != p1.BuffDescStrKey)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= CharBufGroupList_.GetHashCode();
		num ^= CharAssistList_.GetHashCode();
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharId);
		}
		CharBufGroupList_.WriteTo(p1, _repeated_CharBufGroupList_codec);
		CharAssistList_.WriteTo(p1, _repeated_CharAssistList_codec);
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BuffDescStrKey);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += CharBufGroupList_.CalculateSize(_repeated_CharBufGroupList_codec);
		num += CharAssistList_.CalculateSize(_repeated_CharAssistList_codec);
		if (BuffDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleExtCharsInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (CharBufGroupList_ == CommonFields.DefaultInts)
		{
			CharBufGroupList_ = CommonFields.TempInts;
			CharBufGroupList_.Add(p1.CharBufGroupList_);
			if (CharBufGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharBufGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharBufGroupList_.Add(p1.CharBufGroupList_);
		}
		if (CharAssistList_ == CommonFields.DefaultBattleAssistTargetInfos)
		{
			CharAssistList_ = CommonFields.TempBattleAssistTargetInfos;
			CharAssistList_.Add(p1.CharAssistList_);
			if (CharAssistList_.Count != 0)
			{
				CommonFields.TempBattleAssistTargetInfos = new RepeatedField<BattleAssistTargetInfo>();
			}
			else
			{
				CharAssistList_ = CommonFields.DefaultBattleAssistTargetInfos;
			}
		}
		else
		{
			CharAssistList_.Add(p1.CharAssistList_);
		}
		if (p1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = p1.BuffDescStrKey;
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
				CharId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (CharBufGroupList_ == CommonFields.DefaultInts)
				{
					CharBufGroupList_ = CommonFields.TempInts;
					CharBufGroupList_.AddEntriesFrom(p1, _repeated_CharBufGroupList_codec);
					if (CharBufGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharBufGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharBufGroupList_.AddEntriesFrom(p1, _repeated_CharBufGroupList_codec);
				}
				break;
			case 50u:
				if (CharAssistList_ == CommonFields.DefaultBattleAssistTargetInfos)
				{
					CharAssistList_ = CommonFields.TempBattleAssistTargetInfos;
					CharAssistList_.AddEntriesFrom(p1, _repeated_CharAssistList_codec);
					if (CharAssistList_.Count != 0)
					{
						CommonFields.TempBattleAssistTargetInfos = new RepeatedField<BattleAssistTargetInfo>();
					}
					else
					{
						CharAssistList_ = CommonFields.DefaultBattleAssistTargetInfos;
					}
				}
				else
				{
					CharAssistList_.AddEntriesFrom(p1, _repeated_CharAssistList_codec);
				}
				break;
			case 58u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
