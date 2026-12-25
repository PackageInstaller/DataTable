using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalReforgeAck : IMessage<SBSectHuanShouCrystalReforgeAck>, IMessage, IEquatable<SBSectHuanShouCrystalReforgeAck>, IDeepCloneable<SBSectHuanShouCrystalReforgeAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalReforgeAck> _parser = new MessageParser<SBSectHuanShouCrystalReforgeAck>(() => new SBSectHuanShouCrystalReforgeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalInstIdFieldNumber = 2;

	private long CrystalInstId_;

	public const int SlotIdxFieldNumber = 3;

	private int SlotIdx_;

	public const int ReforgeTermFieldNumber = 4;

	private ProSBSectHuanShouCrystalTermInfo ReforgeTerm_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalReforgeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProSBSectHuanShouCrystalTermInfo ReforgeTerm
	{
		get
		{
			return ReforgeTerm_;
		}
		set
		{
			ReforgeTerm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeAck(SBSectHuanShouCrystalReforgeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalInstId_ = p1.CrystalInstId_;
		SlotIdx_ = p1.SlotIdx_;
		ReforgeTerm_ = ((p1.ReforgeTerm_ != null) ? p1.ReforgeTerm_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeAck Clone()
	{
		return new SBSectHuanShouCrystalReforgeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalReforgeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalReforgeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CrystalInstId != p1.CrystalInstId)
		{
			return false;
		}
		if (SlotIdx != p1.SlotIdx)
		{
			return false;
		}
		if (!object.Equals(ReforgeTerm, p1.ReforgeTerm))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (SlotIdx != 0)
		{
			num ^= SlotIdx.GetHashCode();
		}
		if (ReforgeTerm_ != null)
		{
			num ^= ReforgeTerm.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CrystalInstId);
		}
		if (SlotIdx != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SlotIdx);
		}
		if (ReforgeTerm_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ReforgeTerm);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (SlotIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIdx);
		}
		if (ReforgeTerm_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ReforgeTerm);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalReforgeAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CrystalInstId != 0L)
		{
			CrystalInstId = p1.CrystalInstId;
		}
		if (p1.SlotIdx != 0)
		{
			SlotIdx = p1.SlotIdx;
		}
		if (p1.ReforgeTerm_ != null)
		{
			if (ReforgeTerm_ == null)
			{
				ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
			}
			ReforgeTerm.MergeFrom(p1.ReforgeTerm);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CrystalInstId = p1.ReadInt64();
				break;
			case 24u:
				SlotIdx = p1.ReadInt32();
				break;
			case 34u:
				if (ReforgeTerm_ == null)
				{
					ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
				}
				p1.ReadMessage(ReforgeTerm_);
				break;
			}
		}
	}
}
