using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalDecomposeReq : IMessage<SBSectHuanShouCrystalDecomposeReq>, IMessage, IEquatable<SBSectHuanShouCrystalDecomposeReq>, IDeepCloneable<SBSectHuanShouCrystalDecomposeReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalDecomposeReq> _parser = new MessageParser<SBSectHuanShouCrystalDecomposeReq>(() => new SBSectHuanShouCrystalDecomposeReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalIdListFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_CrystalIdList_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> CrystalIdList_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalDecomposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<long> CrystalIdList => CrystalIdList_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeReq(SBSectHuanShouCrystalDecomposeReq p1)
		: this()
	{
		CrystalIdList_ = p1.CrystalIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeReq Clone()
	{
		return new SBSectHuanShouCrystalDecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalDecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalDecomposeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CrystalIdList_.Equals(p1.CrystalIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CrystalIdList_.GetHashCode();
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
		CrystalIdList_.WriteTo(p1, _repeated_CrystalIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CrystalIdList_.CalculateSize(_repeated_CrystalIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalDecomposeReq p1)
	{
		if (p1 != null)
		{
			CrystalIdList_.Add(p1.CrystalIdList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CrystalIdList_.AddEntriesFrom(p1, _repeated_CrystalIdList_codec);
			}
		}
	}
}
