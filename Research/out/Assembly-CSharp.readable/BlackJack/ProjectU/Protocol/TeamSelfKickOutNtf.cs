using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamSelfKickOutNtf : IMessage<TeamSelfKickOutNtf>, IMessage, IEquatable<TeamSelfKickOutNtf>, IDeepCloneable<TeamSelfKickOutNtf>
{
	private static readonly MessageParser<TeamSelfKickOutNtf> _parser = new MessageParser<TeamSelfKickOutNtf>(() => new TeamSelfKickOutNtf());

	private UnknownFieldSet _unknownFields;

	public const int ReasonFieldNumber = 1;

	private int Reason_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamSelfKickOutNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Reason
	{
		get
		{
			return Reason_;
		}
		set
		{
			Reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamSelfKickOutNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamSelfKickOutNtf(TeamSelfKickOutNtf p1)
		: this()
	{
		Reason_ = p1.Reason_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamSelfKickOutNtf Clone()
	{
		return new TeamSelfKickOutNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamSelfKickOutNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamSelfKickOutNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Reason != p1.Reason)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (Reason != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Reason);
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
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamSelfKickOutNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Reason != 0)
			{
				Reason = p1.Reason;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Reason = p1.ReadInt32();
			}
		}
	}
}
