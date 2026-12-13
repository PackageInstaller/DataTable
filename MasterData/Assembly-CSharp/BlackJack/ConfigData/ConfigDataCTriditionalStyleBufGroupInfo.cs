using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleBufGroupInfo : IMessage<ConfigDataCTriditionalStyleBufGroupInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleBufGroupInfo>, IDeepCloneable<ConfigDataCTriditionalStyleBufGroupInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleBufGroupInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleBufGroupInfo>(() => new ConfigDataCTriditionalStyleBufGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BufList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BufList_ = CommonFields.DefaultInts;

	public const int RelatedBufGroupIdFieldNumber = 4;

	private int RelatedBufGroupId_;

	public const int IsSpecialGroupFieldNumber = 5;

	private int IsSpecialGroup_;

	public const int ExclusiveBufGroupListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ExclusiveBufGroupList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ExclusiveBufGroupList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleBufGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleBufGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BufList => BufList_;

	[DebuggerNonUserCode]
	public int RelatedBufGroupId
	{
		get
		{
			return RelatedBufGroupId_;
		}
		set
		{
			RelatedBufGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsSpecialGroup
	{
		get
		{
			return IsSpecialGroup_;
		}
		set
		{
			IsSpecialGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExclusiveBufGroupList => ExclusiveBufGroupList_;

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufGroupInfo(ConfigDataCTriditionalStyleBufGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BufList_ = _1.BufList_.Clone();
		RelatedBufGroupId_ = _1.RelatedBufGroupId_;
		IsSpecialGroup_ = _1.IsSpecialGroup_;
		ExclusiveBufGroupList_ = _1.ExclusiveBufGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufGroupInfo Clone()
	{
		return new ConfigDataCTriditionalStyleBufGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleBufGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleBufGroupInfo _1)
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
		if (!BufList_.Equals(_1.BufList_))
		{
			return false;
		}
		if (RelatedBufGroupId != _1.RelatedBufGroupId)
		{
			return false;
		}
		if (IsSpecialGroup != _1.IsSpecialGroup)
		{
			return false;
		}
		if (!ExclusiveBufGroupList_.Equals(_1.ExclusiveBufGroupList_))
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
		num ^= BufList_.GetHashCode();
		if (RelatedBufGroupId != 0)
		{
			num ^= RelatedBufGroupId.GetHashCode();
		}
		if (IsSpecialGroup != 0)
		{
			num ^= IsSpecialGroup.GetHashCode();
		}
		num ^= ExclusiveBufGroupList_.GetHashCode();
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
		BufList_.WriteTo(_1, _repeated_BufList_codec);
		if (RelatedBufGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RelatedBufGroupId);
		}
		if (IsSpecialGroup != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(IsSpecialGroup);
		}
		ExclusiveBufGroupList_.WriteTo(_1, _repeated_ExclusiveBufGroupList_codec);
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
		num += BufList_.CalculateSize(_repeated_BufList_codec);
		if (RelatedBufGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedBufGroupId);
		}
		if (IsSpecialGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsSpecialGroup);
		}
		num += ExclusiveBufGroupList_.CalculateSize(_repeated_ExclusiveBufGroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleBufGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BufList_ == CommonFields.DefaultInts)
		{
			BufList_ = CommonFields.TempInts;
			BufList_.Add(_1.BufList_);
			if (BufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufList_.Add(_1.BufList_);
		}
		if (_1.RelatedBufGroupId != 0)
		{
			RelatedBufGroupId = _1.RelatedBufGroupId;
		}
		if (_1.IsSpecialGroup != 0)
		{
			IsSpecialGroup = _1.IsSpecialGroup;
		}
		if (ExclusiveBufGroupList_ == CommonFields.DefaultInts)
		{
			ExclusiveBufGroupList_ = CommonFields.TempInts;
			ExclusiveBufGroupList_.Add(_1.ExclusiveBufGroupList_);
			if (ExclusiveBufGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExclusiveBufGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExclusiveBufGroupList_.Add(_1.ExclusiveBufGroupList_);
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
				if (BufList_ == CommonFields.DefaultInts)
				{
					BufList_ = CommonFields.TempInts;
					BufList_.AddEntriesFrom(_1, _repeated_BufList_codec);
					if (BufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufList_.AddEntriesFrom(_1, _repeated_BufList_codec);
				}
				break;
			case 32u:
				RelatedBufGroupId = _1.ReadInt32();
				break;
			case 40u:
				IsSpecialGroup = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (ExclusiveBufGroupList_ == CommonFields.DefaultInts)
				{
					ExclusiveBufGroupList_ = CommonFields.TempInts;
					ExclusiveBufGroupList_.AddEntriesFrom(_1, _repeated_ExclusiveBufGroupList_codec);
					if (ExclusiveBufGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExclusiveBufGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExclusiveBufGroupList_.AddEntriesFrom(_1, _repeated_ExclusiveBufGroupList_codec);
				}
				break;
			}
		}
	}
}
