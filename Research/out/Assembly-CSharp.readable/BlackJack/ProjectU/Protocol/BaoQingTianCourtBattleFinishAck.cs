using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianCourtBattleFinishAck : IMessage<BaoQingTianCourtBattleFinishAck>, IMessage, IEquatable<BaoQingTianCourtBattleFinishAck>, IDeepCloneable<BaoQingTianCourtBattleFinishAck>
{
	private static readonly MessageParser<BaoQingTianCourtBattleFinishAck> _parser = new MessageParser<BaoQingTianCourtBattleFinishAck>(() => new BaoQingTianCourtBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CaseIdFieldNumber = 2;

	private int CaseId_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int RewardFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianCourtBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishAck(BaoQingTianCourtBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CaseId_ = p1.CaseId_;
		IsWin_ = p1.IsWin_;
		Reward_ = p1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishAck Clone()
	{
		return new BaoQingTianCourtBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BaoQingTianCourtBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianCourtBattleFinishAck p1)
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
		if (CaseId != p1.CaseId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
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
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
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
		if (CaseId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CaseId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsWin);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianCourtBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CaseId != 0)
			{
				CaseId = p1.CaseId;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			Reward_.Add(p1.Reward_);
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
				CaseId = p1.ReadInt32();
				break;
			case 24u:
				IsWin = p1.ReadBool();
				break;
			case 34u:
				Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				break;
			}
		}
	}
}
