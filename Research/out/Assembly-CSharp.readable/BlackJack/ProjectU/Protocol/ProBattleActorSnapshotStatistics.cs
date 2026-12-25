using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleActorSnapshotStatistics : IMessage<ProBattleActorSnapshotStatistics>, IMessage, IEquatable<ProBattleActorSnapshotStatistics>, IDeepCloneable<ProBattleActorSnapshotStatistics>
{
	private static readonly MessageParser<ProBattleActorSnapshotStatistics> _parser = new MessageParser<ProBattleActorSnapshotStatistics>(() => new ProBattleActorSnapshotStatistics());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	public const int HpFieldNumber = 3;

	private int Hp_;

	public const int ShieldFieldNumber = 4;

	private int Shield_;

	public const int LocationFieldNumber = 5;

	private int Location_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleActorSnapshotStatistics> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(381);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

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
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Shield
	{
		get
		{
			return Shield_;
		}
		set
		{
			Shield_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Location
	{
		get
		{
			return Location_;
		}
		set
		{
			Location_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleActorSnapshotStatistics()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleActorSnapshotStatistics(ProBattleActorSnapshotStatistics p1)
		: this()
	{
		CharId_ = p1.CharId_;
		ActorId_ = p1.ActorId_;
		Hp_ = p1.Hp_;
		Shield_ = p1.Shield_;
		Location_ = p1.Location_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleActorSnapshotStatistics Clone()
	{
		return new ProBattleActorSnapshotStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleActorSnapshotStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleActorSnapshotStatistics p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (Hp != p1.Hp)
		{
			return false;
		}
		if (Shield != p1.Shield)
		{
			return false;
		}
		if (Location != p1.Location)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (Shield != 0)
		{
			num ^= Shield.GetHashCode();
		}
		if (Location != 0)
		{
			num ^= Location.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (ActorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActorId);
		}
		if (Hp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Hp);
		}
		if (Shield != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Shield);
		}
		if (Location != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Location);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (Shield != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Shield);
		}
		if (Location != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Location);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleActorSnapshotStatistics p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.ActorId != 0)
			{
				ActorId = p1.ActorId;
			}
			if (p1.Hp != 0)
			{
				Hp = p1.Hp;
			}
			if (p1.Shield != 0)
			{
				Shield = p1.Shield;
			}
			if (p1.Location != 0)
			{
				Location = p1.Location;
			}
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				ActorId = p1.ReadInt32();
				break;
			case 24u:
				Hp = p1.ReadInt32();
				break;
			case 32u:
				Shield = p1.ReadInt32();
				break;
			case 40u:
				Location = p1.ReadInt32();
				break;
			}
		}
	}
}
