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
	public GetPassLevelRecordSummaryInfoAck(GetPassLevelRecordSummaryInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BattleType_ = p1.BattleType_;
		BattleSceneId_ = p1.BattleSceneId_;
		SummaryInfoList_ = p1.SummaryInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoAck Clone()
	{
		return new GetPassLevelRecordSummaryInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetPassLevelRecordSummaryInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPassLevelRecordSummaryInfoAck p1)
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
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!SummaryInfoList_.Equals(p1.SummaryInfoList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		SummaryInfoList_.WriteTo(p1, _repeated_SummaryInfoList_codec);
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
	public void MergeFrom(GetPassLevelRecordSummaryInfoAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			SummaryInfoList_.Add(p1.SummaryInfoList_);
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
				BattleType = p1.ReadInt32();
				break;
			case 24u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 34u:
				SummaryInfoList_.AddEntriesFrom(p1, _repeated_SummaryInfoList_codec);
				break;
			}
		}
	}
}
