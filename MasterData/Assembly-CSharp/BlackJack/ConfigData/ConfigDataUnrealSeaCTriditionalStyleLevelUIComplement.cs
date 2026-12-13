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

	public string StroyDesc => ConfigDataUtils._0024MGb(StroyDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterIdList_ = _1.CharacterIdList_.Clone();
		MapPointId_ = _1.MapPointId_;
		StroyDescStrKey_ = _1.StroyDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement _1)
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
		if (!CharacterIdList_.Equals(_1.CharacterIdList_))
		{
			return false;
		}
		if (MapPointId != _1.MapPointId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CharacterIdList_.WriteTo(_1, _repeated_CharacterIdList_codec);
		if (MapPointId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MapPointId);
		}
		if (StroyDescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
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
		if (_1.MapPointId != 0)
		{
			MapPointId = _1.MapPointId;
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
			case 24u:
			case 26u:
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
			case 32u:
				MapPointId = _1.ReadInt32();
				break;
			case 42u:
				StroyDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
