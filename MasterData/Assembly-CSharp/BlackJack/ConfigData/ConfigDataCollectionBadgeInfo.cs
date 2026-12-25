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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo(ConfigDataCollectionBadgeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DisplayConds_ = p1.DisplayConds_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeInfo Clone()
	{
		return new ConfigDataCollectionBadgeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCollectionBadgeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCollectionBadgeInfo p1)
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
		if (!DisplayConds_.Equals(p1.DisplayConds_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		DisplayConds_.WriteTo(p1, _repeated_DisplayConds_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataCollectionBadgeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (DisplayConds_ == CommonFields.DefaultCondss)
		{
			DisplayConds_ = CommonFields.TempCondss;
			DisplayConds_.Add(p1.DisplayConds_);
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
			DisplayConds_.Add(p1.DisplayConds_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
			case 26u:
				if (DisplayConds_ == CommonFields.DefaultCondss)
				{
					DisplayConds_ = CommonFields.TempCondss;
					DisplayConds_.AddEntriesFrom(p1, _repeated_DisplayConds_codec);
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
					DisplayConds_.AddEntriesFrom(p1, _repeated_DisplayConds_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
