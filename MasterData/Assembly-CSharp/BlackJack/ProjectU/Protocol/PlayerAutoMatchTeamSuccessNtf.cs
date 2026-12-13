using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerAutoMatchTeamSuccessNtf : IMessage<PlayerAutoMatchTeamSuccessNtf>, IMessage, IEquatable<PlayerAutoMatchTeamSuccessNtf>, IDeepCloneable<PlayerAutoMatchTeamSuccessNtf>
{
	private static readonly MessageParser<PlayerAutoMatchTeamSuccessNtf> _parser = new MessageParser<PlayerAutoMatchTeamSuccessNtf>(() => new PlayerAutoMatchTeamSuccessNtf());

	private UnknownFieldSet _unknownFields;

	public const int TeamFieldNumber = 1;

	private ProTeam Team_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerAutoMatchTeamSuccessNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTeam Team
	{
		get
		{
			return Team_;
		}
		set
		{
			Team_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerAutoMatchTeamSuccessNtf()
	{
	}

	[DebuggerNonUserCode]
	public PlayerAutoMatchTeamSuccessNtf(PlayerAutoMatchTeamSuccessNtf _1)
		: this()
	{
		Team_ = ((_1.Team_ != null) ? _1.Team_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerAutoMatchTeamSuccessNtf Clone()
	{
		return new PlayerAutoMatchTeamSuccessNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerAutoMatchTeamSuccessNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerAutoMatchTeamSuccessNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Team, _1.Team))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Team_ != null)
		{
			num ^= Team.GetHashCode();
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
		if (Team_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Team);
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
		if (Team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerAutoMatchTeamSuccessNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Team_ != null)
		{
			if (Team_ == null)
			{
				Team_ = new ProTeam();
			}
			Team.MergeFrom(_1.Team);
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
			if (Team_ == null)
			{
				Team_ = new ProTeam();
			}
			_1.ReadMessage(Team_);
		}
	}
}
