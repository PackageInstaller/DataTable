using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameCommentInfo : IMessage<ConfigDataSimulationGameCommentInfo>, IMessage, IEquatable<ConfigDataSimulationGameCommentInfo>, IDeepCloneable<ConfigDataSimulationGameCommentInfo>
{
	private static readonly MessageParser<ConfigDataSimulationGameCommentInfo> _parser = new MessageParser<ConfigDataSimulationGameCommentInfo>(() => new ConfigDataSimulationGameCommentInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<SGUnLockCond> _repeated_UnlockConds_codec = FieldCodec.ForMessage(26u, SGUnLockCond.Parser);

	private RepeatedField<SGUnLockCond> UnlockConds_ = CommonFields.DefaultSGUnLockConds;

	public const int RewardInComeFieldNumber = 4;

	private int RewardInCome_;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameCommentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameCommentInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SGUnLockCond> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int RewardInCome
	{
		get
		{
			return RewardInCome_;
		}
		set
		{
			RewardInCome_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameCommentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameCommentInfo(ConfigDataSimulationGameCommentInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		RewardInCome_ = _1.RewardInCome_;
		CharId_ = _1.CharId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameCommentInfo Clone()
	{
		return new ConfigDataSimulationGameCommentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameCommentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameCommentInfo _1)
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
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (RewardInCome != _1.RewardInCome)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (RewardInCome != 0)
		{
			num ^= RewardInCome.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (RewardInCome != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardInCome);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (RewardInCome != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardInCome);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameCommentInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockConds_ = CommonFields.TempSGUnLockConds;
			UnlockConds_.Add(_1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultSGUnLockConds;
			}
		}
		else
		{
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.RewardInCome != 0)
		{
			RewardInCome = _1.RewardInCome;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockConds_ = CommonFields.TempSGUnLockConds;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultSGUnLockConds;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				RewardInCome = _1.ReadInt32();
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
