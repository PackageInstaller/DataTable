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
	public SecretsDailyCopyStartAck(SecretsDailyCopyStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CopyType_ = p1.CopyType_;
		SectionId_ = p1.SectionId_;
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		CliqueMissionId_ = p1.CliqueMissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyStartAck Clone()
	{
		return new SecretsDailyCopyStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsDailyCopyStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyStartAck p1)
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
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
		{
			return false;
		}
		if (CliqueMissionId != p1.CliqueMissionId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CopyType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectionId);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleBeginInfo);
		}
		if (CliqueMissionId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CliqueMissionId);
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
	public void MergeFrom(SecretsDailyCopyStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CopyType != 0)
		{
			CopyType = p1.CopyType;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
		}
		if (p1.CliqueMissionId != 0)
		{
			CliqueMissionId = p1.CliqueMissionId;
		}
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
				CopyType = p1.ReadInt32();
				break;
			case 24u:
				SectionId = p1.ReadInt32();
				break;
			case 34u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			case 40u:
				CliqueMissionId = p1.ReadInt32();
				break;
			}
		}
	}
}
