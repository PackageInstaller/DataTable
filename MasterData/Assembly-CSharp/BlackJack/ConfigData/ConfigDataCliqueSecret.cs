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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Tag => ConfigDataUtils._0024Shb(TagStrKey);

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
	public ConfigDataCliqueSecret()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueSecret(ConfigDataCliqueSecret p1)
		: this()
	{
		ID_ = p1.ID_;
		EventIDs_ = p1.EventIDs_.Clone();
		Reward_ = p1.Reward_;
		NameStrKey_ = p1.NameStrKey_;
		TagStrKey_ = p1.TagStrKey_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueSecret Clone()
	{
		return new ConfigDataCliqueSecret(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueSecret);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueSecret p1)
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
		if (!EventIDs_.Equals(p1.EventIDs_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (TagStrKey != p1.TagStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		EventIDs_.WriteTo(p1, _repeated_EventIDs_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (TagStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(TagStrKey);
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
	public void MergeFrom(ConfigDataCliqueSecret p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (EventIDs_ == CommonFields.DefaultInts)
		{
			EventIDs_ = CommonFields.TempInts;
			EventIDs_.Add(p1.EventIDs_);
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
			EventIDs_.Add(p1.EventIDs_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.TagStrKey.Length != 0)
		{
			TagStrKey = p1.TagStrKey;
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
			case 26u:
				if (EventIDs_ == CommonFields.DefaultInts)
				{
					EventIDs_ = CommonFields.TempInts;
					EventIDs_.AddEntriesFrom(p1, _repeated_EventIDs_codec);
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
					EventIDs_.AddEntriesFrom(p1, _repeated_EventIDs_codec);
				}
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				TagStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
