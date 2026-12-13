using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleEntryExtInfo : IMessage<ConfigDataCTriditionalStyleEntryExtInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleEntryExtInfo>, IDeepCloneable<ConfigDataCTriditionalStyleEntryExtInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleEntryExtInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleEntryExtInfo>(() => new ConfigDataCTriditionalStyleEntryExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitAssistIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitAssistIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InitAssistIds_ = CommonFields.DefaultInts;

	public const int CharGroupIdFieldNumber = 4;

	private int CharGroupId_;

	public const int RankRewardGroupIdFieldNumber = 5;

	private int RankRewardGroupId_;

	public const int CharBufGroupLimitFieldNumber = 6;

	private int CharBufGroupLimit_;

	public const int InitBufCountFieldNumber = 7;

	private int InitBufCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleEntryExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleEntryExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InitAssistIds => InitAssistIds_;

	[DebuggerNonUserCode]
	public int CharGroupId
	{
		get
		{
			return CharGroupId_;
		}
		set
		{
			CharGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankRewardGroupId
	{
		get
		{
			return RankRewardGroupId_;
		}
		set
		{
			RankRewardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharBufGroupLimit
	{
		get
		{
			return CharBufGroupLimit_;
		}
		set
		{
			CharBufGroupLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitBufCount
	{
		get
		{
			return InitBufCount_;
		}
		set
		{
			InitBufCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryExtInfo(ConfigDataCTriditionalStyleEntryExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitAssistIds_ = _1.InitAssistIds_.Clone();
		CharGroupId_ = _1.CharGroupId_;
		RankRewardGroupId_ = _1.RankRewardGroupId_;
		CharBufGroupLimit_ = _1.CharBufGroupLimit_;
		InitBufCount_ = _1.InitBufCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryExtInfo Clone()
	{
		return new ConfigDataCTriditionalStyleEntryExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleEntryExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleEntryExtInfo _1)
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
		if (!InitAssistIds_.Equals(_1.InitAssistIds_))
		{
			return false;
		}
		if (CharGroupId != _1.CharGroupId)
		{
			return false;
		}
		if (RankRewardGroupId != _1.RankRewardGroupId)
		{
			return false;
		}
		if (CharBufGroupLimit != _1.CharBufGroupLimit)
		{
			return false;
		}
		if (InitBufCount != _1.InitBufCount)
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
		num ^= InitAssistIds_.GetHashCode();
		if (CharGroupId != 0)
		{
			num ^= CharGroupId.GetHashCode();
		}
		if (RankRewardGroupId != 0)
		{
			num ^= RankRewardGroupId.GetHashCode();
		}
		if (CharBufGroupLimit != 0)
		{
			num ^= CharBufGroupLimit.GetHashCode();
		}
		if (InitBufCount != 0)
		{
			num ^= InitBufCount.GetHashCode();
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
		InitAssistIds_.WriteTo(_1, _repeated_InitAssistIds_codec);
		if (CharGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharGroupId);
		}
		if (RankRewardGroupId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RankRewardGroupId);
		}
		if (CharBufGroupLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharBufGroupLimit);
		}
		if (InitBufCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InitBufCount);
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
		num += InitAssistIds_.CalculateSize(_repeated_InitAssistIds_codec);
		if (CharGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharGroupId);
		}
		if (RankRewardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankRewardGroupId);
		}
		if (CharBufGroupLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharBufGroupLimit);
		}
		if (InitBufCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitBufCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleEntryExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (InitAssistIds_ == CommonFields.DefaultInts)
		{
			InitAssistIds_ = CommonFields.TempInts;
			InitAssistIds_.Add(_1.InitAssistIds_);
			if (InitAssistIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitAssistIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitAssistIds_.Add(_1.InitAssistIds_);
		}
		if (_1.CharGroupId != 0)
		{
			CharGroupId = _1.CharGroupId;
		}
		if (_1.RankRewardGroupId != 0)
		{
			RankRewardGroupId = _1.RankRewardGroupId;
		}
		if (_1.CharBufGroupLimit != 0)
		{
			CharBufGroupLimit = _1.CharBufGroupLimit;
		}
		if (_1.InitBufCount != 0)
		{
			InitBufCount = _1.InitBufCount;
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
				if (InitAssistIds_ == CommonFields.DefaultInts)
				{
					InitAssistIds_ = CommonFields.TempInts;
					InitAssistIds_.AddEntriesFrom(_1, _repeated_InitAssistIds_codec);
					if (InitAssistIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitAssistIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitAssistIds_.AddEntriesFrom(_1, _repeated_InitAssistIds_codec);
				}
				break;
			case 32u:
				CharGroupId = _1.ReadInt32();
				break;
			case 40u:
				RankRewardGroupId = _1.ReadInt32();
				break;
			case 48u:
				CharBufGroupLimit = _1.ReadInt32();
				break;
			case 56u:
				InitBufCount = _1.ReadInt32();
				break;
			}
		}
	}
}
