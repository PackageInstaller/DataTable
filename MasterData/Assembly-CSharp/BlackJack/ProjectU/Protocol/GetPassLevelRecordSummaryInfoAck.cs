using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetPassLevelRecordSummaryInfoAck : IMessage<GetPassLevelRecordSummaryInfoAck>, IMessage, IEquatable<GetPassLevelRecordSummaryInfoAck>, IDeepCloneable<GetPassLevelRecordSummaryInfoAck>
{
	private static readonly MessageParser<GetPassLevelRecordSummaryInfoAck> _parser = new MessageParser<GetPassLevelRecordSummaryInfoAck>(() => new GetPassLevelRecordSummaryInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleTypeFieldNumber = 2;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int SummaryInfoListFieldNumber = 4;

	private static readonly FieldCodec<ProPassLevelRecordSummaryInfo> _repeated_SummaryInfoList_codec = FieldCodec.ForMessage(34u, ProPassLevelRecordSummaryInfo.Parser);

	private readonly RepeatedField<ProPassLevelRecordSummaryInfo> SummaryInfoList_ = new RepeatedField<ProPassLevelRecordSummaryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetPassLevelRecordSummaryInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PassLevelRecordReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPassLevelRecordSummaryInfo> SummaryInfoList => SummaryInfoList_;

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoAck(GetPassLevelRecordSummaryInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleType_ = _1.BattleType_;
		BattleSceneId_ = _1.BattleSceneId_;
		SummaryInfoList_ = _1.SummaryInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoAck Clone()
	{
		return new GetPassLevelRecordSummaryInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetPassLevelRecordSummaryInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPassLevelRecordSummaryInfoAck _1)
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
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!SummaryInfoList_.Equals(_1.SummaryInfoList_))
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
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= SummaryInfoList_.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		SummaryInfoList_.WriteTo(_1, _repeated_SummaryInfoList_codec);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += SummaryInfoList_.CalculateSize(_repeated_SummaryInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetPassLevelRecordSummaryInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			SummaryInfoList_.Add(_1.SummaryInfoList_);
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
				BattleType = _1.ReadInt32();
				break;
			case 24u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 34u:
				SummaryInfoList_.AddEntriesFrom(_1, _repeated_SummaryInfoList_codec);
				break;
			}
		}
	}
}
