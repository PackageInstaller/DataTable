using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildCreateReq : IMessage<GuildCreateReq>, IMessage, IEquatable<GuildCreateReq>, IDeepCloneable<GuildCreateReq>
{
	private static readonly MessageParser<GuildCreateReq> _parser = new MessageParser<GuildCreateReq>(() => new GuildCreateReq());

	private UnknownFieldSet _unknownFields;

	public const int GuildNameFieldNumber = 1;

	private string GuildName_ = "";

	public const int AnnouncementFieldNumber = 2;

	private string Announcement_ = "";

	public const int AutoJoinFieldNumber = 3;

	private bool AutoJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildCreateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Announcement
	{
		get
		{
			return Announcement_;
		}
		set
		{
			Announcement_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool AutoJoin
	{
		get
		{
			return AutoJoin_;
		}
		set
		{
			AutoJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildCreateReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildCreateReq(GuildCreateReq p1)
		: this()
	{
		GuildName_ = p1.GuildName_;
		Announcement_ = p1.Announcement_;
		AutoJoin_ = p1.AutoJoin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildCreateReq Clone()
	{
		return new GuildCreateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildCreateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildCreateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GuildName != p1.GuildName)
		{
			return false;
		}
		if (Announcement != p1.Announcement)
		{
			return false;
		}
		if (AutoJoin != p1.AutoJoin)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (Announcement.Length != 0)
		{
			num ^= Announcement.GetHashCode();
		}
		if (AutoJoin)
		{
			num ^= AutoJoin.GetHashCode();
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
		if (GuildName.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(GuildName);
		}
		if (Announcement.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Announcement);
		}
		if (AutoJoin)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(AutoJoin);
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
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Announcement.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Announcement);
		}
		if (AutoJoin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildCreateReq p1)
	{
		if (p1 != null)
		{
			if (p1.GuildName.Length != 0)
			{
				GuildName = p1.GuildName;
			}
			if (p1.Announcement.Length != 0)
			{
				Announcement = p1.Announcement;
			}
			if (p1.AutoJoin)
			{
				AutoJoin = p1.AutoJoin;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				GuildName = p1.ReadString();
				break;
			case 18u:
				Announcement = p1.ReadString();
				break;
			case 24u:
				AutoJoin = p1.ReadBool();
				break;
			}
		}
	}
}
