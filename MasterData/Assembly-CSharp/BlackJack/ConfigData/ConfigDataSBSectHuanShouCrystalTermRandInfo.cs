using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalTermRandInfo : IMessage<ConfigDataSBSectHuanShouCrystalTermRandInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalTermRandInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalTermRandInfo>
{
	public Dictionary<int, int> m_rarityweightDict = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalTermRandInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalTermRandInfo>(() => new ConfigDataSBSectHuanShouCrystalTermRandInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WeightListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_WeightList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> WeightList_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalTermRandInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalTermRandInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> WeightList => WeightList_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermRandInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermRandInfo(ConfigDataSBSectHuanShouCrystalTermRandInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		WeightList_ = _1.WeightList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermRandInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermRandInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalTermRandInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermRandInfo _1)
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
		if (!WeightList_.Equals(_1.WeightList_))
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
		num ^= WeightList_.GetHashCode();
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
		WeightList_.WriteTo(_1, _repeated_WeightList_codec);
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
		num += WeightList_.CalculateSize(_repeated_WeightList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermRandInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (WeightList_ == CommonFields.DefaultInts)
		{
			WeightList_ = CommonFields.TempInts;
			WeightList_.Add(_1.WeightList_);
			if (WeightList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeightList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeightList_.Add(_1.WeightList_);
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
			case 26u:
				if (WeightList_ == CommonFields.DefaultInts)
				{
					WeightList_ = CommonFields.TempInts;
					WeightList_.AddEntriesFrom(_1, _repeated_WeightList_codec);
					if (WeightList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeightList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeightList_.AddEntriesFrom(_1, _repeated_WeightList_codec);
				}
				break;
			}
		}
	}
}
