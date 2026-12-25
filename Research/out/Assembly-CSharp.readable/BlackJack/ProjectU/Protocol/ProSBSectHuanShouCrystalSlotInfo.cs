using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalSlotInfo : IMessage<ProSBSectHuanShouCrystalSlotInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalSlotInfo>, IDeepCloneable<ProSBSectHuanShouCrystalSlotInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalSlotInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalSlotInfo>(() => new ProSBSectHuanShouCrystalSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdxFieldNumber = 1;

	private int SlotIdx_;

	public const int CrystalInfoFieldNumber = 2;

	private ProSBSectHuanShouCrystalInfo CrystalInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(66);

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
	public ProSBSectHuanShouCrystalInfo CrystalInfo
	{
		get
		{
			return CrystalInfo_;
		}
		set
		{
			CrystalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalSlotInfo(ProSBSectHuanShouCrystalSlotInfo p1)
		: this()
	{
		SlotIdx_ = p1.SlotIdx_;
		CrystalInfo_ = ((p1.CrystalInfo_ != null) ? p1.CrystalInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalSlotInfo Clone()
	{
		return new ProSBSectHuanShouCrystalSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouCrystalSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalSlotInfo p1)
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
		if (!object.Equals(CrystalInfo, p1.CrystalInfo))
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
		if (CrystalInfo_ != null)
		{
			num ^= CrystalInfo.GetHashCode();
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
		if (CrystalInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CrystalInfo);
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
		if (CrystalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CrystalInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SlotIdx != 0)
		{
			SlotIdx = p1.SlotIdx;
		}
		if (p1.CrystalInfo_ != null)
		{
			if (CrystalInfo_ == null)
			{
				CrystalInfo_ = new ProSBSectHuanShouCrystalInfo();
			}
			CrystalInfo.MergeFrom(p1.CrystalInfo);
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
				SlotIdx = p1.ReadInt32();
				break;
			case 18u:
				if (CrystalInfo_ == null)
				{
					CrystalInfo_ = new ProSBSectHuanShouCrystalInfo();
				}
				p1.ReadMessage(CrystalInfo_);
				break;
			}
		}
	}
}
