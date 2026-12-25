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
	public TearlessGateUseFaBaoItemAck(TearlessGateUseFaBaoItemAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FaBaoId_ = p1.FaBaoId_;
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		EnergyCost_ = p1.EnergyCost_;
		ResultInfos_ = p1.ResultInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemAck Clone()
	{
		return new TearlessGateUseFaBaoItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateUseFaBaoItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateUseFaBaoItemAck p1)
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
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		if (EnergyCost != p1.EnergyCost)
		{
			return false;
		}
		if (!ResultInfos_.Equals(p1.ResultInfos_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FaBaoId);
		}
		if (Pos_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Pos);
		}
		if (EnergyCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EnergyCost);
		}
		ResultInfos_.WriteTo(p1, _repeated_ResultInfos_codec);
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
	public void MergeFrom(TearlessGateUseFaBaoItemAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		if (p1.EnergyCost != 0)
		{
			EnergyCost = p1.EnergyCost;
		}
		ResultInfos_.Add(p1.ResultInfos_);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				FaBaoId = p1.ReadInt32();
				break;
			case 26u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 32u:
				EnergyCost = p1.ReadInt32();
				break;
			case 42u:
				ResultInfos_.AddEntriesFrom(p1, _repeated_ResultInfos_codec);
				break;
			}
		}
	}
}
