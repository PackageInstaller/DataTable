using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuitListInfo : IMessage<ConfigDataSoulSuitListInfo>, IMessage, IEquatable<ConfigDataSoulSuitListInfo>, IDeepCloneable<ConfigDataSoulSuitListInfo>
{
	private static readonly MessageParser<ConfigDataSoulSuitListInfo> _parser = new MessageParser<ConfigDataSoulSuitListInfo>(() => new ConfigDataSoulSuitListInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SoulSuitIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SoulSuitIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SoulSuitIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 4;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuitListInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuitListInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SoulSuitIds => SoulSuitIds_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo(ConfigDataSoulSuitListInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SoulSuitIds_ = p1.SoulSuitIds_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo Clone()
	{
		return new ConfigDataSoulSuitListInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSuitListInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuitListInfo p1)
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
		if (!SoulSuitIds_.Equals(p1.SoulSuitIds_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= SoulSuitIds_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		SoulSuitIds_.WriteTo(p1, _repeated_SoulSuitIds_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(DescStrKey);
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
		num += SoulSuitIds_.CalculateSize(_repeated_SoulSuitIds_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuitListInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SoulSuitIds_ == CommonFields.DefaultInts)
		{
			SoulSuitIds_ = CommonFields.TempInts;
			SoulSuitIds_.Add(p1.SoulSuitIds_);
			if (SoulSuitIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulSuitIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulSuitIds_.Add(p1.SoulSuitIds_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				if (SoulSuitIds_ == CommonFields.DefaultInts)
				{
					SoulSuitIds_ = CommonFields.TempInts;
					SoulSuitIds_.AddEntriesFrom(p1, _repeated_SoulSuitIds_codec);
					if (SoulSuitIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulSuitIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulSuitIds_.AddEntriesFrom(p1, _repeated_SoulSuitIds_codec);
				}
				break;
			case 34u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
