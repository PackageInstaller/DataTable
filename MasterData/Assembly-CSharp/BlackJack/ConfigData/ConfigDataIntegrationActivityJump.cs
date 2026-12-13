using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataIntegrationActivityJump : IMessage<ConfigDataIntegrationActivityJump>, IMessage, IEquatable<ConfigDataIntegrationActivityJump>, IDeepCloneable<ConfigDataIntegrationActivityJump>
{
	private static readonly MessageParser<ConfigDataIntegrationActivityJump> _parser = new MessageParser<ConfigDataIntegrationActivityJump>(() => new ConfigDataIntegrationActivityJump());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MainJumpFieldNumber = 3;

	private static readonly FieldCodec<JumpInfo> _repeated_MainJump_codec = FieldCodec.ForMessage(26u, JumpInfo.Parser);

	private RepeatedField<JumpInfo> MainJump_ = CommonFields.DefaultJumpInfos;

	public const int BottomJumpFieldNumber = 4;

	private static readonly FieldCodec<JumpInfo> _repeated_BottomJump_codec = FieldCodec.ForMessage(34u, JumpInfo.Parser);

	private RepeatedField<JumpInfo> BottomJump_ = CommonFields.DefaultJumpInfos;

	public const int StoreIDFieldNumber = 5;

	private int StoreID_;

	public const int PrefabPathFieldNumber = 6;

	private string PrefabPath_ = "";

	public const int BattleTypeListFieldNumber = 7;

	private static readonly FieldCodec<BattleType> _repeated_BattleTypeList_codec = FieldCodec.ForEnum(58u, (BattleType result) => (int)result, (int result) => (BattleType)result);

	private RepeatedField<BattleType> BattleTypeList_ = CommonFields.DefaultBattleTypes;

	public const int EntrySmallImageFieldNumber = 8;

	private string EntrySmallImage_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataIntegrationActivityJump> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataIntegrationActivityJumpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<JumpInfo> MainJump => MainJump_;

	[DebuggerNonUserCode]
	public RepeatedField<JumpInfo> BottomJump => BottomJump_;

	[DebuggerNonUserCode]
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PrefabPath
	{
		get
		{
			return PrefabPath_;
		}
		set
		{
			PrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BattleType> BattleTypeList => BattleTypeList_;

	[DebuggerNonUserCode]
	public string EntrySmallImage
	{
		get
		{
			return EntrySmallImage_;
		}
		set
		{
			EntrySmallImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityJump()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityJump(ConfigDataIntegrationActivityJump _1)
		: this()
	{
		ID_ = _1.ID_;
		MainJump_ = _1.MainJump_.Clone();
		BottomJump_ = _1.BottomJump_.Clone();
		StoreID_ = _1.StoreID_;
		PrefabPath_ = _1.PrefabPath_;
		BattleTypeList_ = _1.BattleTypeList_.Clone();
		EntrySmallImage_ = _1.EntrySmallImage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityJump Clone()
	{
		return new ConfigDataIntegrationActivityJump(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataIntegrationActivityJump);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataIntegrationActivityJump _1)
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
		if (!MainJump_.Equals(_1.MainJump_))
		{
			return false;
		}
		if (!BottomJump_.Equals(_1.BottomJump_))
		{
			return false;
		}
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (PrefabPath != _1.PrefabPath)
		{
			return false;
		}
		if (!BattleTypeList_.Equals(_1.BattleTypeList_))
		{
			return false;
		}
		if (EntrySmallImage != _1.EntrySmallImage)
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
		num ^= MainJump_.GetHashCode();
		num ^= BottomJump_.GetHashCode();
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
		}
		if (PrefabPath.Length != 0)
		{
			num ^= PrefabPath.GetHashCode();
		}
		num ^= BattleTypeList_.GetHashCode();
		if (EntrySmallImage.Length != 0)
		{
			num ^= EntrySmallImage.GetHashCode();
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
		MainJump_.WriteTo(_1, _repeated_MainJump_codec);
		BottomJump_.WriteTo(_1, _repeated_BottomJump_codec);
		if (StoreID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StoreID);
		}
		if (PrefabPath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(PrefabPath);
		}
		BattleTypeList_.WriteTo(_1, _repeated_BattleTypeList_codec);
		if (EntrySmallImage.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(EntrySmallImage);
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
		num += MainJump_.CalculateSize(_repeated_MainJump_codec);
		num += BottomJump_.CalculateSize(_repeated_BottomJump_codec);
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		if (PrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabPath);
		}
		num += BattleTypeList_.CalculateSize(_repeated_BattleTypeList_codec);
		if (EntrySmallImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EntrySmallImage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataIntegrationActivityJump _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MainJump_ == CommonFields.DefaultJumpInfos)
		{
			MainJump_ = CommonFields.TempJumpInfos;
			MainJump_.Add(_1.MainJump_);
			if (MainJump_.Count != 0)
			{
				CommonFields.TempJumpInfos = new RepeatedField<JumpInfo>();
			}
			else
			{
				MainJump_ = CommonFields.DefaultJumpInfos;
			}
		}
		else
		{
			MainJump_.Add(_1.MainJump_);
		}
		if (BottomJump_ == CommonFields.DefaultJumpInfos)
		{
			BottomJump_ = CommonFields.TempJumpInfos;
			BottomJump_.Add(_1.BottomJump_);
			if (BottomJump_.Count != 0)
			{
				CommonFields.TempJumpInfos = new RepeatedField<JumpInfo>();
			}
			else
			{
				BottomJump_ = CommonFields.DefaultJumpInfos;
			}
		}
		else
		{
			BottomJump_.Add(_1.BottomJump_);
		}
		if (_1.StoreID != 0)
		{
			StoreID = _1.StoreID;
		}
		if (_1.PrefabPath.Length != 0)
		{
			PrefabPath = _1.PrefabPath;
		}
		if (BattleTypeList_ == CommonFields.DefaultBattleTypes)
		{
			BattleTypeList_ = CommonFields.TempBattleTypes;
			BattleTypeList_.Add(_1.BattleTypeList_);
			if (BattleTypeList_.Count != 0)
			{
				CommonFields.TempBattleTypes = new RepeatedField<BattleType>();
			}
			else
			{
				BattleTypeList_ = CommonFields.DefaultBattleTypes;
			}
		}
		else
		{
			BattleTypeList_.Add(_1.BattleTypeList_);
		}
		if (_1.EntrySmallImage.Length != 0)
		{
			EntrySmallImage = _1.EntrySmallImage;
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
				if (MainJump_ == CommonFields.DefaultJumpInfos)
				{
					MainJump_ = CommonFields.TempJumpInfos;
					MainJump_.AddEntriesFrom(_1, _repeated_MainJump_codec);
					if (MainJump_.Count != 0)
					{
						CommonFields.TempJumpInfos = new RepeatedField<JumpInfo>();
					}
					else
					{
						MainJump_ = CommonFields.DefaultJumpInfos;
					}
				}
				else
				{
					MainJump_.AddEntriesFrom(_1, _repeated_MainJump_codec);
				}
				break;
			case 34u:
				if (BottomJump_ == CommonFields.DefaultJumpInfos)
				{
					BottomJump_ = CommonFields.TempJumpInfos;
					BottomJump_.AddEntriesFrom(_1, _repeated_BottomJump_codec);
					if (BottomJump_.Count != 0)
					{
						CommonFields.TempJumpInfos = new RepeatedField<JumpInfo>();
					}
					else
					{
						BottomJump_ = CommonFields.DefaultJumpInfos;
					}
				}
				else
				{
					BottomJump_.AddEntriesFrom(_1, _repeated_BottomJump_codec);
				}
				break;
			case 40u:
				StoreID = _1.ReadInt32();
				break;
			case 50u:
				PrefabPath = string.Intern(_1.ReadString());
				break;
			case 56u:
			case 58u:
				if (BattleTypeList_ == CommonFields.DefaultBattleTypes)
				{
					BattleTypeList_ = CommonFields.TempBattleTypes;
					BattleTypeList_.AddEntriesFrom(_1, _repeated_BattleTypeList_codec);
					if (BattleTypeList_.Count != 0)
					{
						CommonFields.TempBattleTypes = new RepeatedField<BattleType>();
					}
					else
					{
						BattleTypeList_ = CommonFields.DefaultBattleTypes;
					}
				}
				else
				{
					BattleTypeList_.AddEntriesFrom(_1, _repeated_BattleTypeList_codec);
				}
				break;
			case 66u:
				EntrySmallImage = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
