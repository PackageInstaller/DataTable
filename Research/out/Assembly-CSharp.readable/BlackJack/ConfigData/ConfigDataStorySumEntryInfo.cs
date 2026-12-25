using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStorySumEntryInfo : IMessage<ConfigDataStorySumEntryInfo>, IMessage, IEquatable<ConfigDataStorySumEntryInfo>, IDeepCloneable<ConfigDataStorySumEntryInfo>
{
	private static readonly MessageParser<ConfigDataStorySumEntryInfo> _parser = new MessageParser<ConfigDataStorySumEntryInfo>(() => new ConfigDataStorySumEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DirIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_DirIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> DirIds_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	public const int TabNameStrKeyFieldNumber = 5;

	private string TabNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStorySumEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStorySumEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> DirIds => DirIds_;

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
	public string TabNameStrKey
	{
		get
		{
			return TabNameStrKey_;
		}
		set
		{
			TabNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TabName => ConfigDataUtils._0024Shb(TabNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo(ConfigDataStorySumEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DirIds_ = p1.DirIds_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		TabNameStrKey_ = p1.TabNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo Clone()
	{
		return new ConfigDataStorySumEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStorySumEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStorySumEntryInfo p1)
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
		if (!DirIds_.Equals(p1.DirIds_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (TabNameStrKey != p1.TabNameStrKey)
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
		num ^= DirIds_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TabNameStrKey.Length != 0)
		{
			num ^= TabNameStrKey.GetHashCode();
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
		DirIds_.WriteTo(p1, _repeated_DirIds_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
		}
		if (TabNameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(TabNameStrKey);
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
		num += DirIds_.CalculateSize(_repeated_DirIds_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TabNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TabNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStorySumEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (DirIds_ == CommonFields.DefaultInts)
		{
			DirIds_ = CommonFields.TempInts;
			DirIds_.Add(p1.DirIds_);
			if (DirIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DirIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DirIds_.Add(p1.DirIds_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.TabNameStrKey.Length != 0)
		{
			TabNameStrKey = p1.TabNameStrKey;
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
				if (DirIds_ == CommonFields.DefaultInts)
				{
					DirIds_ = CommonFields.TempInts;
					DirIds_.AddEntriesFrom(p1, _repeated_DirIds_codec);
					if (DirIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DirIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DirIds_.AddEntriesFrom(p1, _repeated_DirIds_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				TabNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
