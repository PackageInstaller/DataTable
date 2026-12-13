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
	public ProGuildOperationalActivityDSInfo(ProGuildOperationalActivityDSInfo _1)
		: this()
	{
		GuildConveneInfo_ = ((_1.GuildConveneInfo_ != null) ? _1.GuildConveneInfo_.Clone() : null);
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildOperationalActivityDSInfo Clone()
	{
		return new ProGuildOperationalActivityDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildOperationalActivityDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildOperationalActivityDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(GuildConveneInfo, _1.GuildConveneInfo))
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuildConveneInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(GuildConveneInfo);
		}
		if (Version != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Version);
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
	public void MergeFrom(ProGuildOperationalActivityDSInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildConveneInfo_ != null)
		{
			if (GuildConveneInfo_ == null)
			{
				GuildConveneInfo_ = new ProGuildConveneOperationalActivityInfo();
			}
			GuildConveneInfo.MergeFrom(_1.GuildConveneInfo);
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (GuildConveneInfo_ == null)
				{
					GuildConveneInfo_ = new ProGuildConveneOperationalActivityInfo();
				}
				_1.ReadMessage(GuildConveneInfo_);
				break;
			case 16u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
