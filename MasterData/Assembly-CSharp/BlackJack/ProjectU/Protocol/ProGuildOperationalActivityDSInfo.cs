using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildOperationalActivityDSInfo : IMessage<ProGuildOperationalActivityDSInfo>, IMessage, IEquatable<ProGuildOperationalActivityDSInfo>, IDeepCloneable<ProGuildOperationalActivityDSInfo>
{
	private static readonly MessageParser<ProGuildOperationalActivityDSInfo> _parser = new MessageParser<ProGuildOperationalActivityDSInfo>(() => new ProGuildOperationalActivityDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildConveneInfoFieldNumber = 1;

	private ProGuildConveneOperationalActivityInfo GuildConveneInfo_;

	public const int VersionFieldNumber = 2;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildOperationalActivityDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildConveneOperationalActivityInfo GuildConveneInfo
	{
		get
		{
			return GuildConveneInfo_;
		}
		set
		{
			GuildConveneInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildOperationalActivityDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildOperationalActivityDSInfo(ProGuildOperationalActivityDSInfo p1)
		: this()
	{
		GuildConveneInfo_ = ((p1.GuildConveneInfo_ != null) ? p1.GuildConveneInfo_.Clone() : null);
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildOperationalActivityDSInfo Clone()
	{
		return new ProGuildOperationalActivityDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildOperationalActivityDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildOperationalActivityDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(GuildConveneInfo, p1.GuildConveneInfo))
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildConveneInfo_ != null)
		{
			num ^= GuildConveneInfo.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
		if (GuildConveneInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(GuildConveneInfo);
		}
		if (Version != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Version);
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
		if (GuildConveneInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildConveneInfo);
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildOperationalActivityDSInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GuildConveneInfo_ != null)
		{
			if (GuildConveneInfo_ == null)
			{
				GuildConveneInfo_ = new ProGuildConveneOperationalActivityInfo();
			}
			GuildConveneInfo.MergeFrom(p1.GuildConveneInfo);
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (GuildConveneInfo_ == null)
				{
					GuildConveneInfo_ = new ProGuildConveneOperationalActivityInfo();
				}
				p1.ReadMessage(GuildConveneInfo_);
				break;
			case 16u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
