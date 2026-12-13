using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiMasterChallengeAck : IMessage<TaiWuXiShuaiMasterChallengeAck>, IMessage, IEquatable<TaiWuXiShuaiMasterChallengeAck>, IDeepCloneable<TaiWuXiShuaiMasterChallengeAck>
{
	private static readonly MessageParser<TaiWuXiShuaiMasterChallengeAck> _parser = new MessageParser<TaiWuXiShuaiMasterChallengeAck>(() => new TaiWuXiShuaiMasterChallengeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int MasterNodeIdFieldNumber = 4;

	private int MasterNodeId_;

	public const int IsFirstPassFieldNumber = 5;

	private bool IsFirstPass_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiMasterChallengeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(33);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MasterNodeId
	{
		get
		{
			return MasterNodeId_;
		}
		set
		{
			MasterNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFirstPass
	{
		get
		{
			return IsFirstPass_;
		}
		set
		{
			IsFirstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeAck()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeAck(TaiWuXiShuaiMasterChallengeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		MapId_ = _1.MapId_;
		MasterNodeId_ = _1.MasterNodeId_;
		IsFirstPass_ = _1.IsFirstPass_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeAck Clone()
	{
		return new TaiWuXiShuaiMasterChallengeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiMasterChallengeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiMasterChallengeAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (MasterNodeId != _1.MasterNodeId)
		{
			return false;
		}
		if (IsFirstPass != _1.IsFirstPass)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (MasterNodeId != 0)
		{
			num ^= MasterNodeId.GetHashCode();
		}
		if (IsFirstPass)
		{
			num ^= IsFirstPass.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapId);
		}
		if (MasterNodeId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MasterNodeId);
		}
		if (IsFirstPass)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsFirstPass);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (MasterNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MasterNodeId);
		}
		if (IsFirstPass)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiMasterChallengeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.MapId != 0)
			{
				MapId = _1.MapId;
			}
			if (_1.MasterNodeId != 0)
			{
				MasterNodeId = _1.MasterNodeId;
			}
			if (_1.IsFirstPass)
			{
				IsFirstPass = _1.IsFirstPass;
			}
			Rewards_.Add(_1.Rewards_);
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
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				MapId = _1.ReadInt32();
				break;
			case 32u:
				MasterNodeId = _1.ReadInt32();
				break;
			case 40u:
				IsFirstPass = _1.ReadBool();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
