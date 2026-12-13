using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalReforgeConfirmReq : IMessage<SBSectHuanShouCrystalReforgeConfirmReq>, IMessage, IEquatable<SBSectHuanShouCrystalReforgeConfirmReq>, IDeepCloneable<SBSectHuanShouCrystalReforgeConfirmReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalReforgeConfirmReq> _parser = new MessageParser<SBSectHuanShouCrystalReforgeConfirmReq>(() => new SBSectHuanShouCrystalReforgeConfirmReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalInstIdFieldNumber = 1;

	private long CrystalInstId_;

	public const int AcceptedFieldNumber = 2;

	private bool Accepted_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalReforgeConfirmReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(6);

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
	public bool Accepted
	{
		get
		{
			return Accepted_;
		}
		set
		{
			Accepted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeConfirmReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeConfirmReq(SBSectHuanShouCrystalReforgeConfirmReq _1)
		: this()
	{
		CrystalInstId_ = _1.CrystalInstId_;
		Accepted_ = _1.Accepted_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeConfirmReq Clone()
	{
		return new SBSectHuanShouCrystalReforgeConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalReforgeConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalReforgeConfirmReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CrystalInstId != _1.CrystalInstId)
		{
			return false;
		}
		if (Accepted != _1.Accepted)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (Accepted)
		{
			num ^= Accepted.GetHashCode();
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
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(CrystalInstId);
		}
		if (Accepted)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Accepted);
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
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (Accepted)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalReforgeConfirmReq _1)
	{
		if (_1 != null)
		{
			if (_1.CrystalInstId != 0L)
			{
				CrystalInstId = _1.CrystalInstId;
			}
			if (_1.Accepted)
			{
				Accepted = _1.Accepted;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				CrystalInstId = _1.ReadInt64();
				break;
			case 16u:
				Accepted = _1.ReadBool();
				break;
			}
		}
	}
}
