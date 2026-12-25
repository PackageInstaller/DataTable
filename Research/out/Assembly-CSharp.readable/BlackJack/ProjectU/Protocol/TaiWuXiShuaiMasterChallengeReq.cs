using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiMasterChallengeReq : IMessage<TaiWuXiShuaiMasterChallengeReq>, IMessage, IEquatable<TaiWuXiShuaiMasterChallengeReq>, IDeepCloneable<TaiWuXiShuaiMasterChallengeReq>
{
	private static readonly MessageParser<TaiWuXiShuaiMasterChallengeReq> _parser = new MessageParser<TaiWuXiShuaiMasterChallengeReq>(() => new TaiWuXiShuaiMasterChallengeReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int MapIdFieldNumber = 2;

	private int MapId_;

	public const int MasterNodeIdFieldNumber = 3;

	private int MasterNodeId_;

	public const int BattleResultFieldNumber = 4;

	private ProTaiWuXiShuaiBattleCalcResult BattleResult_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiMasterChallengeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ProTaiWuXiShuaiBattleCalcResult BattleResult
	{
		get
		{
			return BattleResult_;
		}
		set
		{
			BattleResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeReq(TaiWuXiShuaiMasterChallengeReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		MapId_ = p1.MapId_;
		MasterNodeId_ = p1.MasterNodeId_;
		BattleResult_ = ((p1.BattleResult_ != null) ? p1.BattleResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeReq Clone()
	{
		return new TaiWuXiShuaiMasterChallengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiMasterChallengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiMasterChallengeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (!object.Equals(BattleResult, p1.BattleResult))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (BattleResult_ != null)
		{
			num ^= BattleResult.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MapId);
		}
		if (MasterNodeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MasterNodeId);
		}
		if (BattleResult_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleResult);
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
		if (BattleResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiMasterChallengeReq p1)
	{
		if (p1 == null)
		{
			return;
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
		if (p1.BattleResult_ != null)
		{
			if (BattleResult_ == null)
			{
				BattleResult_ = new ProTaiWuXiShuaiBattleCalcResult();
			}
			BattleResult.MergeFrom(p1.BattleResult);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				MapId = p1.ReadInt32();
				break;
			case 24u:
				MasterNodeId = p1.ReadInt32();
				break;
			case 34u:
				if (BattleResult_ == null)
				{
					BattleResult_ = new ProTaiWuXiShuaiBattleCalcResult();
				}
				p1.ReadMessage(BattleResult_);
				break;
			}
		}
	}
}
