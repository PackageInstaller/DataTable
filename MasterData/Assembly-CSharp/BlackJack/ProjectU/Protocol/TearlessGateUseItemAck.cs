using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateUseItemAck : IMessage<TearlessGateUseItemAck>, IMessage, IEquatable<TearlessGateUseItemAck>, IDeepCloneable<TearlessGateUseItemAck>
{
	private static readonly MessageParser<TearlessGateUseItemAck> _parser = new MessageParser<TearlessGateUseItemAck>(() => new TearlessGateUseItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ItemIdFieldNumber = 2;

	private int ItemId_;

	public const int PosFieldNumber = 3;

	private ProGrid2D Pos_;

	public const int ResultInfosFieldNumber = 5;

	private static readonly FieldCodec<ProTearlessGateCommonResultInfo> _repeated_ResultInfos_codec = FieldCodec.ForMessage(42u, ProTearlessGateCommonResultInfo.Parser);

	private readonly RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos_ = new RepeatedField<ProTearlessGateCommonResultInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateUseItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(54);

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
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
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
	public RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos => ResultInfos_;

	[DebuggerNonUserCode]
	public TearlessGateUseItemAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateUseItemAck(TearlessGateUseItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ItemId_ = _1.ItemId_;
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		ResultInfos_ = _1.ResultInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateUseItemAck Clone()
	{
		return new TearlessGateUseItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateUseItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateUseItemAck _1)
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
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (!object.Equals(Pos, _1.Pos))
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ItemId);
		}
		if (Pos_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Pos);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		num += ResultInfos_.CalculateSize(_repeated_ResultInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateUseItemAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ItemId != 0)
		{
			ItemId = _1.ItemId;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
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
				ItemId = _1.ReadInt32();
				break;
			case 26u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 42u:
				ResultInfos_.AddEntriesFrom(_1, _repeated_ResultInfos_codec);
				break;
			}
		}
	}
}
