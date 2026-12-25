using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetPassLevelRecordSummaryInfoReq : IMessage<GetPassLevelRecordSummaryInfoReq>, IMessage, IEquatable<GetPassLevelRecordSummaryInfoReq>, IDeepCloneable<GetPassLevelRecordSummaryInfoReq>
{
	private static readonly MessageParser<GetPassLevelRecordSummaryInfoReq> _parser = new MessageParser<GetPassLevelRecordSummaryInfoReq>(() => new GetPassLevelRecordSummaryInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<GetPassLevelRecordSummaryInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PassLevelRecordReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GetPassLevelRecordSummaryInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoReq(GetPassLevelRecordSummaryInfoReq p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		BattleSceneId_ = p1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordSummaryInfoReq Clone()
	{
		return new GetPassLevelRecordSummaryInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetPassLevelRecordSummaryInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPassLevelRecordSummaryInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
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
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetPassLevelRecordSummaryInfoReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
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
				BattleType = p1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
