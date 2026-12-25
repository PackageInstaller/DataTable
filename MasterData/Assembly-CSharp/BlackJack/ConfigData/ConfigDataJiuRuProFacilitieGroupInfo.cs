using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProFacilitieGroupInfo : IMessage<ConfigDataJiuRuProFacilitieGroupInfo>, IMessage, IEquatable<ConfigDataJiuRuProFacilitieGroupInfo>, IDeepCloneable<ConfigDataJiuRuProFacilitieGroupInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProFacilitieGroupInfo> _parser = new MessageParser<ConfigDataJiuRuProFacilitieGroupInfo>(() => new ConfigDataJiuRuProFacilitieGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomFacilitieListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RandomFacilitieList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RandomFacilitieList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProFacilitieGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProFacilitieGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RandomFacilitieList => RandomFacilitieList_;

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProFacilitieGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProFacilitieGroupInfo(ConfigDataJiuRuProFacilitieGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RandomFacilitieList_ = p1.RandomFacilitieList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProFacilitieGroupInfo Clone()
	{
		return new ConfigDataJiuRuProFacilitieGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProFacilitieGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProFacilitieGroupInfo p1)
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
		if (!RandomFacilitieList_.Equals(p1.RandomFacilitieList_))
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
		num ^= RandomFacilitieList_.GetHashCode();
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
		RandomFacilitieList_.WriteTo(p1, _repeated_RandomFacilitieList_codec);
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
		num += RandomFacilitieList_.CalculateSize(_repeated_RandomFacilitieList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProFacilitieGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RandomFacilitieList_ == CommonFields.DefaultInts)
		{
			RandomFacilitieList_ = CommonFields.TempInts;
			RandomFacilitieList_.Add(p1.RandomFacilitieList_);
			if (RandomFacilitieList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomFacilitieList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomFacilitieList_.Add(p1.RandomFacilitieList_);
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
				if (RandomFacilitieList_ == CommonFields.DefaultInts)
				{
					RandomFacilitieList_ = CommonFields.TempInts;
					RandomFacilitieList_.AddEntriesFrom(p1, _repeated_RandomFacilitieList_codec);
					if (RandomFacilitieList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomFacilitieList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomFacilitieList_.AddEntriesFrom(p1, _repeated_RandomFacilitieList_codec);
				}
				break;
			}
		}
	}
}
