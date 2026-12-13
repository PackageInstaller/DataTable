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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string NormalDesc => ConfigDataUtils._0024MGb(NormalDescStrKey);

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

	public string SelectDesc => ConfigDataUtils._0024MGb(SelectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo(ConfigDataXiyouChooseEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ConditionList_ = _1.ConditionList_.Clone();
		EffectList_ = _1.EffectList_.Clone();
		PostEventId_ = _1.PostEventId_;
		DialogIdId_ = _1.DialogIdId_;
		NameStrKey_ = _1.NameStrKey_;
		NormalDescStrKey_ = _1.NormalDescStrKey_;
		SelectDescStrKey_ = _1.SelectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEffectInfo Clone()
	{
		return new ConfigDataXiyouChooseEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouChooseEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouChooseEffectInfo _1)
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
		if (!ConditionList_.Equals(_1.ConditionList_))
		{
			return false;
		}
		if (!EffectList_.Equals(_1.EffectList_))
		{
			return false;
		}
		if (PostEventId != _1.PostEventId)
		{
			return false;
		}
		if (DialogIdId != _1.DialogIdId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (NormalDescStrKey != _1.NormalDescStrKey)
		{
			return false;
		}
		if (SelectDescStrKey != _1.SelectDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ConditionList_.WriteTo(_1, _repeated_ConditionList_codec);
		EffectList_.WriteTo(_1, _repeated_EffectList_codec);
		if (PostEventId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PostEventId);
		}
		if (DialogIdId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DialogIdId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (NormalDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NormalDescStrKey);
		}
		if (SelectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(SelectDescStrKey);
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
	public void MergeFrom(ConfigDataXiyouChooseEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ConditionList_ == CommonFields.DefaultXiyouConditionInfos)
		{
			ConditionList_ = CommonFields.TempXiyouConditionInfos;
			ConditionList_.Add(_1.ConditionList_);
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
			ConditionList_.Add(_1.ConditionList_);
		}
		if (EffectList_ == CommonFields.DefaultXiyouChooseEffectItemInfos)
		{
			EffectList_ = CommonFields.TempXiyouChooseEffectItemInfos;
			EffectList_.Add(_1.EffectList_);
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
			EffectList_.Add(_1.EffectList_);
		}
		if (_1.PostEventId != 0)
		{
			PostEventId = _1.PostEventId;
		}
		if (_1.DialogIdId != 0)
		{
			DialogIdId = _1.DialogIdId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.NormalDescStrKey.Length != 0)
		{
			NormalDescStrKey = _1.NormalDescStrKey;
		}
		if (_1.SelectDescStrKey.Length != 0)
		{
			SelectDescStrKey = _1.SelectDescStrKey;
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
				if (ConditionList_ == CommonFields.DefaultXiyouConditionInfos)
				{
					ConditionList_ = CommonFields.TempXiyouConditionInfos;
					ConditionList_.AddEntriesFrom(_1, _repeated_ConditionList_codec);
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
					ConditionList_.AddEntriesFrom(_1, _repeated_ConditionList_codec);
				}
				break;
			case 34u:
				if (EffectList_ == CommonFields.DefaultXiyouChooseEffectItemInfos)
				{
					EffectList_ = CommonFields.TempXiyouChooseEffectItemInfos;
					EffectList_.AddEntriesFrom(_1, _repeated_EffectList_codec);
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
					EffectList_.AddEntriesFrom(_1, _repeated_EffectList_codec);
				}
				break;
			case 40u:
				PostEventId = _1.ReadInt32();
				break;
			case 48u:
				DialogIdId = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				NormalDescStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				SelectDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
