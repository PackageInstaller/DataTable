using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouMonsterRefinerInfo : IMessage<ConfigDataXiyouMonsterRefinerInfo>, IMessage, IEquatable<ConfigDataXiyouMonsterRefinerInfo>, IDeepCloneable<ConfigDataXiyouMonsterRefinerInfo>
{
	private static readonly MessageParser<ConfigDataXiyouMonsterRefinerInfo> _parser = new MessageParser<ConfigDataXiyouMonsterRefinerInfo>(() => new ConfigDataXiyouMonsterRefinerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaxHpFieldNumber = 3;

	private int MaxHp_;

	public const int ReplaceMonsterRefinerListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ReplaceMonsterRefinerList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ReplaceMonsterRefinerList_ = CommonFields.DefaultInts;

	public const int ExcludeRelicIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ExcludeRelicIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ExcludeRelicIdList_ = CommonFields.DefaultInts;

	public const int ExcludeSouShenCardIdListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ExcludeSouShenCardIdList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ExcludeSouShenCardIdList_ = CommonFields.DefaultInts;

	public const int UnlockDescStrKeyFieldNumber = 7;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouMonsterRefinerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouMonsterRefinerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MaxHp
	{
		get
		{
			return MaxHp_;
		}
		set
		{
			MaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReplaceMonsterRefinerList => ReplaceMonsterRefinerList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExcludeRelicIdList => ExcludeRelicIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExcludeSouShenCardIdList => ExcludeSouShenCardIdList_;

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerInfo(ConfigDataXiyouMonsterRefinerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MaxHp_ = p1.MaxHp_;
		ReplaceMonsterRefinerList_ = p1.ReplaceMonsterRefinerList_.Clone();
		ExcludeRelicIdList_ = p1.ExcludeRelicIdList_.Clone();
		ExcludeSouShenCardIdList_ = p1.ExcludeSouShenCardIdList_.Clone();
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerInfo Clone()
	{
		return new ConfigDataXiyouMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouMonsterRefinerInfo p1)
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
		if (MaxHp != p1.MaxHp)
		{
			return false;
		}
		if (!ReplaceMonsterRefinerList_.Equals(p1.ReplaceMonsterRefinerList_))
		{
			return false;
		}
		if (!ExcludeRelicIdList_.Equals(p1.ExcludeRelicIdList_))
		{
			return false;
		}
		if (!ExcludeSouShenCardIdList_.Equals(p1.ExcludeSouShenCardIdList_))
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (MaxHp != 0)
		{
			num ^= MaxHp.GetHashCode();
		}
		num ^= ReplaceMonsterRefinerList_.GetHashCode();
		num ^= ExcludeRelicIdList_.GetHashCode();
		num ^= ExcludeSouShenCardIdList_.GetHashCode();
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (MaxHp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaxHp);
		}
		ReplaceMonsterRefinerList_.WriteTo(p1, _repeated_ReplaceMonsterRefinerList_codec);
		ExcludeRelicIdList_.WriteTo(p1, _repeated_ExcludeRelicIdList_codec);
		ExcludeSouShenCardIdList_.WriteTo(p1, _repeated_ExcludeSouShenCardIdList_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(UnlockDescStrKey);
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
		if (MaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHp);
		}
		num += ReplaceMonsterRefinerList_.CalculateSize(_repeated_ReplaceMonsterRefinerList_codec);
		num += ExcludeRelicIdList_.CalculateSize(_repeated_ExcludeRelicIdList_codec);
		num += ExcludeSouShenCardIdList_.CalculateSize(_repeated_ExcludeSouShenCardIdList_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouMonsterRefinerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MaxHp != 0)
		{
			MaxHp = p1.MaxHp;
		}
		if (ReplaceMonsterRefinerList_ == CommonFields.DefaultInts)
		{
			ReplaceMonsterRefinerList_ = CommonFields.TempInts;
			ReplaceMonsterRefinerList_.Add(p1.ReplaceMonsterRefinerList_);
			if (ReplaceMonsterRefinerList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ReplaceMonsterRefinerList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ReplaceMonsterRefinerList_.Add(p1.ReplaceMonsterRefinerList_);
		}
		if (ExcludeRelicIdList_ == CommonFields.DefaultInts)
		{
			ExcludeRelicIdList_ = CommonFields.TempInts;
			ExcludeRelicIdList_.Add(p1.ExcludeRelicIdList_);
			if (ExcludeRelicIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludeRelicIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludeRelicIdList_.Add(p1.ExcludeRelicIdList_);
		}
		if (ExcludeSouShenCardIdList_ == CommonFields.DefaultInts)
		{
			ExcludeSouShenCardIdList_ = CommonFields.TempInts;
			ExcludeSouShenCardIdList_.Add(p1.ExcludeSouShenCardIdList_);
			if (ExcludeSouShenCardIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludeSouShenCardIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludeSouShenCardIdList_.Add(p1.ExcludeSouShenCardIdList_);
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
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
				MaxHp = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ReplaceMonsterRefinerList_ == CommonFields.DefaultInts)
				{
					ReplaceMonsterRefinerList_ = CommonFields.TempInts;
					ReplaceMonsterRefinerList_.AddEntriesFrom(p1, _repeated_ReplaceMonsterRefinerList_codec);
					if (ReplaceMonsterRefinerList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ReplaceMonsterRefinerList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ReplaceMonsterRefinerList_.AddEntriesFrom(p1, _repeated_ReplaceMonsterRefinerList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ExcludeRelicIdList_ == CommonFields.DefaultInts)
				{
					ExcludeRelicIdList_ = CommonFields.TempInts;
					ExcludeRelicIdList_.AddEntriesFrom(p1, _repeated_ExcludeRelicIdList_codec);
					if (ExcludeRelicIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludeRelicIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludeRelicIdList_.AddEntriesFrom(p1, _repeated_ExcludeRelicIdList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ExcludeSouShenCardIdList_ == CommonFields.DefaultInts)
				{
					ExcludeSouShenCardIdList_ = CommonFields.TempInts;
					ExcludeSouShenCardIdList_.AddEntriesFrom(p1, _repeated_ExcludeSouShenCardIdList_codec);
					if (ExcludeSouShenCardIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludeSouShenCardIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludeSouShenCardIdList_.AddEntriesFrom(p1, _repeated_ExcludeSouShenCardIdList_codec);
				}
				break;
			case 58u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
