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

	private static readonly FieldCodec<BufCategory> _repeated_Categories_codec = FieldCodec.ForEnum(26u, (BufCategory result) => (int)result, (int result) => (BufCategory)result);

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
	public ConfigDataCopySkillDeleteBufInfo(ConfigDataCopySkillDeleteBufInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Categories_ = _1.Categories_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillDeleteBufInfo Clone()
	{
		return new ConfigDataCopySkillDeleteBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCopySkillDeleteBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCopySkillDeleteBufInfo _1)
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
		if (!Categories_.Equals(_1.Categories_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Categories_.WriteTo(_1, _repeated_Categories_codec);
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
		num += Categories_.CalculateSize(_repeated_Categories_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCopySkillDeleteBufInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Categories_ == CommonFields.DefaultBufCategorys)
		{
			Categories_ = CommonFields.TempBufCategorys;
			Categories_.Add(_1.Categories_);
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
			Categories_.Add(_1.Categories_);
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
				if (Categories_ == CommonFields.DefaultBufCategorys)
				{
					Categories_ = CommonFields.TempBufCategorys;
					Categories_.AddEntriesFrom(_1, _repeated_Categories_codec);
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
					Categories_.AddEntriesFrom(_1, _repeated_Categories_codec);
				}
				break;
			}
		}
	}
}
