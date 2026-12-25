using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShrineShowInfo : IMessage<ConfigDataShrineShowInfo>, IMessage, IEquatable<ConfigDataShrineShowInfo>, IDeepCloneable<ConfigDataShrineShowInfo>
{
	private static readonly MessageParser<ConfigDataShrineShowInfo> _parser = new MessageParser<ConfigDataShrineShowInfo>(() => new ConfigDataShrineShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockConditionFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCondition_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCondition_ = CommonFields.DefaultConditionInfos;

	public const int CharacterIDFieldNumber = 4;

	private int CharacterID_;

	public const int TransformFieldNumber = 5;

	private static readonly FieldCodec<TransformInfo> _repeated_Transform_codec = FieldCodec.ForMessage(42u, TransformInfo.Parser);

	private RepeatedField<TransformInfo> Transform_ = CommonFields.DefaultTransformInfos;

	public const int LayerFieldNumber = 6;

	private int Layer_;

	public const int WordsStrKeyFieldNumber = 7;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShrineShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShrineShowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCondition => UnlockCondition_;

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TransformInfo> Transform => Transform_;

	[DebuggerNonUserCode]
	public int Layer
	{
		get
		{
			return Layer_;
		}
		set
		{
			Layer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineShowInfo(ConfigDataShrineShowInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockCondition_ = p1.UnlockCondition_.Clone();
		CharacterID_ = p1.CharacterID_;
		Transform_ = p1.Transform_.Clone();
		Layer_ = p1.Layer_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineShowInfo Clone()
	{
		return new ConfigDataShrineShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShrineShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineShowInfo p1)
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
		if (!UnlockCondition_.Equals(p1.UnlockCondition_))
		{
			return false;
		}
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (!Transform_.Equals(p1.Transform_))
		{
			return false;
		}
		if (Layer != p1.Layer)
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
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
		num ^= UnlockCondition_.GetHashCode();
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		num ^= Transform_.GetHashCode();
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
		}
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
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
		UnlockCondition_.WriteTo(p1, _repeated_UnlockCondition_codec);
		if (CharacterID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharacterID);
		}
		Transform_.WriteTo(p1, _repeated_Transform_codec);
		if (Layer != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Layer);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(WordsStrKey);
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
		num += UnlockCondition_.CalculateSize(_repeated_UnlockCondition_codec);
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		num += Transform_.CalculateSize(_repeated_Transform_codec);
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (WordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShrineShowInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCondition_ = CommonFields.TempConditionInfos;
			UnlockCondition_.Add(p1.UnlockCondition_);
			if (UnlockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCondition_.Add(p1.UnlockCondition_);
		}
		if (p1.CharacterID != 0)
		{
			CharacterID = p1.CharacterID;
		}
		if (Transform_ == CommonFields.DefaultTransformInfos)
		{
			Transform_ = CommonFields.TempTransformInfos;
			Transform_.Add(p1.Transform_);
			if (Transform_.Count != 0)
			{
				CommonFields.TempTransformInfos = new RepeatedField<TransformInfo>();
			}
			else
			{
				Transform_ = CommonFields.DefaultTransformInfos;
			}
		}
		else
		{
			Transform_.Add(p1.Transform_);
		}
		if (p1.Layer != 0)
		{
			Layer = p1.Layer;
		}
		if (p1.WordsStrKey.Length != 0)
		{
			WordsStrKey = p1.WordsStrKey;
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
				if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCondition_ = CommonFields.TempConditionInfos;
					UnlockCondition_.AddEntriesFrom(p1, _repeated_UnlockCondition_codec);
					if (UnlockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCondition_.AddEntriesFrom(p1, _repeated_UnlockCondition_codec);
				}
				break;
			case 32u:
				CharacterID = p1.ReadInt32();
				break;
			case 42u:
				if (Transform_ == CommonFields.DefaultTransformInfos)
				{
					Transform_ = CommonFields.TempTransformInfos;
					Transform_.AddEntriesFrom(p1, _repeated_Transform_codec);
					if (Transform_.Count != 0)
					{
						CommonFields.TempTransformInfos = new RepeatedField<TransformInfo>();
					}
					else
					{
						Transform_ = CommonFields.DefaultTransformInfos;
					}
				}
				else
				{
					Transform_.AddEntriesFrom(p1, _repeated_Transform_codec);
				}
				break;
			case 48u:
				Layer = p1.ReadInt32();
				break;
			case 58u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
