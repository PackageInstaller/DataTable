using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeBuildingPlantLevelInfo : IMessage<ConfigDataHomeBuildingPlantLevelInfo>, IMessage, IEquatable<ConfigDataHomeBuildingPlantLevelInfo>, IDeepCloneable<ConfigDataHomeBuildingPlantLevelInfo>
{
	private static readonly MessageParser<ConfigDataHomeBuildingPlantLevelInfo> _parser = new MessageParser<ConfigDataHomeBuildingPlantLevelInfo>(() => new ConfigDataHomeBuildingPlantLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockLandCountFieldNumber = 3;

	private int UnlockLandCount_;

	public const int UnlockSeedsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UnlockSeeds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> UnlockSeeds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeBuildingPlantLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeBuildingPlantLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockLandCount
	{
		get
		{
			return UnlockLandCount_;
		}
		set
		{
			UnlockLandCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockSeeds => UnlockSeeds_;

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingPlantLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingPlantLevelInfo(ConfigDataHomeBuildingPlantLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockLandCount_ = p1.UnlockLandCount_;
		UnlockSeeds_ = p1.UnlockSeeds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingPlantLevelInfo Clone()
	{
		return new ConfigDataHomeBuildingPlantLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeBuildingPlantLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeBuildingPlantLevelInfo p1)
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
		if (UnlockLandCount != p1.UnlockLandCount)
		{
			return false;
		}
		if (!UnlockSeeds_.Equals(p1.UnlockSeeds_))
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
		if (UnlockLandCount != 0)
		{
			num ^= UnlockLandCount.GetHashCode();
		}
		num ^= UnlockSeeds_.GetHashCode();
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
		if (UnlockLandCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockLandCount);
		}
		UnlockSeeds_.WriteTo(p1, _repeated_UnlockSeeds_codec);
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
		if (UnlockLandCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockLandCount);
		}
		num += UnlockSeeds_.CalculateSize(_repeated_UnlockSeeds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeBuildingPlantLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockLandCount != 0)
		{
			UnlockLandCount = p1.UnlockLandCount;
		}
		if (UnlockSeeds_ == CommonFields.DefaultInts)
		{
			UnlockSeeds_ = CommonFields.TempInts;
			UnlockSeeds_.Add(p1.UnlockSeeds_);
			if (UnlockSeeds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockSeeds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockSeeds_.Add(p1.UnlockSeeds_);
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
				UnlockLandCount = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (UnlockSeeds_ == CommonFields.DefaultInts)
				{
					UnlockSeeds_ = CommonFields.TempInts;
					UnlockSeeds_.AddEntriesFrom(p1, _repeated_UnlockSeeds_codec);
					if (UnlockSeeds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockSeeds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockSeeds_.AddEntriesFrom(p1, _repeated_UnlockSeeds_codec);
				}
				break;
			}
		}
	}
}
