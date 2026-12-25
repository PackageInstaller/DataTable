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
	public SBSectHuanShouCrystalDecomposeAck(SBSectHuanShouCrystalDecomposeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalIdList_ = p1.CrystalIdList_.Clone();
		Output_ = p1.Output_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalDecomposeAck Clone()
	{
		return new SBSectHuanShouCrystalDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalDecomposeAck p1)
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
		if (!CrystalIdList_.Equals(p1.CrystalIdList_))
		{
			return false;
		}
		if (!Output_.Equals(p1.Output_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		CrystalIdList_.WriteTo(p1, _repeated_CrystalIdList_codec);
		Output_.WriteTo(p1, _repeated_Output_codec);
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
		num += CrystalIdList_.CalculateSize(_repeated_CrystalIdList_codec);
		num += Output_.CalculateSize(_repeated_Output_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalDecomposeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CrystalIdList_.Add(p1.CrystalIdList_);
			Output_.Add(p1.Output_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CrystalIdList_.AddEntriesFrom(p1, _repeated_CrystalIdList_codec);
				break;
			case 26u:
				Output_.AddEntriesFrom(p1, _repeated_Output_codec);
				break;
			}
		}
	}
}
