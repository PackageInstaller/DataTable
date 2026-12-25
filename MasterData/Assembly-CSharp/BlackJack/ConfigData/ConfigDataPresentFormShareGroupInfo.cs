using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPresentFormShareGroupInfo : IMessage<ConfigDataPresentFormShareGroupInfo>, IMessage, IEquatable<ConfigDataPresentFormShareGroupInfo>, IDeepCloneable<ConfigDataPresentFormShareGroupInfo>
{
	private static readonly MessageParser<ConfigDataPresentFormShareGroupInfo> _parser = new MessageParser<ConfigDataPresentFormShareGroupInfo>(() => new ConfigDataPresentFormShareGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardPoolIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardPoolIds_ = CommonFields.DefaultInts;

	public const int AdditionDescStrKeyFieldNumber = 4;

	private string AdditionDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPresentFormShareGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPresentFormShareGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CardPoolIds => CardPoolIds_;

	[DebuggerNonUserCode]
	public string AdditionDescStrKey
	{
		get
		{
			return AdditionDescStrKey_;
		}
		set
		{
			AdditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AdditionDesc => ConfigDataUtils._0024Shb(AdditionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPresentFormShareGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPresentFormShareGroupInfo(ConfigDataPresentFormShareGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardPoolIds_ = p1.CardPoolIds_.Clone();
		AdditionDescStrKey_ = p1.AdditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPresentFormShareGroupInfo Clone()
	{
		return new ConfigDataPresentFormShareGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPresentFormShareGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPresentFormShareGroupInfo p1)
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
		if (!CardPoolIds_.Equals(p1.CardPoolIds_))
		{
			return false;
		}
		if (AdditionDescStrKey != p1.AdditionDescStrKey)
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
		num ^= CardPoolIds_.GetHashCode();
		if (AdditionDescStrKey.Length != 0)
		{
			num ^= AdditionDescStrKey.GetHashCode();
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
		CardPoolIds_.WriteTo(p1, _repeated_CardPoolIds_codec);
		if (AdditionDescStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(AdditionDescStrKey);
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
		num += CardPoolIds_.CalculateSize(_repeated_CardPoolIds_codec);
		if (AdditionDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AdditionDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPresentFormShareGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CardPoolIds_ == CommonFields.DefaultInts)
		{
			CardPoolIds_ = CommonFields.TempInts;
			CardPoolIds_.Add(p1.CardPoolIds_);
			if (CardPoolIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardPoolIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardPoolIds_.Add(p1.CardPoolIds_);
		}
		if (p1.AdditionDescStrKey.Length != 0)
		{
			AdditionDescStrKey = p1.AdditionDescStrKey;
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
				if (CardPoolIds_ == CommonFields.DefaultInts)
				{
					CardPoolIds_ = CommonFields.TempInts;
					CardPoolIds_.AddEntriesFrom(p1, _repeated_CardPoolIds_codec);
					if (CardPoolIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardPoolIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardPoolIds_.AddEntriesFrom(p1, _repeated_CardPoolIds_codec);
				}
				break;
			case 34u:
				AdditionDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
