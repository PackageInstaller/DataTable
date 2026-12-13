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

	public string MasterName => ConfigDataUtils._0024MGb(MasterStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		BattleCrickets_ = _1.BattleCrickets_.Clone();
		ConstId_ = _1.ConstId_;
		MasterPortrait_ = _1.MasterPortrait_;
		DisplayCricketIndex_ = _1.DisplayCricketIndex_;
		CharSpine_ = _1.CharSpine_;
		Dialog_ = _1.Dialog_;
		MasterStrKey_ = _1.MasterStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMasterNodeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiMasterNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiMasterNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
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
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (!BattleCrickets_.Equals(_1.BattleCrickets_))
		{
			return false;
		}
		if (ConstId != _1.ConstId)
		{
			return false;
		}
		if (MasterPortrait != _1.MasterPortrait)
		{
			return false;
		}
		if (DisplayCricketIndex != _1.DisplayCricketIndex)
		{
			return false;
		}
		if (CharSpine != _1.CharSpine)
		{
			return false;
		}
		if (Dialog != _1.Dialog)
		{
			return false;
		}
		if (MasterStrKey != _1.MasterStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FirstRewardDropId);
		}
		BattleCrickets_.WriteTo(_1, _repeated_BattleCrickets_codec);
		if (ConstId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ConstId);
		}
		if (MasterPortrait.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MasterPortrait);
		}
		if (DisplayCricketIndex != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DisplayCricketIndex);
		}
		if (CharSpine != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CharSpine);
		}
		if (Dialog != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Dialog);
		}
		if (MasterStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(MasterStrKey);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (BattleCrickets_ == CommonFields.DefaultTaiWuXSBattleCricketInfos)
		{
			BattleCrickets_ = CommonFields.TempTaiWuXSBattleCricketInfos;
			BattleCrickets_.Add(_1.BattleCrickets_);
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
			BattleCrickets_.Add(_1.BattleCrickets_);
		}
		if (_1.ConstId != 0)
		{
			ConstId = _1.ConstId;
		}
		if (_1.MasterPortrait.Length != 0)
		{
			MasterPortrait = _1.MasterPortrait;
		}
		if (_1.DisplayCricketIndex != 0)
		{
			DisplayCricketIndex = _1.DisplayCricketIndex;
		}
		if (_1.CharSpine != 0)
		{
			CharSpine = _1.CharSpine;
		}
		if (_1.Dialog != 0)
		{
			Dialog = _1.Dialog;
		}
		if (_1.MasterStrKey.Length != 0)
		{
			MasterStrKey = _1.MasterStrKey;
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
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 34u:
				if (BattleCrickets_ == CommonFields.DefaultTaiWuXSBattleCricketInfos)
				{
					BattleCrickets_ = CommonFields.TempTaiWuXSBattleCricketInfos;
					BattleCrickets_.AddEntriesFrom(_1, _repeated_BattleCrickets_codec);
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
					BattleCrickets_.AddEntriesFrom(_1, _repeated_BattleCrickets_codec);
				}
				break;
			case 40u:
				ConstId = _1.ReadInt32();
				break;
			case 50u:
				MasterPortrait = string.Intern(_1.ReadString());
				break;
			case 56u:
				DisplayCricketIndex = _1.ReadInt32();
				break;
			case 64u:
				CharSpine = _1.ReadInt32();
				break;
			case 72u:
				Dialog = _1.ReadInt32();
				break;
			case 82u:
				MasterStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
