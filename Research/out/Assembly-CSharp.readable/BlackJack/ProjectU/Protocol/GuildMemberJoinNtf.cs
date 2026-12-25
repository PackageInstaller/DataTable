using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildMemberJoinNtf : IMessage<GuildMemberJoinNtf>, IMessage, IEquatable<GuildMemberJoinNtf>, IDeepCloneable<GuildMemberJoinNtf>
{
	private static readonly MessageParser<GuildMemberJoinNtf> _parser = new MessageParser<GuildMemberJoinNtf>(() => new GuildMemberJoinNtf());

	private UnknownFieldSet _unknownFields;

	public const int MemberInfoFieldNumber = 1;

	private ProGuildMemberInfo MemberInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildMemberJoinNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildMemberInfo MemberInfo
	{
		get
		{
			return MemberInfo_;
		}
		set
		{
			MemberInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildMemberJoinNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildMemberJoinNtf(GuildMemberJoinNtf p1)
		: this()
	{
		MemberInfo_ = ((p1.MemberInfo_ != null) ? p1.MemberInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildMemberJoinNtf Clone()
	{
		return new GuildMemberJoinNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildMemberJoinNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildMemberJoinNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(MemberInfo, p1.MemberInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MemberInfo_ != null)
		{
			num ^= MemberInfo.GetHashCode();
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
		if (MemberInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(MemberInfo);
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
		if (MemberInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MemberInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildMemberJoinNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.MemberInfo_ != null)
		{
			if (MemberInfo_ == null)
			{
				MemberInfo_ = new ProGuildMemberInfo();
			}
			MemberInfo.MergeFrom(p1.MemberInfo);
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
			if (MemberInfo_ == null)
			{
				MemberInfo_ = new ProGuildMemberInfo();
			}
			p1.ReadMessage(MemberInfo_);
		}
	}
}
