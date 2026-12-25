using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCopySkillDeleteBufInfo : IMessage<ConfigDataCopySkillDeleteBufInfo>, IMessage, IEquatable<ConfigDataCopySkillDeleteBufInfo>, IDeepCloneable<ConfigDataCopySkillDeleteBufInfo>
{
	private static readonly MessageParser<ConfigDataCopySkillDeleteBufInfo> _parser = new MessageParser<ConfigDataCopySkillDeleteBufInfo>(() => new ConfigDataCopySkillDeleteBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CategoriesFieldNumber = 3;

	private static readonly FieldCodec<BufCategory> _repeated_Categories_codec = FieldCodec.ForEnum(26u, (BufCategory p1) => (int)p1, (int p1) => (BufCategory)p1);

	private RepeatedField<BufCategory> Categories_ = CommonFields.DefaultBufCategorys;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCopySkillDeleteBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCopySkillDeleteBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<BufCategory> Categories => Categories_;

	[DebuggerNonUserCode]
	public ConfigDataCopySkillDeleteBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillDeleteBufInfo(ConfigDataCopySkillDeleteBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Categories_ = p1.Categories_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillDeleteBufInfo Clone()
	{
		return new ConfigDataCopySkillDeleteBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCopySkillDeleteBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCopySkillDeleteBufInfo p1)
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
		if (!Categories_.Equals(p1.Categories_))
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
		num ^= Categories_.GetHashCode();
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
		Categories_.WriteTo(p1, _repeated_Categories_codec);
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
		num += Categories_.CalculateSize(_repeated_Categories_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCopySkillDeleteBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Categories_ == CommonFields.DefaultBufCategorys)
		{
			Categories_ = CommonFields.TempBufCategorys;
			Categories_.Add(p1.Categories_);
			if (Categories_.Count != 0)
			{
				CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
			}
			else
			{
				Categories_ = CommonFields.DefaultBufCategorys;
			}
		}
		else
		{
			Categories_.Add(p1.Categories_);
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
				if (Categories_ == CommonFields.DefaultBufCategorys)
				{
					Categories_ = CommonFields.TempBufCategorys;
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
					if (Categories_.Count != 0)
					{
						CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
					}
					else
					{
						Categories_ = CommonFields.DefaultBufCategorys;
					}
				}
				else
				{
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
				}
				break;
			}
		}
	}
}
