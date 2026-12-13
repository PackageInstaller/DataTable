using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamAuthorityChangeAck : IMessage<TeamAuthorityChangeAck>, IMessage, IEquatable<TeamAuthorityChangeAck>, IDeepCloneable<TeamAuthorityChangeAck>
{
	private static readonly MessageParser<TeamAuthorityChangeAck> _parser = new MessageParser<TeamAuthorityChangeAck>(() => new TeamAuthorityChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AuthorityFieldNumber = 2;

	private int Authority_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamAuthorityChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int Authority
	{
		get
		{
			return Authority_;
		}
		set
		{
			Authority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamAuthorityChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public TeamAuthorityChangeAck(TeamAuthorityChangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Authority_ = _1.Authority_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamAuthorityChangeAck Clone()
	{
		return new TeamAuthorityChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamAuthorityChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamAuthorityChangeAck _1)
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
		if (Authority != _1.Authority)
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
		if (Authority != 0)
		{
			num ^= Authority.GetHashCode();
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
		if (Authority != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Authority);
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
		if (Authority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Authority);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamAuthorityChangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Authority != 0)
			{
				Authority = _1.Authority;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 16u:
				Authority = _1.ReadInt32();
				break;
			}
		}
	}
}
