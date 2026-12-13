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
	public TeamInviteNtf(TeamInviteNtf _1)
		: this()
	{
		InviteInfo_ = ((_1.InviteInfo_ != null) ? _1.InviteInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInviteNtf Clone()
	{
		return new TeamInviteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamInviteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInviteNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(InviteInfo, _1.InviteInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InviteInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(InviteInfo);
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
	public void MergeFrom(TeamInviteNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InviteInfo_ != null)
		{
			if (InviteInfo_ == null)
			{
				InviteInfo_ = new ProTeamInviteInfo();
			}
			InviteInfo.MergeFrom(_1.InviteInfo);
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
			if (InviteInfo_ == null)
			{
				InviteInfo_ = new ProTeamInviteInfo();
			}
			_1.ReadMessage(InviteInfo_);
		}
	}
}
