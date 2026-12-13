using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamMemberJoinNtf : IMessage<TeamMemberJoinNtf>, IMessage, IEquatable<TeamMemberJoinNtf>, IDeepCloneable<TeamMemberJoinNtf>
{
	private static readonly MessageParser<TeamMemberJoinNtf> _parser = new MessageParser<TeamMemberJoinNtf>(() => new TeamMemberJoinNtf());

	private UnknownFieldSet _unknownFields;

	public const int MemberFieldNumber = 1;

	private ProTeamMember Member_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamMemberJoinNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTeamMember Member
	{
		get
		{
			return Member_;
		}
		set
		{
			Member_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamMemberJoinNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamMemberJoinNtf(TeamMemberJoinNtf _1)
		: this()
	{
		Member_ = ((_1.Member_ != null) ? _1.Member_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberJoinNtf Clone()
	{
		return new TeamMemberJoinNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamMemberJoinNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberJoinNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Member, _1.Member))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Member_ != null)
		{
			num ^= Member.GetHashCode();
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
		if (Member_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Member);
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
		if (Member_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Member);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamMemberJoinNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Member_ != null)
		{
			if (Member_ == null)
			{
				Member_ = new ProTeamMember();
			}
			Member.MergeFrom(_1.Member);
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
			if (Member_ == null)
			{
				Member_ = new ProTeamMember();
			}
			_1.ReadMessage(Member_);
		}
	}
}
