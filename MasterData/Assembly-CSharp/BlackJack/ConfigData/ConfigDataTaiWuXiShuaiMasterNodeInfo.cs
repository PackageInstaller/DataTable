using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiMasterNodeInfo : IMessage<ConfigDataTaiWuXiShuaiMasterNodeInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiMasterNodeInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiMasterNodeInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiMasterNodeInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiMasterNodeInfo>(() => new ConfigDataTaiWuXiShuaiMasterNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FirstRewardDropIdFieldNumber = 3;

	private int FirstRewardDropId_;

	public const int BattleCricketsFieldNumber = 4;

	private static readonly FieldCodec<TaiWuXSBattleCricketInfo> _repeated_BattleCrickets_codec = FieldCodec.ForMessage(34u, TaiWuXSBattleCricketInfo.Parser);

	private RepeatedField<TaiWuXSBattleCricketInfo> BattleCrickets_ = CommonFields.DefaultTaiWuXSBattleCricketInfos;

	public const int ConstIdFieldNumber = 5;

	private int ConstId_;

	public const int MasterPortraitFieldNumber = 6;

	private string MasterPortrait_ = "";

	public const int DisplayCricketIndexFieldNumber = 7;

	private int DisplayCricketIndex_;

	public const int CharSpineFieldNumber = 8;

	private int CharSpine_;

	public const int DialogFieldNumber = 9;

	private int Dialog_;

	public const int MasterStrKeyFieldNumber = 10;

	private string MasterStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiMasterNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiMasterNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSBattleCricketInfo> BattleCrickets => BattleCrickets_;

	[DebuggerNonUserCode]
	public int ConstId
	{
		get
		{
			return ConstId_;
		}
		set
		{
			ConstId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MasterPortrait
	{
		get
		{
			return MasterPortrait_;
		}
		set
		{
			MasterPortrait_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DisplayCricketIndex
	{
		get
		{
			return DisplayCricketIndex_;
		}
		set
		{
			DisplayCricketIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharSpine
	{
		get
		{
			return CharSpine_;
		}
		set
		{
			CharSpine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Dialog
	{
		get
		{
			return Dialog_;
		}
		set
		{
			Dialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MasterStrKey
	{
		get
		{
			return MasterStrKey_;
		}
		set
		{
			MasterStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MasterName => ConfigDataUtils._0024Shb(MasterStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		BattleCrickets_ = p1.BattleCrickets_.Clone();
		ConstId_ = p1.ConstId_;
		MasterPortrait_ = p1.MasterPortrait_;
		DisplayCricketIndex_ = p1.DisplayCricketIndex_;
		CharSpine_ = p1.CharSpine_;
		Dialog_ = p1.Dialog_;
		MasterStrKey_ = p1.MasterStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiMasterNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiMasterNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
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
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (!BattleCrickets_.Equals(p1.BattleCrickets_))
		{
			return false;
		}
		if (ConstId != p1.ConstId)
		{
			return false;
		}
		if (MasterPortrait != p1.MasterPortrait)
		{
			return false;
		}
		if (DisplayCricketIndex != p1.DisplayCricketIndex)
		{
			return false;
		}
		if (CharSpine != p1.CharSpine)
		{
			return false;
		}
		if (Dialog != p1.Dialog)
		{
			return false;
		}
		if (MasterStrKey != p1.MasterStrKey)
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
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		num ^= BattleCrickets_.GetHashCode();
		if (ConstId != 0)
		{
			num ^= ConstId.GetHashCode();
		}
		if (MasterPortrait.Length != 0)
		{
			num ^= MasterPortrait.GetHashCode();
		}
		if (DisplayCricketIndex != 0)
		{
			num ^= DisplayCricketIndex.GetHashCode();
		}
		if (CharSpine != 0)
		{
			num ^= CharSpine.GetHashCode();
		}
		if (Dialog != 0)
		{
			num ^= Dialog.GetHashCode();
		}
		if (MasterStrKey.Length != 0)
		{
			num ^= MasterStrKey.GetHashCode();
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
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FirstRewardDropId);
		}
		BattleCrickets_.WriteTo(p1, _repeated_BattleCrickets_codec);
		if (ConstId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ConstId);
		}
		if (MasterPortrait.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(MasterPortrait);
		}
		if (DisplayCricketIndex != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DisplayCricketIndex);
		}
		if (CharSpine != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharSpine);
		}
		if (Dialog != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Dialog);
		}
		if (MasterStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(MasterStrKey);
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
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		num += BattleCrickets_.CalculateSize(_repeated_BattleCrickets_codec);
		if (ConstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConstId);
		}
		if (MasterPortrait.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MasterPortrait);
		}
		if (DisplayCricketIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplayCricketIndex);
		}
		if (CharSpine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharSpine);
		}
		if (Dialog != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dialog);
		}
		if (MasterStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MasterStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (BattleCrickets_ == CommonFields.DefaultTaiWuXSBattleCricketInfos)
		{
			BattleCrickets_ = CommonFields.TempTaiWuXSBattleCricketInfos;
			BattleCrickets_.Add(p1.BattleCrickets_);
			if (BattleCrickets_.Count != 0)
			{
				CommonFields.TempTaiWuXSBattleCricketInfos = new RepeatedField<TaiWuXSBattleCricketInfo>();
			}
			else
			{
				BattleCrickets_ = CommonFields.DefaultTaiWuXSBattleCricketInfos;
			}
		}
		else
		{
			BattleCrickets_.Add(p1.BattleCrickets_);
		}
		if (p1.ConstId != 0)
		{
			ConstId = p1.ConstId;
		}
		if (p1.MasterPortrait.Length != 0)
		{
			MasterPortrait = p1.MasterPortrait;
		}
		if (p1.DisplayCricketIndex != 0)
		{
			DisplayCricketIndex = p1.DisplayCricketIndex;
		}
		if (p1.CharSpine != 0)
		{
			CharSpine = p1.CharSpine;
		}
		if (p1.Dialog != 0)
		{
			Dialog = p1.Dialog;
		}
		if (p1.MasterStrKey.Length != 0)
		{
			MasterStrKey = p1.MasterStrKey;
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
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 34u:
				if (BattleCrickets_ == CommonFields.DefaultTaiWuXSBattleCricketInfos)
				{
					BattleCrickets_ = CommonFields.TempTaiWuXSBattleCricketInfos;
					BattleCrickets_.AddEntriesFrom(p1, _repeated_BattleCrickets_codec);
					if (BattleCrickets_.Count != 0)
					{
						CommonFields.TempTaiWuXSBattleCricketInfos = new RepeatedField<TaiWuXSBattleCricketInfo>();
					}
					else
					{
						BattleCrickets_ = CommonFields.DefaultTaiWuXSBattleCricketInfos;
					}
				}
				else
				{
					BattleCrickets_.AddEntriesFrom(p1, _repeated_BattleCrickets_codec);
				}
				break;
			case 40u:
				ConstId = p1.ReadInt32();
				break;
			case 50u:
				MasterPortrait = string.Intern(p1.ReadString());
				break;
			case 56u:
				DisplayCricketIndex = p1.ReadInt32();
				break;
			case 64u:
				CharSpine = p1.ReadInt32();
				break;
			case 72u:
				Dialog = p1.ReadInt32();
				break;
			case 82u:
				MasterStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
