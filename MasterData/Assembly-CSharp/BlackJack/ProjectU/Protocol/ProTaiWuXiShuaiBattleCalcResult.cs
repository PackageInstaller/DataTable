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
	public ProTaiWuXiShuaiBattleCalcResult(ProTaiWuXiShuaiBattleCalcResult _1)
		: this()
	{
		SettlementResult_ = ((_1.SettlementResult_ != null) ? _1.SettlementResult_.Clone() : null);
		SelfCricketUids_ = _1.SelfCricketUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleCalcResult Clone()
	{
		return new ProTaiWuXiShuaiBattleCalcResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiBattleCalcResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleCalcResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SettlementResult, _1.SettlementResult))
		{
			return false;
		}
		if (!SelfCricketUids_.Equals(_1.SelfCricketUids_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SettlementResult_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SettlementResult);
		}
		SelfCricketUids_.WriteTo(_1, _repeated_SelfCricketUids_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTaiWuXiShuaiBattleCalcResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SettlementResult_ != null)
		{
			if (SettlementResult_ == null)
			{
				SettlementResult_ = new ProTaiWuXiShuaiBattleSettlementResult();
			}
			SettlementResult.MergeFrom(_1.SettlementResult);
		}
		SelfCricketUids_.Add(_1.SelfCricketUids_);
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
			case 10u:
				if (SettlementResult_ == null)
				{
					SettlementResult_ = new ProTaiWuXiShuaiBattleSettlementResult();
				}
				_1.ReadMessage(SettlementResult_);
				break;
			case 16u:
			case 18u:
				SelfCricketUids_.AddEntriesFrom(_1, _repeated_SelfCricketUids_codec);
				break;
			}
		}
	}
}
