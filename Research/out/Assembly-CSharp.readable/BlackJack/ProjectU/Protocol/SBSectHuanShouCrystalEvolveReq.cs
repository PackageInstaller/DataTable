using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalEvolveReq : IMessage<SBSectHuanShouCrystalEvolveReq>, IMessage, IEquatable<SBSectHuanShouCrystalEvolveReq>, IDeepCloneable<SBSectHuanShouCrystalEvolveReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalEvolveReq> _parser = new MessageParser<SBSectHuanShouCrystalEvolveReq>(() => new SBSectHuanShouCrystalEvolveReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalInstIdFieldNumber = 1;

	private long CrystalInstId_;

	public const int RemoveTermTypesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RemoveTermTypes_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RemoveTermTypes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalEvolveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<int> RemoveTermTypes => RemoveTermTypes_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveReq(SBSectHuanShouCrystalEvolveReq p1)
		: this()
	{
		CrystalInstId_ = p1.CrystalInstId_;
		RemoveTermTypes_ = p1.RemoveTermTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveReq Clone()
	{
		return new SBSectHuanShouCrystalEvolveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalEvolveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalEvolveReq p1)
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
		if (!RemoveTermTypes_.Equals(p1.RemoveTermTypes_))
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
		num ^= RemoveTermTypes_.GetHashCode();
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
		RemoveTermTypes_.WriteTo(p1, _repeated_RemoveTermTypes_codec);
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
		num += RemoveTermTypes_.CalculateSize(_repeated_RemoveTermTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalEvolveReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			RemoveTermTypes_.Add(p1.RemoveTermTypes_);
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
			case 18u:
				RemoveTermTypes_.AddEntriesFrom(p1, _repeated_RemoveTermTypes_codec);
				break;
			}
		}
	}
}
