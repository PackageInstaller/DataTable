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
	public ArenaPlayerSetDefensiveInfoAck(ArenaPlayerSetDefensiveInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		DefensiveTeam_ = ((_1.DefensiveTeam_ != null) ? _1.DefensiveTeam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoAck Clone()
	{
		return new ArenaPlayerSetDefensiveInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaPlayerSetDefensiveInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaPlayerSetDefensiveInfoAck _1)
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
		if (!object.Equals(DefensiveTeam, _1.DefensiveTeam))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (DefensiveTeam_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(DefensiveTeam);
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
	public void MergeFrom(ArenaPlayerSetDefensiveInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.DefensiveTeam_ != null)
		{
			if (DefensiveTeam_ == null)
			{
				DefensiveTeam_ = new ProArenaDefensiveInfo();
			}
			DefensiveTeam.MergeFrom(_1.DefensiveTeam);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (DefensiveTeam_ == null)
				{
					DefensiveTeam_ = new ProArenaDefensiveInfo();
				}
				_1.ReadMessage(DefensiveTeam_);
				break;
			}
		}
	}
}
