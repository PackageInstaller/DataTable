using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaPlayerSetDefensiveInfoAck : IMessage<ArenaPlayerSetDefensiveInfoAck>, IMessage, IEquatable<ArenaPlayerSetDefensiveInfoAck>, IDeepCloneable<ArenaPlayerSetDefensiveInfoAck>
{
	private static readonly MessageParser<ArenaPlayerSetDefensiveInfoAck> _parser = new MessageParser<ArenaPlayerSetDefensiveInfoAck>(() => new ArenaPlayerSetDefensiveInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DefensiveTeamFieldNumber = 2;

	private ProArenaDefensiveInfo DefensiveTeam_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaPlayerSetDefensiveInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(17);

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
	public ProArenaDefensiveInfo DefensiveTeam
	{
		get
		{
			return DefensiveTeam_;
		}
		set
		{
			DefensiveTeam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoAck(ArenaPlayerSetDefensiveInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DefensiveTeam_ = ((p1.DefensiveTeam_ != null) ? p1.DefensiveTeam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoAck Clone()
	{
		return new ArenaPlayerSetDefensiveInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaPlayerSetDefensiveInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaPlayerSetDefensiveInfoAck p1)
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
		if (!object.Equals(DefensiveTeam, p1.DefensiveTeam))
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
		if (DefensiveTeam_ != null)
		{
			num ^= DefensiveTeam.GetHashCode();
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
		if (DefensiveTeam_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DefensiveTeam);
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
		if (DefensiveTeam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefensiveTeam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaPlayerSetDefensiveInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.DefensiveTeam_ != null)
		{
			if (DefensiveTeam_ == null)
			{
				DefensiveTeam_ = new ProArenaDefensiveInfo();
			}
			DefensiveTeam.MergeFrom(p1.DefensiveTeam);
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
			case 18u:
				if (DefensiveTeam_ == null)
				{
					DefensiveTeam_ = new ProArenaDefensiveInfo();
				}
				p1.ReadMessage(DefensiveTeam_);
				break;
			}
		}
	}
}
