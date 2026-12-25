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
	public SBSectHuanShouCrystalReforgeConfirmReq(SBSectHuanShouCrystalReforgeConfirmReq p1)
		: this()
	{
		CrystalInstId_ = p1.CrystalInstId_;
		Accepted_ = p1.Accepted_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalReforgeConfirmReq Clone()
	{
		return new SBSectHuanShouCrystalReforgeConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalReforgeConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalReforgeConfirmReq p1)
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
		if (Accepted != p1.Accepted)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(CrystalInstId);
		}
		if (Accepted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Accepted);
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
	public void MergeFrom(SBSectHuanShouCrystalReforgeConfirmReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			if (p1.Accepted)
			{
				Accepted = p1.Accepted;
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
				Accepted = p1.ReadBool();
				break;
			}
		}
	}
}
