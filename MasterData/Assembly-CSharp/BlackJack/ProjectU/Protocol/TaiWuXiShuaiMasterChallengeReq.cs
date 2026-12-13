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
	public TaiWuXiShuaiMasterChallengeReq(TaiWuXiShuaiMasterChallengeReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		MapId_ = _1.MapId_;
		MasterNodeId_ = _1.MasterNodeId_;
		BattleResult_ = ((_1.BattleResult_ != null) ? _1.BattleResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiMasterChallengeReq Clone()
	{
		return new TaiWuXiShuaiMasterChallengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiMasterChallengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiMasterChallengeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (!object.Equals(BattleResult, _1.BattleResult))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MapId);
		}
		if (MasterNodeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MasterNodeId);
		}
		if (BattleResult_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleResult);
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
	public void MergeFrom(TaiWuXiShuaiMasterChallengeReq _1)
	{
		if (_1 == null)
		{
			return;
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
		if (_1.BattleResult_ != null)
		{
			if (BattleResult_ == null)
			{
				BattleResult_ = new ProTaiWuXiShuaiBattleCalcResult();
			}
			BattleResult.MergeFrom(_1.BattleResult);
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				MapId = _1.ReadInt32();
				break;
			case 24u:
				MasterNodeId = _1.ReadInt32();
				break;
			case 34u:
				if (BattleResult_ == null)
				{
					BattleResult_ = new ProTaiWuXiShuaiBattleCalcResult();
				}
				_1.ReadMessage(BattleResult_);
				break;
			}
		}
	}
}
