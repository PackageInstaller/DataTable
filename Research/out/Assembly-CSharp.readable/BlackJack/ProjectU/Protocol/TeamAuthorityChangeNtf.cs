using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamAuthorityChangeNtf : IMessage<TeamAuthorityChangeNtf>, IMessage, IEquatable<TeamAuthorityChangeNtf>, IDeepCloneable<TeamAuthorityChangeNtf>
{
	private static readonly MessageParser<TeamAuthorityChangeNtf> _parser = new MessageParser<TeamAuthorityChangeNtf>(() => new TeamAuthorityChangeNtf());

	private UnknownFieldSet _unknownFields;

	public const int AuthorityFieldNumber = 1;

	private int Authority_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamAuthorityChangeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TeamAuthorityChangeNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamAuthorityChangeNtf(TeamAuthorityChangeNtf p1)
		: this()
	{
		Authority_ = p1.Authority_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamAuthorityChangeNtf Clone()
	{
		return new TeamAuthorityChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamAuthorityChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamAuthorityChangeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Authority != p1.Authority)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Authority != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Authority);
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
	public void MergeFrom(TeamAuthorityChangeNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Authority != 0)
			{
				Authority = p1.Authority;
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
				Authority = p1.ReadInt32();
			}
		}
	}
}
