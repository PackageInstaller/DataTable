using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouChooseEffectInfo : IMessage<ConfigDataXiyouChooseEffectInfo>, IMessage, IEquatable<ConfigDataXiyouChooseEffectInfo>, IDeepCloneable<ConfigDataXiyouChooseEffectInfo>
{
	private static readonly MessageParser<ConfigDataXiyouChooseEffectInfo> _parser = new MessageParser<ConfigDataXiyouChooseEffectInfo>(() => new ConfigDataXiyouChooseEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditionListFieldNumber = 3;

	private static readonly FieldCodec<XiyouConditionInfo> _repeated_ConditionList_codec = FieldCodec.ForMessage(26u, XiyouConditionInfo.Parser);

	private RepeatedField<XiyouConditionInfo> ConditionList_ = CommonFields.DefaultXiyouConditionInfos;

	public const int EffectListFieldNumber = 4;

	private static readonly FieldCodec<XiyouChooseEffectItemInfo> _repeated_EffectList_codec = FieldCodec.ForMessage(34u, XiyouChooseEffectItemInfo.Parser);

	private RepeatedField<XiyouChooseEffectItemInfo> EffectList_ = CommonFields.DefaultXiyouChooseEffectItemInfos;

	public const int PostEventIdFieldNumber = 5;

	private int PostEventId_;

	public const int DialogIdIdFieldNumber = 6;

	private int DialogIdId_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int NormalDescStrKeyFieldNumber = 8;

	private string NormalDescStrKey_ = "";

	public const int SelectDescStrKeyFieldNumber = 9;

	private string SelectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouChooseEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouChooseEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<XiyouConditionInfo> ConditionList => ConditionList_;

	[DebuggerNonUserCode]
	public RepeatedField<XiyouChooseEffectItemInfo> EffectList => EffectList_;

	[DebuggerNonUserCode]
	public int PostEventId
	{
		get
		{
			return PostEventId_;
		}
		set
		{
			PostEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogIdId
	{
		get
		{
			return DialogIdId_;
		}
		set
		{
			DialogIdId_ = value;
		}
	}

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string NormalDescStrKey
	{
		get
		{
			return NormalDescStrKey_;
		}
		set
		{
			NormalDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NormalDesc => ConfigDataUtils._0024Shb(NormalDescStrKey);

	[DebuggerNonUserCode]
	public string SelectDescStrKey
	{
		get
		{
			return SelectDescStrKey_;
		}
		set
		{
			SelectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SelectDesc => ConfigDataUtils._0024Shb(SelectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo(ConfigDataXiyouChooseEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ConditionList_ = p1.ConditionList_.Clone();
		EffectList_ = p1.EffectList_.Clone();
		PostEventId_ = p1.PostEventId_;
		DialogIdId_ = p1.DialogIdId_;
		NameStrKey_ = p1.NameStrKey_;
		NormalDescStrKey_ = p1.NormalDescStrKey_;
		SelectDescStrKey_ = p1.SelectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo Clone()
	{
		return new ConfigDataXiyouChooseEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouChooseEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouChooseEffectInfo p1)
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
		if (!ConditionList_.Equals(p1.ConditionList_))
		{
			return false;
		}
		if (!EffectList_.Equals(p1.EffectList_))
		{
			return false;
		}
		if (PostEventId != p1.PostEventId)
		{
			return false;
		}
		if (DialogIdId != p1.DialogIdId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (NormalDescStrKey != p1.NormalDescStrKey)
		{
			return false;
		}
		if (SelectDescStrKey != p1.SelectDescStrKey)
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
		num ^= ConditionList_.GetHashCode();
		num ^= EffectList_.GetHashCode();
		if (PostEventId != 0)
		{
			num ^= PostEventId.GetHashCode();
		}
		if (DialogIdId != 0)
		{
			num ^= DialogIdId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (NormalDescStrKey.Length != 0)
		{
			num ^= NormalDescStrKey.GetHashCode();
		}
		if (SelectDescStrKey.Length != 0)
		{
			num ^= SelectDescStrKey.GetHashCode();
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
		ConditionList_.WriteTo(p1, _repeated_ConditionList_codec);
		EffectList_.WriteTo(p1, _repeated_EffectList_codec);
		if (PostEventId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PostEventId);
		}
		if (DialogIdId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DialogIdId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (NormalDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NormalDescStrKey);
		}
		if (SelectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(SelectDescStrKey);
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
		num += ConditionList_.CalculateSize(_repeated_ConditionList_codec);
		num += EffectList_.CalculateSize(_repeated_EffectList_codec);
		if (PostEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PostEventId);
		}
		if (DialogIdId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogIdId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (NormalDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalDescStrKey);
		}
		if (SelectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouChooseEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ConditionList_ == CommonFields.DefaultXiyouConditionInfos)
		{
			ConditionList_ = CommonFields.TempXiyouConditionInfos;
			ConditionList_.Add(p1.ConditionList_);
			if (ConditionList_.Count != 0)
			{
				CommonFields.TempXiyouConditionInfos = new RepeatedField<XiyouConditionInfo>();
			}
			else
			{
				ConditionList_ = CommonFields.DefaultXiyouConditionInfos;
			}
		}
		else
		{
			ConditionList_.Add(p1.ConditionList_);
		}
		if (EffectList_ == CommonFields.DefaultXiyouChooseEffectItemInfos)
		{
			EffectList_ = CommonFields.TempXiyouChooseEffectItemInfos;
			EffectList_.Add(p1.EffectList_);
			if (EffectList_.Count != 0)
			{
				CommonFields.TempXiyouChooseEffectItemInfos = new RepeatedField<XiyouChooseEffectItemInfo>();
			}
			else
			{
				EffectList_ = CommonFields.DefaultXiyouChooseEffectItemInfos;
			}
		}
		else
		{
			EffectList_.Add(p1.EffectList_);
		}
		if (p1.PostEventId != 0)
		{
			PostEventId = p1.PostEventId;
		}
		if (p1.DialogIdId != 0)
		{
			DialogIdId = p1.DialogIdId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.NormalDescStrKey.Length != 0)
		{
			NormalDescStrKey = p1.NormalDescStrKey;
		}
		if (p1.SelectDescStrKey.Length != 0)
		{
			SelectDescStrKey = p1.SelectDescStrKey;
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
				if (ConditionList_ == CommonFields.DefaultXiyouConditionInfos)
				{
					ConditionList_ = CommonFields.TempXiyouConditionInfos;
					ConditionList_.AddEntriesFrom(p1, _repeated_ConditionList_codec);
					if (ConditionList_.Count != 0)
					{
						CommonFields.TempXiyouConditionInfos = new RepeatedField<XiyouConditionInfo>();
					}
					else
					{
						ConditionList_ = CommonFields.DefaultXiyouConditionInfos;
					}
				}
				else
				{
					ConditionList_.AddEntriesFrom(p1, _repeated_ConditionList_codec);
				}
				break;
			case 34u:
				if (EffectList_ == CommonFields.DefaultXiyouChooseEffectItemInfos)
				{
					EffectList_ = CommonFields.TempXiyouChooseEffectItemInfos;
					EffectList_.AddEntriesFrom(p1, _repeated_EffectList_codec);
					if (EffectList_.Count != 0)
					{
						CommonFields.TempXiyouChooseEffectItemInfos = new RepeatedField<XiyouChooseEffectItemInfo>();
					}
					else
					{
						EffectList_ = CommonFields.DefaultXiyouChooseEffectItemInfos;
					}
				}
				else
				{
					EffectList_.AddEntriesFrom(p1, _repeated_EffectList_codec);
				}
				break;
			case 40u:
				PostEventId = p1.ReadInt32();
				break;
			case 48u:
				DialogIdId = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				NormalDescStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				SelectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
