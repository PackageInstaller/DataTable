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
	public ProBagItemInfo(ProBagItemInfo p1)
		: this()
	{
		ItemType_ = p1.ItemType_;
		ID_ = p1.ID_;
		Count_ = p1.Count_;
		IsLocked_ = p1.IsLocked_;
		SoulInfo_ = ((p1.SoulInfo_ != null) ? p1.SoulInfo_.Clone() : null);
		InstanceInfo_ = ((p1.InstanceInfo_ != null) ? p1.InstanceInfo_.Clone() : null);
		SBSectHuanShouCrystalInfo_ = ((p1.SBSectHuanShouCrystalInfo_ != null) ? p1.SBSectHuanShouCrystalInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo Clone()
	{
		return new ProBagItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBagItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBagItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (IsLocked != p1.IsLocked)
		{
			return false;
		}
		if (!object.Equals(SoulInfo, p1.SoulInfo))
		{
			return false;
		}
		if (!object.Equals(InstanceInfo, p1.InstanceInfo))
		{
			return false;
		}
		if (!object.Equals(SBSectHuanShouCrystalInfo, p1.SBSectHuanShouCrystalInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ItemType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemType);
		}
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
		}
		if (IsLocked)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsLocked);
		}
		if (SoulInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(SoulInfo);
		}
		if (InstanceInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(InstanceInfo);
		}
		if (SBSectHuanShouCrystalInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(SBSectHuanShouCrystalInfo);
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
	public void MergeFrom(ProBagItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ItemType != 0)
		{
			ItemType = p1.ItemType;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Count != 0)
		{
			Count = p1.Count;
		}
		if (p1.IsLocked)
		{
			IsLocked = p1.IsLocked;
		}
		if (p1.SoulInfo_ != null)
		{
			if (SoulInfo_ == null)
			{
				SoulInfo_ = new ProSoulItemInfo();
			}
			SoulInfo.MergeFrom(p1.SoulInfo);
		}
		if (p1.InstanceInfo_ != null)
		{
			if (InstanceInfo_ == null)
			{
				InstanceInfo_ = new ProInstanceBagItemInfo();
			}
			InstanceInfo.MergeFrom(p1.InstanceInfo);
		}
		if (p1.SBSectHuanShouCrystalInfo_ != null)
		{
			if (SBSectHuanShouCrystalInfo_ == null)
			{
				SBSectHuanShouCrystalInfo_ = new ProSBSectHuanShouCrystalItemInfo();
			}
			SBSectHuanShouCrystalInfo.MergeFrom(p1.SBSectHuanShouCrystalInfo);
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
			case 8u:
				ItemType = p1.ReadInt32();
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Count = p1.ReadInt32();
				break;
			case 32u:
				IsLocked = p1.ReadBool();
				break;
			case 42u:
				if (SoulInfo_ == null)
				{
					SoulInfo_ = new ProSoulItemInfo();
				}
				p1.ReadMessage(SoulInfo_);
				break;
			case 50u:
				if (InstanceInfo_ == null)
				{
					InstanceInfo_ = new ProInstanceBagItemInfo();
				}
				p1.ReadMessage(InstanceInfo_);
				break;
			case 58u:
				if (SBSectHuanShouCrystalInfo_ == null)
				{
					SBSectHuanShouCrystalInfo_ = new ProSBSectHuanShouCrystalItemInfo();
				}
				p1.ReadMessage(SBSectHuanShouCrystalInfo_);
				break;
			}
		}
	}
}
