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
	public BaoQingTianCourtBattleFinishAck(BaoQingTianCourtBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CaseId_ = _1.CaseId_;
		IsWin_ = _1.IsWin_;
		Reward_ = _1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishAck Clone()
	{
		return new BaoQingTianCourtBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianCourtBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianCourtBattleFinishAck _1)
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
		if (CaseId != _1.CaseId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CaseId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CaseId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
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
	public void MergeFrom(BaoQingTianCourtBattleFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CaseId != 0)
			{
				CaseId = _1.CaseId;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			Reward_.Add(_1.Reward_);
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
				CaseId = _1.ReadInt32();
				break;
			case 24u:
				IsWin = _1.ReadBool();
				break;
			case 34u:
				Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				break;
			}
		}
	}
}
