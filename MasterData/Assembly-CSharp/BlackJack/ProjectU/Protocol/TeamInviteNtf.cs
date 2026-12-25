using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInviteNtf : IMessage<TeamInviteNtf>, IMessage, IEquatable<TeamInviteNtf>, IDeepCloneable<TeamInviteNtf>
{
	private static readonly MessageParser<TeamInviteNtf> _parser = new MessageParser<TeamInviteNtf>(() => new TeamInviteNtf());

	private UnknownFieldSet _unknownFields;

	public const int InviteInfoFieldNumber = 1;

	private ProTeamInviteInfo InviteInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamInviteNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTeamInviteInfo InviteInfo
	{
		get
		{
			return InviteInfo_;
		}
		set
		{
			InviteInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamInviteNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamInviteNtf(TeamInviteNtf p1)
		: this()
	{
		InviteInfo_ = ((p1.InviteInfo_ != null) ? p1.InviteInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInviteNtf Clone()
	{
		return new TeamInviteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInviteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInviteNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(InviteInfo, p1.InviteInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviteInfo_ != null)
		{
			num ^= InviteInfo.GetHashCode();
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
		if (InviteInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(InviteInfo);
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
		if (InviteInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InviteInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInviteNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InviteInfo_ != null)
		{
			if (InviteInfo_ == null)
			{
				InviteInfo_ = new ProTeamInviteInfo();
			}
			InviteInfo.MergeFrom(p1.InviteInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (InviteInfo_ == null)
			{
				InviteInfo_ = new ProTeamInviteInfo();
			}
			p1.ReadMessage(InviteInfo_);
		}
	}
}
