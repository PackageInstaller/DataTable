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
	public ProPlayerTeamBattleFormationFaBaoItem(ProPlayerTeamBattleFormationFaBaoItem p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		SlotId_ = p1.SlotId_;
		FaBaoInstanceInfo_ = ((p1.FaBaoInstanceInfo_ != null) ? p1.FaBaoInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationFaBaoItem Clone()
	{
		return new ProPlayerTeamBattleFormationFaBaoItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerTeamBattleFormationFaBaoItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationFaBaoItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (!object.Equals(FaBaoInstanceInfo, p1.FaBaoInstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActorId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActorId);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SlotId);
		}
		if (FaBaoInstanceInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(FaBaoInstanceInfo);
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
	public void MergeFrom(ProPlayerTeamBattleFormationFaBaoItem p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
		}
		if (p1.SlotId != 0)
		{
			SlotId = p1.SlotId;
		}
		if (p1.FaBaoInstanceInfo_ != null)
		{
			if (FaBaoInstanceInfo_ == null)
			{
				FaBaoInstanceInfo_ = new ProFaBaoInstanceInfo();
			}
			FaBaoInstanceInfo.MergeFrom(p1.FaBaoInstanceInfo);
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
				ActorId = p1.ReadInt32();
				break;
			case 16u:
				SlotId = p1.ReadInt32();
				break;
			case 26u:
				if (FaBaoInstanceInfo_ == null)
				{
					FaBaoInstanceInfo_ = new ProFaBaoInstanceInfo();
				}
				p1.ReadMessage(FaBaoInstanceInfo_);
				break;
			}
		}
	}
}
