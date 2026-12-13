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
	public SBSectHuanShouCrystalDecomposeReq(SBSectHuanShouCrystalDecomposeReq _1)
		: this()
	{
		CrystalIdList_ = _1.CrystalIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeReq Clone()
	{
		return new SBSectHuanShouCrystalDecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalDecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalDecomposeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CrystalIdList_.Equals(_1.CrystalIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		CrystalIdList_.WriteTo(_1, _repeated_CrystalIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(SBSectHuanShouCrystalDecomposeReq _1)
	{
		if (_1 != null)
		{
			CrystalIdList_.Add(_1.CrystalIdList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CrystalIdList_.AddEntriesFrom(_1, _repeated_CrystalIdList_codec);
			}
		}
	}
}
