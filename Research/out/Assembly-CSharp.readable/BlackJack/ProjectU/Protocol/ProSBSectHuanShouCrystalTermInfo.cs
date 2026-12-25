using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalTermInfo : IMessage<ProSBSectHuanShouCrystalTermInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalTermInfo>, IDeepCloneable<ProSBSectHuanShouCrystalTermInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalTermInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalTermInfo>(() => new ProSBSectHuanShouCrystalTermInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdxFieldNumber = 1;

	private int SlotIdx_;

	public const int TermTypeFieldNumber = 2;

	private int TermType_;

	public const int RarityFieldNumber = 3;

	private int Rarity_;

	public const int CachedValueFieldNumber = 4;

	private int CachedValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalTermInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(65);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotIdx
	{
		get
		{
			return SlotIdx_;
		}
		set
		{
			SlotIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TermType
	{
		get
		{
			return TermType_;
		}
		set
		{
			TermType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CachedValue
	{
		get
		{
			return CachedValue_;
		}
		set
		{
			CachedValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalTermInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalTermInfo(ProSBSectHuanShouCrystalTermInfo p1)
		: this()
	{
		SlotIdx_ = p1.SlotIdx_;
		TermType_ = p1.TermType_;
		Rarity_ = p1.Rarity_;
		CachedValue_ = p1.CachedValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalTermInfo Clone()
	{
		return new ProSBSectHuanShouCrystalTermInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouCrystalTermInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalTermInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotIdx != p1.SlotIdx)
		{
			return false;
		}
		if (TermType != p1.TermType)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (CachedValue != p1.CachedValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotIdx != 0)
		{
			num ^= SlotIdx.GetHashCode();
		}
		if (TermType != 0)
		{
			num ^= TermType.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (CachedValue != 0)
		{
			num ^= CachedValue.GetHashCode();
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
		if (SlotIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotIdx);
		}
		if (TermType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TermType);
		}
		if (Rarity != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Rarity);
		}
		if (CachedValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CachedValue);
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
		if (SlotIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIdx);
		}
		if (TermType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TermType);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (CachedValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CachedValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalTermInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotIdx != 0)
			{
				SlotIdx = p1.SlotIdx;
			}
			if (p1.TermType != 0)
			{
				TermType = p1.TermType;
			}
			if (p1.Rarity != 0)
			{
				Rarity = p1.Rarity;
			}
			if (p1.CachedValue != 0)
			{
				CachedValue = p1.CachedValue;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				SlotIdx = p1.ReadInt32();
				break;
			case 16u:
				TermType = p1.ReadInt32();
				break;
			case 24u:
				Rarity = p1.ReadInt32();
				break;
			case 32u:
				CachedValue = p1.ReadInt32();
				break;
			}
		}
	}
}
