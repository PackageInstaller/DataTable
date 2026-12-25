using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement : IMessage<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement>, IMessage, IEquatable<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement>, IDeepCloneable<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement>
{
	private static readonly MessageParser<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement> _parser = new MessageParser<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement>(() => new ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharacterIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharacterIdList_ = CommonFields.DefaultInts;

	public const int MapPointIdFieldNumber = 4;

	private int MapPointId_;

	public const int StroyDescStrKeyFieldNumber = 5;

	private string StroyDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaCTriditionalStyleLevelUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CharacterIdList => CharacterIdList_;

	[DebuggerNonUserCode]
	public int MapPointId
	{
		get
		{
			return MapPointId_;
		}
		set
		{
			MapPointId_ = value;
		}
	}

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
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterIdList_ = p1.CharacterIdList_.Clone();
		MapPointId_ = p1.MapPointId_;
		StroyDescStrKey_ = p1.StroyDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement p1)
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
		if (!CharacterIdList_.Equals(p1.CharacterIdList_))
		{
			return false;
		}
		if (MapPointId != p1.MapPointId)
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
		num ^= CharacterIdList_.GetHashCode();
		if (MapPointId != 0)
		{
			num ^= MapPointId.GetHashCode();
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
		CharacterIdList_.WriteTo(p1, _repeated_CharacterIdList_codec);
		if (MapPointId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MapPointId);
		}
		if (StroyDescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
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
		num += CharacterIdList_.CalculateSize(_repeated_CharacterIdList_codec);
		if (MapPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapPointId);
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
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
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
		if (p1.MapPointId != 0)
		{
			MapPointId = p1.MapPointId;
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
			case 24u:
			case 26u:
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
			case 32u:
				MapPointId = p1.ReadInt32();
				break;
			case 42u:
				StroyDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
