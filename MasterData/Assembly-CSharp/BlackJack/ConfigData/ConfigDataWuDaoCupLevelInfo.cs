using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWuDaoCupLevelInfo : IMessage<ConfigDataWuDaoCupLevelInfo>, IMessage, IEquatable<ConfigDataWuDaoCupLevelInfo>, IDeepCloneable<ConfigDataWuDaoCupLevelInfo>
{
	private static readonly MessageParser<ConfigDataWuDaoCupLevelInfo> _parser = new MessageParser<ConfigDataWuDaoCupLevelInfo>(() => new ConfigDataWuDaoCupLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectIdFieldNumber = 3;

	private int SectId_;

	public const int DifficultyFieldNumber = 4;

	private int Difficulty_;

	public const int ProsperityFieldNumber = 5;

	private int Prosperity_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	public const int AffixListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AffixList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> AffixList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWuDaoCupLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWuDaoCupLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SectId
	{
		get
		{
			return SectId_;
		}
		set
		{
			SectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Prosperity
	{
		get
		{
			return Prosperity_;
		}
		set
		{
			Prosperity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixList => AffixList_;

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo(ConfigDataWuDaoCupLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SectId_ = p1.SectId_;
		Difficulty_ = p1.Difficulty_;
		Prosperity_ = p1.Prosperity_;
		BattleSceneId_ = p1.BattleSceneId_;
		AffixList_ = p1.AffixList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo Clone()
	{
		return new ConfigDataWuDaoCupLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWuDaoCupLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupLevelInfo p1)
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
		if (SectId != p1.SectId)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (Prosperity != p1.Prosperity)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!AffixList_.Equals(p1.AffixList_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (SectId != 0)
		{
			num ^= SectId.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (Prosperity != 0)
		{
			num ^= Prosperity.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= AffixList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (SectId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectId);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Difficulty);
		}
		if (Prosperity != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Prosperity);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
		}
		AffixList_.WriteTo(p1, _repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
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
		if (SectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectId);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (Prosperity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Prosperity);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += AffixList_.CalculateSize(_repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWuDaoCupLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SectId != 0)
		{
			SectId = p1.SectId;
		}
		if (p1.Difficulty != 0)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.Prosperity != 0)
		{
			Prosperity = p1.Prosperity;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (AffixList_ == CommonFields.DefaultInts)
		{
			AffixList_ = CommonFields.TempInts;
			AffixList_.Add(p1.AffixList_);
			if (AffixList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixList_.Add(p1.AffixList_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				SectId = p1.ReadInt32();
				break;
			case 32u:
				Difficulty = p1.ReadInt32();
				break;
			case 40u:
				Prosperity = p1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (AffixList_ == CommonFields.DefaultInts)
				{
					AffixList_ = CommonFields.TempInts;
					AffixList_.AddEntriesFrom(p1, _repeated_AffixList_codec);
					if (AffixList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixList_.AddEntriesFrom(p1, _repeated_AffixList_codec);
				}
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
