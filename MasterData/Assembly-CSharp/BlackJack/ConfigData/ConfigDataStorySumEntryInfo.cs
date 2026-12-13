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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string TabName => ConfigDataUtils._0024kGb(TabNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo(ConfigDataStorySumEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DirIds_ = _1.DirIds_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		TabNameStrKey_ = _1.TabNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumEntryInfo Clone()
	{
		return new ConfigDataStorySumEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStorySumEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStorySumEntryInfo _1)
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
		if (!DirIds_.Equals(_1.DirIds_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TabNameStrKey != _1.TabNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		DirIds_.WriteTo(_1, _repeated_DirIds_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NameStrKey);
		}
		if (TabNameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(TabNameStrKey);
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
	public void MergeFrom(ConfigDataStorySumEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (DirIds_ == CommonFields.DefaultInts)
		{
			DirIds_ = CommonFields.TempInts;
			DirIds_.Add(_1.DirIds_);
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
			DirIds_.Add(_1.DirIds_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.TabNameStrKey.Length != 0)
		{
			TabNameStrKey = _1.TabNameStrKey;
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
				if (DirIds_ == CommonFields.DefaultInts)
				{
					DirIds_ = CommonFields.TempInts;
					DirIds_.AddEntriesFrom(_1, _repeated_DirIds_codec);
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
					DirIds_.AddEntriesFrom(_1, _repeated_DirIds_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				TabNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
