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

	public string MapPointName => ConfigDataUtils._0024Shb(MapPointNameStrKey);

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

	public string StroyDesc => ConfigDataUtils._0024Shb(StroyDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement(ConfigDataUnrealSeaCTriditionalStyleUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		DummyName_ = p1.DummyName_;
		CharacterIdList_ = p1.CharacterIdList_.Clone();
		TimeLineID_ = p1.TimeLineID_;
		MapPointNameStrKey_ = p1.MapPointNameStrKey_;
		StroyDescStrKey_ = p1.StroyDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleUIComplement Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaCTriditionalStyleUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleUIComplement p1)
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
		if (DummyName != p1.DummyName)
		{
			return false;
		}
		if (!CharacterIdList_.Equals(p1.CharacterIdList_))
		{
			return false;
		}
		if (TimeLineID != p1.TimeLineID)
		{
			return false;
		}
		if (MapPointNameStrKey != p1.MapPointNameStrKey)
		{
			return false;
		}
		if (StroyDescStrKey != p1.StroyDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DummyName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(DummyName);
		}
		CharacterIdList_.WriteTo(p1, _repeated_CharacterIdList_codec);
		if (TimeLineID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TimeLineID);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(MapPointNameStrKey);
		}
		if (StroyDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(StroyDescStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleUIComplement p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DummyName.Length != 0)
		{
			DummyName = p1.DummyName;
		}
		if (CharacterIdList_ == CommonFields.DefaultInts)
		{
			CharacterIdList_ = CommonFields.TempInts;
			CharacterIdList_.Add(p1.CharacterIdList_);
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
			CharacterIdList_.Add(p1.CharacterIdList_);
		}
		if (p1.TimeLineID != 0)
		{
			TimeLineID = p1.TimeLineID;
		}
		if (p1.MapPointNameStrKey.Length != 0)
		{
			MapPointNameStrKey = p1.MapPointNameStrKey;
		}
		if (p1.StroyDescStrKey.Length != 0)
		{
			StroyDescStrKey = p1.StroyDescStrKey;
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
				DummyName = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (CharacterIdList_ == CommonFields.DefaultInts)
				{
					CharacterIdList_ = CommonFields.TempInts;
					CharacterIdList_.AddEntriesFrom(p1, _repeated_CharacterIdList_codec);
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
					CharacterIdList_.AddEntriesFrom(p1, _repeated_CharacterIdList_codec);
				}
				break;
			case 40u:
				TimeLineID = p1.ReadInt32();
				break;
			case 50u:
				MapPointNameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				StroyDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
