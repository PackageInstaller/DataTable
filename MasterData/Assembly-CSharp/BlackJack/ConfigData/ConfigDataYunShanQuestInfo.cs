using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanQuestInfo : IMessage<ConfigDataYunShanQuestInfo>, IMessage, IEquatable<ConfigDataYunShanQuestInfo>, IDeepCloneable<ConfigDataYunShanQuestInfo>
{
	private static readonly MessageParser<ConfigDataYunShanQuestInfo> _parser = new MessageParser<ConfigDataYunShanQuestInfo>(() => new ConfigDataYunShanQuestInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AreaFieldNumber = 3;

	private int Area_;

	public const int ShowEventListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ShowEventList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ShowEventList_ = CommonFields.DefaultInts;

	public const int DisapperEventListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DisapperEventList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DisapperEventList_ = CommonFields.DefaultInts;

	public const int DisapperGuardIdFieldNumber = 6;

	private int DisapperGuardId_;

	public const int IsMasterFieldNumber = 7;

	private bool IsMaster_;

	public const int WordsStrKeyFieldNumber = 8;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanQuestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanQuestInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Area
	{
		get
		{
			return Area_;
		}
		set
		{
			Area_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowEventList => ShowEventList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DisapperEventList => DisapperEventList_;

	[DebuggerNonUserCode]
	public int DisapperGuardId
	{
		get
		{
			return DisapperGuardId_;
		}
		set
		{
			DisapperGuardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMaster
	{
		get
		{
			return IsMaster_;
		}
		set
		{
			IsMaster_ = value;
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

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo(ConfigDataYunShanQuestInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Area_ = p1.Area_;
		ShowEventList_ = p1.ShowEventList_.Clone();
		DisapperEventList_ = p1.DisapperEventList_.Clone();
		DisapperGuardId_ = p1.DisapperGuardId_;
		IsMaster_ = p1.IsMaster_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo Clone()
	{
		return new ConfigDataYunShanQuestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanQuestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanQuestInfo p1)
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
		if (Area != p1.Area)
		{
			return false;
		}
		if (!ShowEventList_.Equals(p1.ShowEventList_))
		{
			return false;
		}
		if (!DisapperEventList_.Equals(p1.DisapperEventList_))
		{
			return false;
		}
		if (DisapperGuardId != p1.DisapperGuardId)
		{
			return false;
		}
		if (IsMaster != p1.IsMaster)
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
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
		}
		num ^= ShowEventList_.GetHashCode();
		num ^= DisapperEventList_.GetHashCode();
		if (DisapperGuardId != 0)
		{
			num ^= DisapperGuardId.GetHashCode();
		}
		if (IsMaster)
		{
			num ^= IsMaster.GetHashCode();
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
		if (Area != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Area);
		}
		ShowEventList_.WriteTo(p1, _repeated_ShowEventList_codec);
		DisapperEventList_.WriteTo(p1, _repeated_DisapperEventList_codec);
		if (DisapperGuardId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DisapperGuardId);
		}
		if (IsMaster)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsMaster);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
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
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		num += ShowEventList_.CalculateSize(_repeated_ShowEventList_codec);
		num += DisapperEventList_.CalculateSize(_repeated_DisapperEventList_codec);
		if (DisapperGuardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisapperGuardId);
		}
		if (IsMaster)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataYunShanQuestInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Area != 0)
		{
			Area = p1.Area;
		}
		if (ShowEventList_ == CommonFields.DefaultInts)
		{
			ShowEventList_ = CommonFields.TempInts;
			ShowEventList_.Add(p1.ShowEventList_);
			if (ShowEventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowEventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowEventList_.Add(p1.ShowEventList_);
		}
		if (DisapperEventList_ == CommonFields.DefaultInts)
		{
			DisapperEventList_ = CommonFields.TempInts;
			DisapperEventList_.Add(p1.DisapperEventList_);
			if (DisapperEventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisapperEventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisapperEventList_.Add(p1.DisapperEventList_);
		}
		if (p1.DisapperGuardId != 0)
		{
			DisapperGuardId = p1.DisapperGuardId;
		}
		if (p1.IsMaster)
		{
			IsMaster = p1.IsMaster;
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
			case 24u:
				Area = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ShowEventList_ == CommonFields.DefaultInts)
				{
					ShowEventList_ = CommonFields.TempInts;
					ShowEventList_.AddEntriesFrom(p1, _repeated_ShowEventList_codec);
					if (ShowEventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowEventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowEventList_.AddEntriesFrom(p1, _repeated_ShowEventList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (DisapperEventList_ == CommonFields.DefaultInts)
				{
					DisapperEventList_ = CommonFields.TempInts;
					DisapperEventList_.AddEntriesFrom(p1, _repeated_DisapperEventList_codec);
					if (DisapperEventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisapperEventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisapperEventList_.AddEntriesFrom(p1, _repeated_DisapperEventList_codec);
				}
				break;
			case 48u:
				DisapperGuardId = p1.ReadInt32();
				break;
			case 56u:
				IsMaster = p1.ReadBool();
				break;
			case 66u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
