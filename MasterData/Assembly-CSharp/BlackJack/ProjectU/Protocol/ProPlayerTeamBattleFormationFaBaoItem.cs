using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerTeamBattleFormationFaBaoItem : IMessage<ProPlayerTeamBattleFormationFaBaoItem>, IMessage, IEquatable<ProPlayerTeamBattleFormationFaBaoItem>, IDeepCloneable<ProPlayerTeamBattleFormationFaBaoItem>
{
	private static readonly MessageParser<ProPlayerTeamBattleFormationFaBaoItem> _parser = new MessageParser<ProPlayerTeamBattleFormationFaBaoItem>(() => new ProPlayerTeamBattleFormationFaBaoItem());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int SlotIdFieldNumber = 2;

	private int SlotId_;

	public const int FaBaoInstanceInfoFieldNumber = 3;

	private ProFaBaoInstanceInfo FaBaoInstanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerTeamBattleFormationFaBaoItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoInstanceInfo FaBaoInstanceInfo
	{
		get
		{
			return FaBaoInstanceInfo_;
		}
		set
		{
			FaBaoInstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationFaBaoItem()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationFaBaoItem(ProPlayerTeamBattleFormationFaBaoItem _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		SlotId_ = _1.SlotId_;
		FaBaoInstanceInfo_ = ((_1.FaBaoInstanceInfo_ != null) ? _1.FaBaoInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationFaBaoItem Clone()
	{
		return new ProPlayerTeamBattleFormationFaBaoItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerTeamBattleFormationFaBaoItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationFaBaoItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (!object.Equals(FaBaoInstanceInfo, _1.FaBaoInstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (FaBaoInstanceInfo_ != null)
		{
			num ^= FaBaoInstanceInfo.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SlotId);
		}
		if (FaBaoInstanceInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(FaBaoInstanceInfo);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (FaBaoInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FaBaoInstanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerTeamBattleFormationFaBaoItem _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.SlotId != 0)
		{
			SlotId = _1.SlotId;
		}
		if (_1.FaBaoInstanceInfo_ != null)
		{
			if (FaBaoInstanceInfo_ == null)
			{
				FaBaoInstanceInfo_ = new ProFaBaoInstanceInfo();
			}
			FaBaoInstanceInfo.MergeFrom(_1.FaBaoInstanceInfo);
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
				ActorId = _1.ReadInt32();
				break;
			case 16u:
				SlotId = _1.ReadInt32();
				break;
			case 26u:
				if (FaBaoInstanceInfo_ == null)
				{
					FaBaoInstanceInfo_ = new ProFaBaoInstanceInfo();
				}
				_1.ReadMessage(FaBaoInstanceInfo_);
				break;
			}
		}
	}
}
