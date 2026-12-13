using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateGameStartAck : IMessage<TearlessGateGameStartAck>, IMessage, IEquatable<TearlessGateGameStartAck>, IDeepCloneable<TearlessGateGameStartAck>
{
	private static readonly MessageParser<TearlessGateGameStartAck> _parser = new MessageParser<TearlessGateGameStartAck>(() => new TearlessGateGameStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ResultInfosFieldNumber = 2;

	private static readonly FieldCodec<ProTearlessGateCommonResultInfo> _repeated_ResultInfos_codec = FieldCodec.ForMessage(18u, ProTearlessGateCommonResultInfo.Parser);

	private readonly RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos_ = new RepeatedField<ProTearlessGateCommonResultInfo>();

	public const int GameConfIdFieldNumber = 3;

	private int GameConfId_;

	public const int UsedFaBaoListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UsedFaBaoList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UsedFaBaoList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateGameStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(10);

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
	public RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos => ResultInfos_;

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedFaBaoList => UsedFaBaoList_;

	[DebuggerNonUserCode]
	public TearlessGateGameStartAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateGameStartAck(TearlessGateGameStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ResultInfos_ = _1.ResultInfos_.Clone();
		GameConfId_ = _1.GameConfId_;
		UsedFaBaoList_ = _1.UsedFaBaoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateGameStartAck Clone()
	{
		return new TearlessGateGameStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateGameStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateGameStartAck _1)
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
		if (!ResultInfos_.Equals(_1.ResultInfos_))
		{
			return false;
		}
		if (GameConfId != _1.GameConfId)
		{
			return false;
		}
		if (!UsedFaBaoList_.Equals(_1.UsedFaBaoList_))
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
		num ^= ResultInfos_.GetHashCode();
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		num ^= UsedFaBaoList_.GetHashCode();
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
		ResultInfos_.WriteTo(_1, _repeated_ResultInfos_codec);
		if (GameConfId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GameConfId);
		}
		UsedFaBaoList_.WriteTo(_1, _repeated_UsedFaBaoList_codec);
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
		num += ResultInfos_.CalculateSize(_repeated_ResultInfos_codec);
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		num += UsedFaBaoList_.CalculateSize(_repeated_UsedFaBaoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateGameStartAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			ResultInfos_.Add(_1.ResultInfos_);
			if (_1.GameConfId != 0)
			{
				GameConfId = _1.GameConfId;
			}
			UsedFaBaoList_.Add(_1.UsedFaBaoList_);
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
			case 18u:
				ResultInfos_.AddEntriesFrom(_1, _repeated_ResultInfos_codec);
				break;
			case 24u:
				GameConfId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				UsedFaBaoList_.AddEntriesFrom(_1, _repeated_UsedFaBaoList_codec);
				break;
			}
		}
	}
}
