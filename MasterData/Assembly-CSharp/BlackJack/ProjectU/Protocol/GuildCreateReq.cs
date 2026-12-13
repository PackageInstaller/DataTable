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
	public GuildCreateReq(GuildCreateReq _1)
		: this()
	{
		GuildName_ = _1.GuildName_;
		Announcement_ = _1.Announcement_;
		AutoJoin_ = _1.AutoJoin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildCreateReq Clone()
	{
		return new GuildCreateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildCreateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildCreateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildName != _1.GuildName)
		{
			return false;
		}
		if (Announcement != _1.Announcement)
		{
			return false;
		}
		if (AutoJoin != _1.AutoJoin)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuildName.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(GuildName);
		}
		if (Announcement.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Announcement);
		}
		if (AutoJoin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(AutoJoin);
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
	public void MergeFrom(GuildCreateReq _1)
	{
		if (_1 != null)
		{
			if (_1.GuildName.Length != 0)
			{
				GuildName = _1.GuildName;
			}
			if (_1.Announcement.Length != 0)
			{
				Announcement = _1.Announcement;
			}
			if (_1.AutoJoin)
			{
				AutoJoin = _1.AutoJoin;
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
			case 10u:
				GuildName = _1.ReadString();
				break;
			case 18u:
				Announcement = _1.ReadString();
				break;
			case 24u:
				AutoJoin = _1.ReadBool();
				break;
			}
		}
	}
}
