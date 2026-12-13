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
	public SBSectHuanShouCrystalReforgeAck(SBSectHuanShouCrystalReforgeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalInstId_ = _1.CrystalInstId_;
		SlotIdx_ = _1.SlotIdx_;
		ReforgeTerm_ = ((_1.ReforgeTerm_ != null) ? _1.ReforgeTerm_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeAck Clone()
	{
		return new SBSectHuanShouCrystalReforgeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalReforgeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalReforgeAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CrystalInstId != _1.CrystalInstId)
		{
			return false;
		}
		if (SlotIdx != _1.SlotIdx)
		{
			return false;
		}
		if (!object.Equals(ReforgeTerm, _1.ReforgeTerm))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CrystalInstId);
		}
		if (SlotIdx != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotIdx);
		}
		if (ReforgeTerm_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ReforgeTerm);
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
	public void MergeFrom(SBSectHuanShouCrystalReforgeAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CrystalInstId != 0L)
		{
			CrystalInstId = _1.CrystalInstId;
		}
		if (_1.SlotIdx != 0)
		{
			SlotIdx = _1.SlotIdx;
		}
		if (_1.ReforgeTerm_ != null)
		{
			if (ReforgeTerm_ == null)
			{
				ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
			}
			ReforgeTerm.MergeFrom(_1.ReforgeTerm);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CrystalInstId = _1.ReadInt64();
				break;
			case 24u:
				SlotIdx = _1.ReadInt32();
				break;
			case 34u:
				if (ReforgeTerm_ == null)
				{
					ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
				}
				_1.ReadMessage(ReforgeTerm_);
				break;
			}
		}
	}
}
