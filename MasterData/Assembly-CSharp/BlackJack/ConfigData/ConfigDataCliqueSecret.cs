using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueSecret : IMessage<ConfigDataCliqueSecret>, IMessage, IEquatable<ConfigDataCliqueSecret>, IDeepCloneable<ConfigDataCliqueSecret>
{
	private static readonly MessageParser<ConfigDataCliqueSecret> _parser = new MessageParser<ConfigDataCliqueSecret>(() => new ConfigDataCliqueSecret());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventIDsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EventIDs_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> EventIDs_ = CommonFields.DefaultInts;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int TagStrKeyFieldNumber = 6;

	private string TagStrKey_ = "";

	public const int WordsStrKeyFieldNumber = 7;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueSecret> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueSecretReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> EventIDs => EventIDs_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string TagStrKey
	{
		get
		{
			return TagStrKey_;
		}
		set
		{
			TagStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Tag => ConfigDataUtils._0024kGb(TagStrKey);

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
	public ConfigDataCliqueSecret()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueSecret(ConfigDataCliqueSecret _1)
		: this()
	{
		ID_ = _1.ID_;
		EventIDs_ = _1.EventIDs_.Clone();
		Reward_ = _1.Reward_;
		NameStrKey_ = _1.NameStrKey_;
		TagStrKey_ = _1.TagStrKey_;
		WordsStrKey_ = _1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueSecret Clone()
	{
		return new ConfigDataCliqueSecret(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueSecret);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueSecret _1)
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
		if (!EventIDs_.Equals(_1.EventIDs_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TagStrKey != _1.TagStrKey)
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
		num ^= EventIDs_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TagStrKey.Length != 0)
		{
			num ^= TagStrKey.GetHashCode();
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
		EventIDs_.WriteTo(_1, _repeated_EventIDs_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
		}
		if (TagStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TagStrKey);
		}
		if (WordsStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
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
		num += EventIDs_.CalculateSize(_repeated_EventIDs_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TagStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagStrKey);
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
	public void MergeFrom(ConfigDataCliqueSecret _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (EventIDs_ == CommonFields.DefaultInts)
		{
			EventIDs_ = CommonFields.TempInts;
			EventIDs_.Add(_1.EventIDs_);
			if (EventIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventIDs_.Add(_1.EventIDs_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.TagStrKey.Length != 0)
		{
			TagStrKey = _1.TagStrKey;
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
			case 26u:
				if (EventIDs_ == CommonFields.DefaultInts)
				{
					EventIDs_ = CommonFields.TempInts;
					EventIDs_.AddEntriesFrom(_1, _repeated_EventIDs_codec);
					if (EventIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventIDs_.AddEntriesFrom(_1, _repeated_EventIDs_codec);
				}
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				TagStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				WordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
