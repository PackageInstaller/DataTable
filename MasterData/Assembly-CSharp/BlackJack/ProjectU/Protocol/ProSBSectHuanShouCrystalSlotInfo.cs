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
	public ProSBSectHuanShouCrystalSlotInfo(ProSBSectHuanShouCrystalSlotInfo _1)
		: this()
	{
		SlotIdx_ = _1.SlotIdx_;
		CrystalInfo_ = ((_1.CrystalInfo_ != null) ? _1.CrystalInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalSlotInfo Clone()
	{
		return new ProSBSectHuanShouCrystalSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouCrystalSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalSlotInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SlotIdx != _1.SlotIdx)
		{
			return false;
		}
		if (!object.Equals(CrystalInfo, _1.CrystalInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SlotIdx);
		}
		if (CrystalInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(CrystalInfo);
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
	public void MergeFrom(ProSBSectHuanShouCrystalSlotInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SlotIdx != 0)
		{
			SlotIdx = _1.SlotIdx;
		}
		if (_1.CrystalInfo_ != null)
		{
			if (CrystalInfo_ == null)
			{
				CrystalInfo_ = new ProSBSectHuanShouCrystalInfo();
			}
			CrystalInfo.MergeFrom(_1.CrystalInfo);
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
				SlotIdx = _1.ReadInt32();
				break;
			case 18u:
				if (CrystalInfo_ == null)
				{
					CrystalInfo_ = new ProSBSectHuanShouCrystalInfo();
				}
				_1.ReadMessage(CrystalInfo_);
				break;
			}
		}
	}
}
