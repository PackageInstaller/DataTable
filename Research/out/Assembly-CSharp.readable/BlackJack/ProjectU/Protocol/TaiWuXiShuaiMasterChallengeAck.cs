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
	public TaiWuXiShuaiMasterChallengeAck(TaiWuXiShuaiMasterChallengeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		MapId_ = p1.MapId_;
		MasterNodeId_ = p1.MasterNodeId_;
		IsFirstPass_ = p1.IsFirstPass_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeAck Clone()
	{
		return new TaiWuXiShuaiMasterChallengeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiMasterChallengeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiMasterChallengeAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (MasterNodeId != p1.MasterNodeId)
		{
			return false;
		}
		if (IsFirstPass != p1.IsFirstPass)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (MasterNodeId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MasterNodeId);
		}
		if (IsFirstPass)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsFirstPass);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
	public void MergeFrom(TaiWuXiShuaiMasterChallengeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.MapId != 0)
			{
				MapId = p1.MapId;
			}
			if (p1.MasterNodeId != 0)
			{
				MasterNodeId = p1.MasterNodeId;
			}
			if (p1.IsFirstPass)
			{
				IsFirstPass = p1.IsFirstPass;
			}
			Rewards_.Add(p1.Rewards_);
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
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				MapId = p1.ReadInt32();
				break;
			case 32u:
				MasterNodeId = p1.ReadInt32();
				break;
			case 40u:
				IsFirstPass = p1.ReadBool();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
