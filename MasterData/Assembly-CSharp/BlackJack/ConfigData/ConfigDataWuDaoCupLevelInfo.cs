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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo(ConfigDataWuDaoCupLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SectId_ = _1.SectId_;
		Difficulty_ = _1.Difficulty_;
		Prosperity_ = _1.Prosperity_;
		BattleSceneId_ = _1.BattleSceneId_;
		AffixList_ = _1.AffixList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupLevelInfo Clone()
	{
		return new ConfigDataWuDaoCupLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWuDaoCupLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupLevelInfo _1)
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
		if (SectId != _1.SectId)
		{
			return false;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (Prosperity != _1.Prosperity)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!AffixList_.Equals(_1.AffixList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SectId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectId);
		}
		if (Difficulty != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Difficulty);
		}
		if (Prosperity != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Prosperity);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
		}
		AffixList_.WriteTo(_1, _repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataWuDaoCupLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SectId != 0)
		{
			SectId = _1.SectId;
		}
		if (_1.Difficulty != 0)
		{
			Difficulty = _1.Difficulty;
		}
		if (_1.Prosperity != 0)
		{
			Prosperity = _1.Prosperity;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (AffixList_ == CommonFields.DefaultInts)
		{
			AffixList_ = CommonFields.TempInts;
			AffixList_.Add(_1.AffixList_);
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
			AffixList_.Add(_1.AffixList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				SectId = _1.ReadInt32();
				break;
			case 32u:
				Difficulty = _1.ReadInt32();
				break;
			case 40u:
				Prosperity = _1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (AffixList_ == CommonFields.DefaultInts)
				{
					AffixList_ = CommonFields.TempInts;
					AffixList_.AddEntriesFrom(_1, _repeated_AffixList_codec);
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
					AffixList_.AddEntriesFrom(_1, _repeated_AffixList_codec);
				}
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
