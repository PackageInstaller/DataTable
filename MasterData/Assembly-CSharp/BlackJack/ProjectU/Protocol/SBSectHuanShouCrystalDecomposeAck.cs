using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalDecomposeAck : IMessage<SBSectHuanShouCrystalDecomposeAck>, IMessage, IEquatable<SBSectHuanShouCrystalDecomposeAck>, IDeepCloneable<SBSectHuanShouCrystalDecomposeAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalDecomposeAck> _parser = new MessageParser<SBSectHuanShouCrystalDecomposeAck>(() => new SBSectHuanShouCrystalDecomposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalIdListFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_CrystalIdList_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> CrystalIdList_ = new RepeatedField<long>();

	public const int OutputFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Output_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Output_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalDecomposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(9);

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
	public RepeatedField<long> CrystalIdList => CrystalIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Output => Output_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeAck(SBSectHuanShouCrystalDecomposeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalIdList_ = _1.CrystalIdList_.Clone();
		Output_ = _1.Output_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeAck Clone()
	{
		return new SBSectHuanShouCrystalDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalDecomposeAck _1)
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
		if (!CrystalIdList_.Equals(_1.CrystalIdList_))
		{
			return false;
		}
		if (!Output_.Equals(_1.Output_))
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
		num ^= CrystalIdList_.GetHashCode();
		num ^= Output_.GetHashCode();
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
		CrystalIdList_.WriteTo(_1, _repeated_CrystalIdList_codec);
		Output_.WriteTo(_1, _repeated_Output_codec);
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
		num += CrystalIdList_.CalculateSize(_repeated_CrystalIdList_codec);
		num += Output_.CalculateSize(_repeated_Output_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalDecomposeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			CrystalIdList_.Add(_1.CrystalIdList_);
			Output_.Add(_1.Output_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CrystalIdList_.AddEntriesFrom(_1, _repeated_CrystalIdList_codec);
				break;
			case 26u:
				Output_.AddEntriesFrom(_1, _repeated_Output_codec);
				break;
			}
		}
	}
}
