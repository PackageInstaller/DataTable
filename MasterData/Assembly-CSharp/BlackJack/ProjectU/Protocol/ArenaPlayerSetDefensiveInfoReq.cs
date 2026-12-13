using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaPlayerSetDefensiveInfoReq : IMessage<ArenaPlayerSetDefensiveInfoReq>, IMessage, IEquatable<ArenaPlayerSetDefensiveInfoReq>, IDeepCloneable<ArenaPlayerSetDefensiveInfoReq>
{
	private static readonly MessageParser<ArenaPlayerSetDefensiveInfoReq> _parser = new MessageParser<ArenaPlayerSetDefensiveInfoReq>(() => new ArenaPlayerSetDefensiveInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int DefensiveTeamFieldNumber = 1;

	private ProArenaDefensiveInfo DefensiveTeam_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaPlayerSetDefensiveInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ArenaPlayerSetDefensiveInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoReq(ArenaPlayerSetDefensiveInfoReq _1)
		: this()
	{
		DefensiveTeam_ = ((_1.DefensiveTeam_ != null) ? _1.DefensiveTeam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaPlayerSetDefensiveInfoReq Clone()
	{
		return new ArenaPlayerSetDefensiveInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaPlayerSetDefensiveInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaPlayerSetDefensiveInfoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (DefensiveTeam_ != null)
		{
			_1.WriteRawTag(10);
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
	public void MergeFrom(ArenaPlayerSetDefensiveInfoReq _1)
	{
		if (_1 == null)
		{
			return;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (DefensiveTeam_ == null)
			{
				DefensiveTeam_ = new ProArenaDefensiveInfo();
			}
			_1.ReadMessage(DefensiveTeam_);
		}
	}
}
