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
	public SBSectHuanShouCrystalEvolveReq(SBSectHuanShouCrystalEvolveReq _1)
		: this()
	{
		CrystalInstId_ = _1.CrystalInstId_;
		RemoveTermTypes_ = _1.RemoveTermTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveReq Clone()
	{
		return new SBSectHuanShouCrystalEvolveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalEvolveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalEvolveReq _1)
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
		if (!RemoveTermTypes_.Equals(_1.RemoveTermTypes_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(CrystalInstId);
		}
		RemoveTermTypes_.WriteTo(_1, _repeated_RemoveTermTypes_codec);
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
		num += RemoveTermTypes_.CalculateSize(_repeated_RemoveTermTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalEvolveReq _1)
	{
		if (_1 != null)
		{
			if (_1.CrystalInstId != 0L)
			{
				CrystalInstId = _1.CrystalInstId;
			}
			RemoveTermTypes_.Add(_1.RemoveTermTypes_);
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
			case 18u:
				RemoveTermTypes_.AddEntriesFrom(_1, _repeated_RemoveTermTypes_codec);
				break;
			}
		}
	}
}
