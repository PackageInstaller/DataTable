using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeHalfPartInfo : IMessage<ConfigDataAbysslChallengeHalfPartInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeHalfPartInfo>, IDeepCloneable<ConfigDataAbysslChallengeHalfPartInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeHalfPartInfo> _parser = new MessageParser<ConfigDataAbysslChallengeHalfPartInfo>(() => new ConfigDataAbysslChallengeHalfPartInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsFirstHalfFieldNumber = 3;

	private bool IsFirstHalf_;

	public const int FirstHalfBattleGroupIdFieldNumber = 4;

	private int FirstHalfBattleGroupId_;

	public const int FirstHalfRandomEffectGroupIdFieldNumber = 5;

	private int FirstHalfRandomEffectGroupId_;

	public const int FirstHalfPassDropIdFieldNumber = 6;

	private int FirstHalfPassDropId_;

	public const int SecondHalfBattleIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_SecondHalfBattleIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> SecondHalfBattleIds_ = CommonFields.DefaultInts;

	public const int SecondHalfFormationMaxFieldNumber = 8;

	private int SecondHalfFormationMax_;

	public const int SecondHalfSignNumFieldNumber = 9;

	private int SecondHalfSignNum_;

	public const int SecondHalfCarrerNumFieldNumber = 10;

	private int SecondHalfCarrerNum_;

	public const int SecondHalfPosEffectIdFieldNumber = 11;

	private int SecondHalfPosEffectId_;

	public const int FirstHalfBufDescStrKeyFieldNumber = 12;

	private string FirstHalfBufDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeHalfPartInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeHalfPartInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsFirstHalf
	{
		get
		{
			return IsFirstHalf_;
		}
		set
		{
			IsFirstHalf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstHalfBattleGroupId
	{
		get
		{
			return FirstHalfBattleGroupId_;
		}
		set
		{
			FirstHalfBattleGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstHalfRandomEffectGroupId
	{
		get
		{
			return FirstHalfRandomEffectGroupId_;
		}
		set
		{
			FirstHalfRandomEffectGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstHalfPassDropId
	{
		get
		{
			return FirstHalfPassDropId_;
		}
		set
		{
			FirstHalfPassDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SecondHalfBattleIds => SecondHalfBattleIds_;

	[DebuggerNonUserCode]
	public int SecondHalfFormationMax
	{
		get
		{
			return SecondHalfFormationMax_;
		}
		set
		{
			SecondHalfFormationMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondHalfSignNum
	{
		get
		{
			return SecondHalfSignNum_;
		}
		set
		{
			SecondHalfSignNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondHalfCarrerNum
	{
		get
		{
			return SecondHalfCarrerNum_;
		}
		set
		{
			SecondHalfCarrerNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondHalfPosEffectId
	{
		get
		{
			return SecondHalfPosEffectId_;
		}
		set
		{
			SecondHalfPosEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FirstHalfBufDescStrKey
	{
		get
		{
			return FirstHalfBufDescStrKey_;
		}
		set
		{
			FirstHalfBufDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FirstHalfBufDesc => ConfigDataUtils._0024Shb(FirstHalfBufDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeHalfPartInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeHalfPartInfo(ConfigDataAbysslChallengeHalfPartInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsFirstHalf_ = p1.IsFirstHalf_;
		FirstHalfBattleGroupId_ = p1.FirstHalfBattleGroupId_;
		FirstHalfRandomEffectGroupId_ = p1.FirstHalfRandomEffectGroupId_;
		FirstHalfPassDropId_ = p1.FirstHalfPassDropId_;
		SecondHalfBattleIds_ = p1.SecondHalfBattleIds_.Clone();
		SecondHalfFormationMax_ = p1.SecondHalfFormationMax_;
		SecondHalfSignNum_ = p1.SecondHalfSignNum_;
		SecondHalfCarrerNum_ = p1.SecondHalfCarrerNum_;
		SecondHalfPosEffectId_ = p1.SecondHalfPosEffectId_;
		FirstHalfBufDescStrKey_ = p1.FirstHalfBufDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeHalfPartInfo Clone()
	{
		return new ConfigDataAbysslChallengeHalfPartInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeHalfPartInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeHalfPartInfo p1)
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
		if (IsFirstHalf != p1.IsFirstHalf)
		{
			return false;
		}
		if (FirstHalfBattleGroupId != p1.FirstHalfBattleGroupId)
		{
			return false;
		}
		if (FirstHalfRandomEffectGroupId != p1.FirstHalfRandomEffectGroupId)
		{
			return false;
		}
		if (FirstHalfPassDropId != p1.FirstHalfPassDropId)
		{
			return false;
		}
		if (!SecondHalfBattleIds_.Equals(p1.SecondHalfBattleIds_))
		{
			return false;
		}
		if (SecondHalfFormationMax != p1.SecondHalfFormationMax)
		{
			return false;
		}
		if (SecondHalfSignNum != p1.SecondHalfSignNum)
		{
			return false;
		}
		if (SecondHalfCarrerNum != p1.SecondHalfCarrerNum)
		{
			return false;
		}
		if (SecondHalfPosEffectId != p1.SecondHalfPosEffectId)
		{
			return false;
		}
		if (FirstHalfBufDescStrKey != p1.FirstHalfBufDescStrKey)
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
		if (IsFirstHalf)
		{
			num ^= IsFirstHalf.GetHashCode();
		}
		if (FirstHalfBattleGroupId != 0)
		{
			num ^= FirstHalfBattleGroupId.GetHashCode();
		}
		if (FirstHalfRandomEffectGroupId != 0)
		{
			num ^= FirstHalfRandomEffectGroupId.GetHashCode();
		}
		if (FirstHalfPassDropId != 0)
		{
			num ^= FirstHalfPassDropId.GetHashCode();
		}
		num ^= SecondHalfBattleIds_.GetHashCode();
		if (SecondHalfFormationMax != 0)
		{
			num ^= SecondHalfFormationMax.GetHashCode();
		}
		if (SecondHalfSignNum != 0)
		{
			num ^= SecondHalfSignNum.GetHashCode();
		}
		if (SecondHalfCarrerNum != 0)
		{
			num ^= SecondHalfCarrerNum.GetHashCode();
		}
		if (SecondHalfPosEffectId != 0)
		{
			num ^= SecondHalfPosEffectId.GetHashCode();
		}
		if (FirstHalfBufDescStrKey.Length != 0)
		{
			num ^= FirstHalfBufDescStrKey.GetHashCode();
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
		if (IsFirstHalf)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFirstHalf);
		}
		if (FirstHalfBattleGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstHalfBattleGroupId);
		}
		if (FirstHalfRandomEffectGroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FirstHalfRandomEffectGroupId);
		}
		if (FirstHalfPassDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FirstHalfPassDropId);
		}
		SecondHalfBattleIds_.WriteTo(p1, _repeated_SecondHalfBattleIds_codec);
		if (SecondHalfFormationMax != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SecondHalfFormationMax);
		}
		if (SecondHalfSignNum != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SecondHalfSignNum);
		}
		if (SecondHalfCarrerNum != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SecondHalfCarrerNum);
		}
		if (SecondHalfPosEffectId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SecondHalfPosEffectId);
		}
		if (FirstHalfBufDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(FirstHalfBufDescStrKey);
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
		if (IsFirstHalf)
		{
			num += 2;
		}
		if (FirstHalfBattleGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstHalfBattleGroupId);
		}
		if (FirstHalfRandomEffectGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstHalfRandomEffectGroupId);
		}
		if (FirstHalfPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstHalfPassDropId);
		}
		num += SecondHalfBattleIds_.CalculateSize(_repeated_SecondHalfBattleIds_codec);
		if (SecondHalfFormationMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfFormationMax);
		}
		if (SecondHalfSignNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfSignNum);
		}
		if (SecondHalfCarrerNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfCarrerNum);
		}
		if (SecondHalfPosEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfPosEffectId);
		}
		if (FirstHalfBufDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FirstHalfBufDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeHalfPartInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsFirstHalf)
		{
			IsFirstHalf = p1.IsFirstHalf;
		}
		if (p1.FirstHalfBattleGroupId != 0)
		{
			FirstHalfBattleGroupId = p1.FirstHalfBattleGroupId;
		}
		if (p1.FirstHalfRandomEffectGroupId != 0)
		{
			FirstHalfRandomEffectGroupId = p1.FirstHalfRandomEffectGroupId;
		}
		if (p1.FirstHalfPassDropId != 0)
		{
			FirstHalfPassDropId = p1.FirstHalfPassDropId;
		}
		if (SecondHalfBattleIds_ == CommonFields.DefaultInts)
		{
			SecondHalfBattleIds_ = CommonFields.TempInts;
			SecondHalfBattleIds_.Add(p1.SecondHalfBattleIds_);
			if (SecondHalfBattleIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SecondHalfBattleIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SecondHalfBattleIds_.Add(p1.SecondHalfBattleIds_);
		}
		if (p1.SecondHalfFormationMax != 0)
		{
			SecondHalfFormationMax = p1.SecondHalfFormationMax;
		}
		if (p1.SecondHalfSignNum != 0)
		{
			SecondHalfSignNum = p1.SecondHalfSignNum;
		}
		if (p1.SecondHalfCarrerNum != 0)
		{
			SecondHalfCarrerNum = p1.SecondHalfCarrerNum;
		}
		if (p1.SecondHalfPosEffectId != 0)
		{
			SecondHalfPosEffectId = p1.SecondHalfPosEffectId;
		}
		if (p1.FirstHalfBufDescStrKey.Length != 0)
		{
			FirstHalfBufDescStrKey = p1.FirstHalfBufDescStrKey;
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
				IsFirstHalf = p1.ReadBool();
				break;
			case 32u:
				FirstHalfBattleGroupId = p1.ReadInt32();
				break;
			case 40u:
				FirstHalfRandomEffectGroupId = p1.ReadInt32();
				break;
			case 48u:
				FirstHalfPassDropId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (SecondHalfBattleIds_ == CommonFields.DefaultInts)
				{
					SecondHalfBattleIds_ = CommonFields.TempInts;
					SecondHalfBattleIds_.AddEntriesFrom(p1, _repeated_SecondHalfBattleIds_codec);
					if (SecondHalfBattleIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SecondHalfBattleIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SecondHalfBattleIds_.AddEntriesFrom(p1, _repeated_SecondHalfBattleIds_codec);
				}
				break;
			case 64u:
				SecondHalfFormationMax = p1.ReadInt32();
				break;
			case 72u:
				SecondHalfSignNum = p1.ReadInt32();
				break;
			case 80u:
				SecondHalfCarrerNum = p1.ReadInt32();
				break;
			case 88u:
				SecondHalfPosEffectId = p1.ReadInt32();
				break;
			case 98u:
				FirstHalfBufDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
