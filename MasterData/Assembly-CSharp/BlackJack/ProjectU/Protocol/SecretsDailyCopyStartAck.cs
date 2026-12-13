using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopyStartAck : IMessage<SecretsDailyCopyStartAck>, IMessage, IEquatable<SecretsDailyCopyStartAck>, IDeepCloneable<SecretsDailyCopyStartAck>
{
	private static readonly MessageParser<SecretsDailyCopyStartAck> _parser = new MessageParser<SecretsDailyCopyStartAck>(() => new SecretsDailyCopyStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CopyTypeFieldNumber = 2;

	private int CopyType_;

	public const int SectionIdFieldNumber = 3;

	private int SectionId_;

	public const int BattleBeginInfoFieldNumber = 4;

	private ProBattleBeginInfo BattleBeginInfo_;

	public const int CliqueMissionIdFieldNumber = 5;

	private int CliqueMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopyStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CliqueMissionId
	{
		get
		{
			return CliqueMissionId_;
		}
		set
		{
			CliqueMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartAck()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartAck(SecretsDailyCopyStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CopyType_ = _1.CopyType_;
		SectionId_ = _1.SectionId_;
		BattleBeginInfo_ = ((_1.BattleBeginInfo_ != null) ? _1.BattleBeginInfo_.Clone() : null);
		CliqueMissionId_ = _1.CliqueMissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartAck Clone()
	{
		return new SecretsDailyCopyStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsDailyCopyStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyStartAck _1)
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
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, _1.BattleBeginInfo))
		{
			return false;
		}
		if (CliqueMissionId != _1.CliqueMissionId)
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
		if (CopyType != 0)
		{
			num ^= CopyType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
		}
		if (CliqueMissionId != 0)
		{
			num ^= CliqueMissionId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CopyType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectionId);
		}
		if (BattleBeginInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleBeginInfo);
		}
		if (CliqueMissionId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CliqueMissionId);
		}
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		if (CliqueMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsDailyCopyStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CopyType != 0)
		{
			CopyType = _1.CopyType;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(_1.BattleBeginInfo);
		}
		if (_1.CliqueMissionId != 0)
		{
			CliqueMissionId = _1.CliqueMissionId;
		}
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
				CopyType = _1.ReadInt32();
				break;
			case 24u:
				SectionId = _1.ReadInt32();
				break;
			case 34u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BattleBeginInfo_);
				break;
			case 40u:
				CliqueMissionId = _1.ReadInt32();
				break;
			}
		}
	}
}
