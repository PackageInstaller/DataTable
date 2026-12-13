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

	public string Words => ConfigDataUtils._0024kGb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo(ConfigDataYunShanQuestInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Area_ = _1.Area_;
		ShowEventList_ = _1.ShowEventList_.Clone();
		DisapperEventList_ = _1.DisapperEventList_.Clone();
		DisapperGuardId_ = _1.DisapperGuardId_;
		IsMaster_ = _1.IsMaster_;
		WordsStrKey_ = _1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanQuestInfo Clone()
	{
		return new ConfigDataYunShanQuestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanQuestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanQuestInfo _1)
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
		if (Area != _1.Area)
		{
			return false;
		}
		if (!ShowEventList_.Equals(_1.ShowEventList_))
		{
			return false;
		}
		if (!DisapperEventList_.Equals(_1.DisapperEventList_))
		{
			return false;
		}
		if (DisapperGuardId != _1.DisapperGuardId)
		{
			return false;
		}
		if (IsMaster != _1.IsMaster)
		{
			return false;
		}
		if (WordsStrKey != _1.WordsStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Area != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Area);
		}
		ShowEventList_.WriteTo(_1, _repeated_ShowEventList_codec);
		DisapperEventList_.WriteTo(_1, _repeated_DisapperEventList_codec);
		if (DisapperGuardId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DisapperGuardId);
		}
		if (IsMaster)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsMaster);
		}
		if (WordsStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(WordsStrKey);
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
	public void MergeFrom(ConfigDataYunShanQuestInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Area != 0)
		{
			Area = _1.Area;
		}
		if (ShowEventList_ == CommonFields.DefaultInts)
		{
			ShowEventList_ = CommonFields.TempInts;
			ShowEventList_.Add(_1.ShowEventList_);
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
			ShowEventList_.Add(_1.ShowEventList_);
		}
		if (DisapperEventList_ == CommonFields.DefaultInts)
		{
			DisapperEventList_ = CommonFields.TempInts;
			DisapperEventList_.Add(_1.DisapperEventList_);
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
			DisapperEventList_.Add(_1.DisapperEventList_);
		}
		if (_1.DisapperGuardId != 0)
		{
			DisapperGuardId = _1.DisapperGuardId;
		}
		if (_1.IsMaster)
		{
			IsMaster = _1.IsMaster;
		}
		if (_1.WordsStrKey.Length != 0)
		{
			WordsStrKey = _1.WordsStrKey;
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
				Area = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ShowEventList_ == CommonFields.DefaultInts)
				{
					ShowEventList_ = CommonFields.TempInts;
					ShowEventList_.AddEntriesFrom(_1, _repeated_ShowEventList_codec);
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
					ShowEventList_.AddEntriesFrom(_1, _repeated_ShowEventList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (DisapperEventList_ == CommonFields.DefaultInts)
				{
					DisapperEventList_ = CommonFields.TempInts;
					DisapperEventList_.AddEntriesFrom(_1, _repeated_DisapperEventList_codec);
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
					DisapperEventList_.AddEntriesFrom(_1, _repeated_DisapperEventList_codec);
				}
				break;
			case 48u:
				DisapperGuardId = _1.ReadInt32();
				break;
			case 56u:
				IsMaster = _1.ReadBool();
				break;
			case 66u:
				WordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
