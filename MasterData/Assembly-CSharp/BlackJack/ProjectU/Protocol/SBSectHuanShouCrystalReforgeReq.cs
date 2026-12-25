using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalReforgeReq : IMessage<SBSectHuanShouCrystalReforgeReq>, IMessage, IEquatable<SBSectHuanShouCrystalReforgeReq>, IDeepCloneable<SBSectHuanShouCrystalReforgeReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalReforgeReq> _parser = new MessageParser<SBSectHuanShouCrystalReforgeReq>(() => new SBSectHuanShouCrystalReforgeReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalInstIdFieldNumber = 1;

	private long CrystalInstId_;

	public const int SlotIdxFieldNumber = 2;

	private int SlotIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalReforgeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long CrystalInstId
	{
		get
		{
			return CrystalInstId_;
		}
		set
		{
			CrystalInstId_ = value;
		}
	}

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
	public SBSectHuanShouCrystalReforgeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeReq(SBSectHuanShouCrystalReforgeReq p1)
		: this()
	{
		CrystalInstId_ = p1.CrystalInstId_;
		SlotIdx_ = p1.SlotIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeReq Clone()
	{
		return new SBSectHuanShouCrystalReforgeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalReforgeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalReforgeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CrystalInstId != p1.CrystalInstId)
		{
			return false;
		}
		if (SlotIdx != p1.SlotIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (SlotIdx != 0)
		{
			num ^= SlotIdx.GetHashCode();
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
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(CrystalInstId);
		}
		if (SlotIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SlotIdx);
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
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (SlotIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalReforgeReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			if (p1.SlotIdx != 0)
			{
				SlotIdx = p1.SlotIdx;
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
				CrystalInstId = p1.ReadInt64();
				break;
			case 16u:
				SlotIdx = p1.ReadInt32();
				break;
			}
		}
	}
}
