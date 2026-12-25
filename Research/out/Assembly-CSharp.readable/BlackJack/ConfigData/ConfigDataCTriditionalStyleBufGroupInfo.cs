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
	public ConfigDataCTriditionalStyleBufGroupInfo(ConfigDataCTriditionalStyleBufGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufList_ = p1.BufList_.Clone();
		RelatedBufGroupId_ = p1.RelatedBufGroupId_;
		IsSpecialGroup_ = p1.IsSpecialGroup_;
		ExclusiveBufGroupList_ = p1.ExclusiveBufGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufGroupInfo Clone()
	{
		return new ConfigDataCTriditionalStyleBufGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleBufGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleBufGroupInfo p1)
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
		if (!BufList_.Equals(p1.BufList_))
		{
			return false;
		}
		if (RelatedBufGroupId != p1.RelatedBufGroupId)
		{
			return false;
		}
		if (IsSpecialGroup != p1.IsSpecialGroup)
		{
			return false;
		}
		if (!ExclusiveBufGroupList_.Equals(p1.ExclusiveBufGroupList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		BufList_.WriteTo(p1, _repeated_BufList_codec);
		if (RelatedBufGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RelatedBufGroupId);
		}
		if (IsSpecialGroup != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(IsSpecialGroup);
		}
		ExclusiveBufGroupList_.WriteTo(p1, _repeated_ExclusiveBufGroupList_codec);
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
	public void MergeFrom(ConfigDataCTriditionalStyleBufGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BufList_ == CommonFields.DefaultInts)
		{
			BufList_ = CommonFields.TempInts;
			BufList_.Add(p1.BufList_);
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
			BufList_.Add(p1.BufList_);
		}
		if (p1.RelatedBufGroupId != 0)
		{
			RelatedBufGroupId = p1.RelatedBufGroupId;
		}
		if (p1.IsSpecialGroup != 0)
		{
			IsSpecialGroup = p1.IsSpecialGroup;
		}
		if (ExclusiveBufGroupList_ == CommonFields.DefaultInts)
		{
			ExclusiveBufGroupList_ = CommonFields.TempInts;
			ExclusiveBufGroupList_.Add(p1.ExclusiveBufGroupList_);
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
			ExclusiveBufGroupList_.Add(p1.ExclusiveBufGroupList_);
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
				if (BufList_ == CommonFields.DefaultInts)
				{
					BufList_ = CommonFields.TempInts;
					BufList_.AddEntriesFrom(p1, _repeated_BufList_codec);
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
					BufList_.AddEntriesFrom(p1, _repeated_BufList_codec);
				}
				break;
			case 32u:
				RelatedBufGroupId = p1.ReadInt32();
				break;
			case 40u:
				IsSpecialGroup = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (ExclusiveBufGroupList_ == CommonFields.DefaultInts)
				{
					ExclusiveBufGroupList_ = CommonFields.TempInts;
					ExclusiveBufGroupList_.AddEntriesFrom(p1, _repeated_ExclusiveBufGroupList_codec);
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
					ExclusiveBufGroupList_.AddEntriesFrom(p1, _repeated_ExclusiveBufGroupList_codec);
				}
				break;
			}
		}
	}
}
