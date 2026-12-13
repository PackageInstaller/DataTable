using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBagItemInfo : IMessage<ProBagItemInfo>, IMessage, IEquatable<ProBagItemInfo>, IDeepCloneable<ProBagItemInfo>
{
	private static readonly MessageParser<ProBagItemInfo> _parser = new MessageParser<ProBagItemInfo>(() => new ProBagItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private int ItemType_;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int IsLockedFieldNumber = 4;

	private bool IsLocked_;

	public const int SoulInfoFieldNumber = 5;

	private ProSoulItemInfo SoulInfo_;

	public const int InstanceInfoFieldNumber = 6;

	private ProInstanceBagItemInfo InstanceInfo_;

	public const int SBSectHuanShouCrystalInfoFieldNumber = 7;

	private ProSBSectHuanShouCrystalItemInfo SBSectHuanShouCrystalInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBagItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(60);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLocked
	{
		get
		{
			return IsLocked_;
		}
		set
		{
			IsLocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSoulItemInfo SoulInfo
	{
		get
		{
			return SoulInfo_;
		}
		set
		{
			SoulInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProInstanceBagItemInfo InstanceInfo
	{
		get
		{
			return InstanceInfo_;
		}
		set
		{
			InstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalItemInfo SBSectHuanShouCrystalInfo
	{
		get
		{
			return SBSectHuanShouCrystalInfo_;
		}
		set
		{
			SBSectHuanShouCrystalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo(ProBagItemInfo _1)
		: this()
	{
		ItemType_ = _1.ItemType_;
		ID_ = _1.ID_;
		Count_ = _1.Count_;
		IsLocked_ = _1.IsLocked_;
		SoulInfo_ = ((_1.SoulInfo_ != null) ? _1.SoulInfo_.Clone() : null);
		InstanceInfo_ = ((_1.InstanceInfo_ != null) ? _1.InstanceInfo_.Clone() : null);
		SBSectHuanShouCrystalInfo_ = ((_1.SBSectHuanShouCrystalInfo_ != null) ? _1.SBSectHuanShouCrystalInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo Clone()
	{
		return new ProBagItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBagItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBagItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (IsLocked != _1.IsLocked)
		{
			return false;
		}
		if (!object.Equals(SoulInfo, _1.SoulInfo))
		{
			return false;
		}
		if (!object.Equals(InstanceInfo, _1.InstanceInfo))
		{
			return false;
		}
		if (!object.Equals(SBSectHuanShouCrystalInfo, _1.SBSectHuanShouCrystalInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemType != 0)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (IsLocked)
		{
			num ^= IsLocked.GetHashCode();
		}
		if (SoulInfo_ != null)
		{
			num ^= SoulInfo.GetHashCode();
		}
		if (InstanceInfo_ != null)
		{
			num ^= InstanceInfo.GetHashCode();
		}
		if (SBSectHuanShouCrystalInfo_ != null)
		{
			num ^= SBSectHuanShouCrystalInfo.GetHashCode();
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
		if (ItemType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemType);
		}
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		if (IsLocked)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsLocked);
		}
		if (SoulInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(SoulInfo);
		}
		if (InstanceInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(InstanceInfo);
		}
		if (SBSectHuanShouCrystalInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(SBSectHuanShouCrystalInfo);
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
		if (ItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemType);
		}
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (IsLocked)
		{
			num += 2;
		}
		if (SoulInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SoulInfo);
		}
		if (InstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InstanceInfo);
		}
		if (SBSectHuanShouCrystalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SBSectHuanShouCrystalInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBagItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ItemType != 0)
		{
			ItemType = _1.ItemType;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Count != 0)
		{
			Count = _1.Count;
		}
		if (_1.IsLocked)
		{
			IsLocked = _1.IsLocked;
		}
		if (_1.SoulInfo_ != null)
		{
			if (SoulInfo_ == null)
			{
				SoulInfo_ = new ProSoulItemInfo();
			}
			SoulInfo.MergeFrom(_1.SoulInfo);
		}
		if (_1.InstanceInfo_ != null)
		{
			if (InstanceInfo_ == null)
			{
				InstanceInfo_ = new ProInstanceBagItemInfo();
			}
			InstanceInfo.MergeFrom(_1.InstanceInfo);
		}
		if (_1.SBSectHuanShouCrystalInfo_ != null)
		{
			if (SBSectHuanShouCrystalInfo_ == null)
			{
				SBSectHuanShouCrystalInfo_ = new ProSBSectHuanShouCrystalItemInfo();
			}
			SBSectHuanShouCrystalInfo.MergeFrom(_1.SBSectHuanShouCrystalInfo);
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
			case 8u:
				ItemType = _1.ReadInt32();
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Count = _1.ReadInt32();
				break;
			case 32u:
				IsLocked = _1.ReadBool();
				break;
			case 42u:
				if (SoulInfo_ == null)
				{
					SoulInfo_ = new ProSoulItemInfo();
				}
				_1.ReadMessage(SoulInfo_);
				break;
			case 50u:
				if (InstanceInfo_ == null)
				{
					InstanceInfo_ = new ProInstanceBagItemInfo();
				}
				_1.ReadMessage(InstanceInfo_);
				break;
			case 58u:
				if (SBSectHuanShouCrystalInfo_ == null)
				{
					SBSectHuanShouCrystalInfo_ = new ProSBSectHuanShouCrystalItemInfo();
				}
				_1.ReadMessage(SBSectHuanShouCrystalInfo_);
				break;
			}
		}
	}
}
