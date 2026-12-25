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
	public ConfigDataStarCrystalReforgeInfo(ConfigDataStarCrystalReforgeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ReforgeInfos_ = p1.ReforgeInfos_.Clone();
		ConsumeItemID_ = p1.ConsumeItemID_;
		ConsumeItemNum_ = p1.ConsumeItemNum_;
		SupportLevels_ = p1.SupportLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalReforgeInfo Clone()
	{
		return new ConfigDataStarCrystalReforgeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStarCrystalReforgeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarCrystalReforgeInfo p1)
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
		if (!ReforgeInfos_.Equals(p1.ReforgeInfos_))
		{
			return false;
		}
		if (ConsumeItemID != p1.ConsumeItemID)
		{
			return false;
		}
		if (ConsumeItemNum != p1.ConsumeItemNum)
		{
			return false;
		}
		if (!SupportLevels_.Equals(p1.SupportLevels_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		ReforgeInfos_.WriteTo(p1, _repeated_ReforgeInfos_codec);
		if (ConsumeItemID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ConsumeItemID);
		}
		if (ConsumeItemNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ConsumeItemNum);
		}
		SupportLevels_.WriteTo(p1, _repeated_SupportLevels_codec);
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
	public void MergeFrom(ConfigDataStarCrystalReforgeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ReforgeInfos_ == CommonFields.DefaultStarCrystalReforgeLinkInfos)
		{
			ReforgeInfos_ = CommonFields.TempStarCrystalReforgeLinkInfos;
			ReforgeInfos_.Add(p1.ReforgeInfos_);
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
			ReforgeInfos_.Add(p1.ReforgeInfos_);
		}
		if (p1.ConsumeItemID != 0)
		{
			ConsumeItemID = p1.ConsumeItemID;
		}
		if (p1.ConsumeItemNum != 0)
		{
			ConsumeItemNum = p1.ConsumeItemNum;
		}
		if (SupportLevels_ == CommonFields.DefaultInts)
		{
			SupportLevels_ = CommonFields.TempInts;
			SupportLevels_.Add(p1.SupportLevels_);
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
			SupportLevels_.Add(p1.SupportLevels_);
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
			case 26u:
				if (ReforgeInfos_ == CommonFields.DefaultStarCrystalReforgeLinkInfos)
				{
					ReforgeInfos_ = CommonFields.TempStarCrystalReforgeLinkInfos;
					ReforgeInfos_.AddEntriesFrom(p1, _repeated_ReforgeInfos_codec);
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
					ReforgeInfos_.AddEntriesFrom(p1, _repeated_ReforgeInfos_codec);
				}
				break;
			case 32u:
				ConsumeItemID = p1.ReadInt32();
				break;
			case 40u:
				ConsumeItemNum = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (SupportLevels_ == CommonFields.DefaultInts)
				{
					SupportLevels_ = CommonFields.TempInts;
					SupportLevels_.AddEntriesFrom(p1, _repeated_SupportLevels_codec);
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
					SupportLevels_.AddEntriesFrom(p1, _repeated_SupportLevels_codec);
				}
				break;
			}
		}
	}
}
