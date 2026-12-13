using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaCTriditionalStyleUIComplement : IMessage<ConfigDataUnrealSeaCTriditionalStyleUIComplement>, IMessage, IEquatable<ConfigDataUnrealSeaCTriditionalStyleUIComplement>, IDeepCloneable<ConfigDataUnrealSeaCTriditionalStyleUIComplement>
{
	private static readonly MessageParser<ConfigDataUnrealSeaCTriditionalStyleUIComplement> _parser = new MessageParser<ConfigDataUnrealSeaCTriditionalStyleUIComplement>(() => new ConfigDataUnrealSeaCTriditionalStyleUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DummyNameFieldNumber = 3;

	private string DummyName_ = "";

	public const int CharacterIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharacterIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> CharacterIdList_ = CommonFields.DefaultInts;

	public const int TimeLineIDFieldNumber = 5;

	private int TimeLineID_;

	public const int MapPointNameStrKeyFieldNumber = 6;

	private string MapPointNameStrKey_ = "";

	public const int StroyDescStrKeyFieldNumber = 7;

	private string StroyDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaCTriditionalStyleUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaCTriditionalStyleUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DummyName
	{
		get
		{
			return DummyName_;
		}
		set
		{
			DummyName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIdList => CharacterIdList_;

	[DebuggerNonUserCode]
	public int TimeLineID
	{
		get
		{
			return TimeLineID_;
		}
		set
		{
			TimeLineID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapPointNameStrKey
	{
		get
		{
			return MapPointNameStrKey_;
		}
		set
		{
			MapPointNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MapPointName => ConfigDataUtils._0024MGb(MapPointNameStrKey);

	[DebuggerNonUserCode]
	public string StroyDescStrKey
	{
		get
		{
			return StroyDescStrKey_;
		}
		set
		{
			StroyDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StroyDesc => ConfigDataUtils._0024MGb(StroyDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement(ConfigDataUnrealSeaCTriditionalStyleUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		DummyName_ = _1.DummyName_;
		CharacterIdList_ = _1.CharacterIdList_.Clone();
		TimeLineID_ = _1.TimeLineID_;
		MapPointNameStrKey_ = _1.MapPointNameStrKey_;
		StroyDescStrKey_ = _1.StroyDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaCTriditionalStyleUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleUIComplement _1)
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
		if (DummyName != _1.DummyName)
		{
			return false;
		}
		if (!CharacterIdList_.Equals(_1.CharacterIdList_))
		{
			return false;
		}
		if (TimeLineID != _1.TimeLineID)
		{
			return false;
		}
		if (MapPointNameStrKey != _1.MapPointNameStrKey)
		{
			return false;
		}
		if (StroyDescStrKey != _1.StroyDescStrKey)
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
		if (DummyName.Length != 0)
		{
			num ^= DummyName.GetHashCode();
		}
		num ^= CharacterIdList_.GetHashCode();
		if (TimeLineID != 0)
		{
			num ^= TimeLineID.GetHashCode();
		}
		if (MapPointNameStrKey.Length != 0)
		{
			num ^= MapPointNameStrKey.GetHashCode();
		}
		if (StroyDescStrKey.Length != 0)
		{
			num ^= StroyDescStrKey.GetHashCode();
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
		if (DummyName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(DummyName);
		}
		CharacterIdList_.WriteTo(_1, _repeated_CharacterIdList_codec);
		if (TimeLineID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TimeLineID);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MapPointNameStrKey);
		}
		if (StroyDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(StroyDescStrKey);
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
		if (DummyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DummyName);
		}
		num += CharacterIdList_.CalculateSize(_repeated_CharacterIdList_codec);
		if (TimeLineID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeLineID);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapPointNameStrKey);
		}
		if (StroyDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StroyDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleUIComplement _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DummyName.Length != 0)
		{
			DummyName = _1.DummyName;
		}
		if (CharacterIdList_ == CommonFields.DefaultInts)
		{
			CharacterIdList_ = CommonFields.TempInts;
			CharacterIdList_.Add(_1.CharacterIdList_);
			if (CharacterIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterIdList_.Add(_1.CharacterIdList_);
		}
		if (_1.TimeLineID != 0)
		{
			TimeLineID = _1.TimeLineID;
		}
		if (_1.MapPointNameStrKey.Length != 0)
		{
			MapPointNameStrKey = _1.MapPointNameStrKey;
		}
		if (_1.StroyDescStrKey.Length != 0)
		{
			StroyDescStrKey = _1.StroyDescStrKey;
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
				DummyName = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (CharacterIdList_ == CommonFields.DefaultInts)
				{
					CharacterIdList_ = CommonFields.TempInts;
					CharacterIdList_.AddEntriesFrom(_1, _repeated_CharacterIdList_codec);
					if (CharacterIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterIdList_.AddEntriesFrom(_1, _repeated_CharacterIdList_codec);
				}
				break;
			case 40u:
				TimeLineID = _1.ReadInt32();
				break;
			case 50u:
				MapPointNameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				StroyDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
