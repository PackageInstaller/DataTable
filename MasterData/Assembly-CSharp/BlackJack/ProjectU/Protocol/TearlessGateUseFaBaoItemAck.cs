using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateUseFaBaoItemAck : IMessage<TearlessGateUseFaBaoItemAck>, IMessage, IEquatable<TearlessGateUseFaBaoItemAck>, IDeepCloneable<TearlessGateUseFaBaoItemAck>
{
	private static readonly MessageParser<TearlessGateUseFaBaoItemAck> _parser = new MessageParser<TearlessGateUseFaBaoItemAck>(() => new TearlessGateUseFaBaoItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FaBaoIdFieldNumber = 2;

	private int FaBaoId_;

	public const int PosFieldNumber = 3;

	private ProGrid2D Pos_;

	public const int EnergyCostFieldNumber = 4;

	private int EnergyCost_;

	public const int ResultInfosFieldNumber = 5;

	private static readonly FieldCodec<ProTearlessGateCommonResultInfo> _repeated_ResultInfos_codec = FieldCodec.ForMessage(42u, ProTearlessGateCommonResultInfo.Parser);

	private readonly RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos_ = new RepeatedField<ProTearlessGateCommonResultInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateUseFaBaoItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(69);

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
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos => ResultInfos_;

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemAck(TearlessGateUseFaBaoItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FaBaoId_ = _1.FaBaoId_;
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		EnergyCost_ = _1.EnergyCost_;
		ResultInfos_ = _1.ResultInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemAck Clone()
	{
		return new TearlessGateUseFaBaoItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateUseFaBaoItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateUseFaBaoItemAck _1)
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
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		if (EnergyCost != _1.EnergyCost)
		{
			return false;
		}
		if (!ResultInfos_.Equals(_1.ResultInfos_))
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
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		num ^= ResultInfos_.GetHashCode();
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
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FaBaoId);
		}
		if (Pos_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Pos);
		}
		if (EnergyCost != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EnergyCost);
		}
		ResultInfos_.WriteTo(_1, _repeated_ResultInfos_codec);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		num += ResultInfos_.CalculateSize(_repeated_ResultInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateUseFaBaoItemAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.FaBaoId != 0)
		{
			FaBaoId = _1.FaBaoId;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		if (_1.EnergyCost != 0)
		{
			EnergyCost = _1.EnergyCost;
		}
		ResultInfos_.Add(_1.ResultInfos_);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				FaBaoId = _1.ReadInt32();
				break;
			case 26u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 32u:
				EnergyCost = _1.ReadInt32();
				break;
			case 42u:
				ResultInfos_.AddEntriesFrom(_1, _repeated_ResultInfos_codec);
				break;
			}
		}
	}
}
