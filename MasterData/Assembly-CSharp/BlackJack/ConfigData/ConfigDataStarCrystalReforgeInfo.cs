using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStarCrystalReforgeInfo : IMessage<ConfigDataStarCrystalReforgeInfo>, IMessage, IEquatable<ConfigDataStarCrystalReforgeInfo>, IDeepCloneable<ConfigDataStarCrystalReforgeInfo>
{
	private static readonly MessageParser<ConfigDataStarCrystalReforgeInfo> _parser = new MessageParser<ConfigDataStarCrystalReforgeInfo>(() => new ConfigDataStarCrystalReforgeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ReforgeInfosFieldNumber = 3;

	private static readonly FieldCodec<StarCrystalReforgeLinkInfo> _repeated_ReforgeInfos_codec = FieldCodec.ForMessage(26u, StarCrystalReforgeLinkInfo.Parser);

	private RepeatedField<StarCrystalReforgeLinkInfo> ReforgeInfos_ = CommonFields.DefaultStarCrystalReforgeLinkInfos;

	public const int ConsumeItemIDFieldNumber = 4;

	private int ConsumeItemID_;

	public const int ConsumeItemNumFieldNumber = 5;

	private int ConsumeItemNum_;

	public const int SupportLevelsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SupportLevels_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> SupportLevels_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStarCrystalReforgeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStarCrystalReforgeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<StarCrystalReforgeLinkInfo> ReforgeInfos => ReforgeInfos_;

	[DebuggerNonUserCode]
	public int ConsumeItemID
	{
		get
		{
			return ConsumeItemID_;
		}
		set
		{
			ConsumeItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConsumeItemNum
	{
		get
		{
			return ConsumeItemNum_;
		}
		set
		{
			ConsumeItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SupportLevels => SupportLevels_;

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalReforgeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalReforgeInfo(ConfigDataStarCrystalReforgeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ReforgeInfos_ = _1.ReforgeInfos_.Clone();
		ConsumeItemID_ = _1.ConsumeItemID_;
		ConsumeItemNum_ = _1.ConsumeItemNum_;
		SupportLevels_ = _1.SupportLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalReforgeInfo Clone()
	{
		return new ConfigDataStarCrystalReforgeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStarCrystalReforgeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarCrystalReforgeInfo _1)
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
		if (!ReforgeInfos_.Equals(_1.ReforgeInfos_))
		{
			return false;
		}
		if (ConsumeItemID != _1.ConsumeItemID)
		{
			return false;
		}
		if (ConsumeItemNum != _1.ConsumeItemNum)
		{
			return false;
		}
		if (!SupportLevels_.Equals(_1.SupportLevels_))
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
		num ^= ReforgeInfos_.GetHashCode();
		if (ConsumeItemID != 0)
		{
			num ^= ConsumeItemID.GetHashCode();
		}
		if (ConsumeItemNum != 0)
		{
			num ^= ConsumeItemNum.GetHashCode();
		}
		num ^= SupportLevels_.GetHashCode();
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
		ReforgeInfos_.WriteTo(_1, _repeated_ReforgeInfos_codec);
		if (ConsumeItemID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ConsumeItemID);
		}
		if (ConsumeItemNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ConsumeItemNum);
		}
		SupportLevels_.WriteTo(_1, _repeated_SupportLevels_codec);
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
		num += ReforgeInfos_.CalculateSize(_repeated_ReforgeInfos_codec);
		if (ConsumeItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeItemID);
		}
		if (ConsumeItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeItemNum);
		}
		num += SupportLevels_.CalculateSize(_repeated_SupportLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStarCrystalReforgeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ReforgeInfos_ == CommonFields.DefaultStarCrystalReforgeLinkInfos)
		{
			ReforgeInfos_ = CommonFields.TempStarCrystalReforgeLinkInfos;
			ReforgeInfos_.Add(_1.ReforgeInfos_);
			if (ReforgeInfos_.Count != 0)
			{
				CommonFields.TempStarCrystalReforgeLinkInfos = new RepeatedField<StarCrystalReforgeLinkInfo>();
			}
			else
			{
				ReforgeInfos_ = CommonFields.DefaultStarCrystalReforgeLinkInfos;
			}
		}
		else
		{
			ReforgeInfos_.Add(_1.ReforgeInfos_);
		}
		if (_1.ConsumeItemID != 0)
		{
			ConsumeItemID = _1.ConsumeItemID;
		}
		if (_1.ConsumeItemNum != 0)
		{
			ConsumeItemNum = _1.ConsumeItemNum;
		}
		if (SupportLevels_ == CommonFields.DefaultInts)
		{
			SupportLevels_ = CommonFields.TempInts;
			SupportLevels_.Add(_1.SupportLevels_);
			if (SupportLevels_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SupportLevels_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SupportLevels_.Add(_1.SupportLevels_);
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
				if (ReforgeInfos_ == CommonFields.DefaultStarCrystalReforgeLinkInfos)
				{
					ReforgeInfos_ = CommonFields.TempStarCrystalReforgeLinkInfos;
					ReforgeInfos_.AddEntriesFrom(_1, _repeated_ReforgeInfos_codec);
					if (ReforgeInfos_.Count != 0)
					{
						CommonFields.TempStarCrystalReforgeLinkInfos = new RepeatedField<StarCrystalReforgeLinkInfo>();
					}
					else
					{
						ReforgeInfos_ = CommonFields.DefaultStarCrystalReforgeLinkInfos;
					}
				}
				else
				{
					ReforgeInfos_.AddEntriesFrom(_1, _repeated_ReforgeInfos_codec);
				}
				break;
			case 32u:
				ConsumeItemID = _1.ReadInt32();
				break;
			case 40u:
				ConsumeItemNum = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (SupportLevels_ == CommonFields.DefaultInts)
				{
					SupportLevels_ = CommonFields.TempInts;
					SupportLevels_.AddEntriesFrom(_1, _repeated_SupportLevels_codec);
					if (SupportLevels_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SupportLevels_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SupportLevels_.AddEntriesFrom(_1, _repeated_SupportLevels_codec);
				}
				break;
			}
		}
	}
}
