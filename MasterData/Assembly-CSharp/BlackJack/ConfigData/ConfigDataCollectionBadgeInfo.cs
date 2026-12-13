using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCollectionBadgeInfo : IMessage<ConfigDataCollectionBadgeInfo>, IMessage, IEquatable<ConfigDataCollectionBadgeInfo>, IDeepCloneable<ConfigDataCollectionBadgeInfo>
{
	private static readonly MessageParser<ConfigDataCollectionBadgeInfo> _parser = new MessageParser<ConfigDataCollectionBadgeInfo>(() => new ConfigDataCollectionBadgeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisplayCondsFieldNumber = 3;

	private static readonly FieldCodec<Conds> _repeated_DisplayConds_codec = FieldCodec.ForMessage(26u, Conds.Parser);

	private RepeatedField<Conds> DisplayConds_ = CommonFields.DefaultCondss;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCollectionBadgeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCollectionBadgeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<Conds> DisplayConds => DisplayConds_;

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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo(ConfigDataCollectionBadgeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DisplayConds_ = _1.DisplayConds_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo Clone()
	{
		return new ConfigDataCollectionBadgeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCollectionBadgeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCollectionBadgeInfo _1)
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
		if (!DisplayConds_.Equals(_1.DisplayConds_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= DisplayConds_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		DisplayConds_.WriteTo(_1, _repeated_DisplayConds_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NameStrKey);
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
		num += DisplayConds_.CalculateSize(_repeated_DisplayConds_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCollectionBadgeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (DisplayConds_ == CommonFields.DefaultCondss)
		{
			DisplayConds_ = CommonFields.TempCondss;
			DisplayConds_.Add(_1.DisplayConds_);
			if (DisplayConds_.Count != 0)
			{
				CommonFields.TempCondss = new RepeatedField<Conds>();
			}
			else
			{
				DisplayConds_ = CommonFields.DefaultCondss;
			}
		}
		else
		{
			DisplayConds_.Add(_1.DisplayConds_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				if (DisplayConds_ == CommonFields.DefaultCondss)
				{
					DisplayConds_ = CommonFields.TempCondss;
					DisplayConds_.AddEntriesFrom(_1, _repeated_DisplayConds_codec);
					if (DisplayConds_.Count != 0)
					{
						CommonFields.TempCondss = new RepeatedField<Conds>();
					}
					else
					{
						DisplayConds_ = CommonFields.DefaultCondss;
					}
				}
				else
				{
					DisplayConds_.AddEntriesFrom(_1, _repeated_DisplayConds_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
