using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiBattleCalcResult : IMessage<ProTaiWuXiShuaiBattleCalcResult>, IMessage, IEquatable<ProTaiWuXiShuaiBattleCalcResult>, IDeepCloneable<ProTaiWuXiShuaiBattleCalcResult>
{
	private static readonly MessageParser<ProTaiWuXiShuaiBattleCalcResult> _parser = new MessageParser<ProTaiWuXiShuaiBattleCalcResult>(() => new ProTaiWuXiShuaiBattleCalcResult());

	private UnknownFieldSet _unknownFields;

	public const int SettlementResultFieldNumber = 1;

	private ProTaiWuXiShuaiBattleSettlementResult SettlementResult_;

	public const int SelfCricketUidsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_SelfCricketUids_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> SelfCricketUids_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiBattleCalcResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementResult SettlementResult
	{
		get
		{
			return SettlementResult_;
		}
		set
		{
			SettlementResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SelfCricketUids => SelfCricketUids_;

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleCalcResult()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleCalcResult(ProTaiWuXiShuaiBattleCalcResult p1)
		: this()
	{
		SettlementResult_ = ((p1.SettlementResult_ != null) ? p1.SettlementResult_.Clone() : null);
		SelfCricketUids_ = p1.SelfCricketUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleCalcResult Clone()
	{
		return new ProTaiWuXiShuaiBattleCalcResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiBattleCalcResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleCalcResult p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SettlementResult, p1.SettlementResult))
		{
			return false;
		}
		if (!SelfCricketUids_.Equals(p1.SelfCricketUids_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SettlementResult_ != null)
		{
			num ^= SettlementResult.GetHashCode();
		}
		num ^= SelfCricketUids_.GetHashCode();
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
		if (SettlementResult_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SettlementResult);
		}
		SelfCricketUids_.WriteTo(p1, _repeated_SelfCricketUids_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SettlementResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SettlementResult);
		}
		num += SelfCricketUids_.CalculateSize(_repeated_SelfCricketUids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiBattleCalcResult p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SettlementResult_ != null)
		{
			if (SettlementResult_ == null)
			{
				SettlementResult_ = new ProTaiWuXiShuaiBattleSettlementResult();
			}
			SettlementResult.MergeFrom(p1.SettlementResult);
		}
		SelfCricketUids_.Add(p1.SelfCricketUids_);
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
			case 10u:
				if (SettlementResult_ == null)
				{
					SettlementResult_ = new ProTaiWuXiShuaiBattleSettlementResult();
				}
				p1.ReadMessage(SettlementResult_);
				break;
			case 16u:
			case 18u:
				SelfCricketUids_.AddEntriesFrom(p1, _repeated_SelfCricketUids_codec);
				break;
			}
		}
	}
}
