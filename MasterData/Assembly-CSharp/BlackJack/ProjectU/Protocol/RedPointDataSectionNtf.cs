using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RedPointDataSectionNtf : IMessage<RedPointDataSectionNtf>, IMessage, IEquatable<RedPointDataSectionNtf>, IDeepCloneable<RedPointDataSectionNtf>
{
	private static readonly MessageParser<RedPointDataSectionNtf> _parser = new MessageParser<RedPointDataSectionNtf>(() => new RedPointDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int RedPointInfoFieldNumber = 2;

	private ProRedPointSystemInfo RedPointInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RedPointDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(102);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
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
	public ProRedPointSystemInfo RedPointInfo
	{
		get
		{
			return RedPointInfo_;
		}
		set
		{
			RedPointInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RedPointDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RedPointDataSectionNtf(RedPointDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		RedPointInfo_ = ((p1.RedPointInfo_ != null) ? p1.RedPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RedPointDataSectionNtf Clone()
	{
		return new RedPointDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RedPointDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RedPointDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(RedPointInfo, p1.RedPointInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (RedPointInfo_ != null)
		{
			num ^= RedPointInfo.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (RedPointInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(RedPointInfo);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (RedPointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RedPointInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RedPointDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.RedPointInfo_ != null)
		{
			if (RedPointInfo_ == null)
			{
				RedPointInfo_ = new ProRedPointSystemInfo();
			}
			RedPointInfo.MergeFrom(p1.RedPointInfo);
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 18u:
				if (RedPointInfo_ == null)
				{
					RedPointInfo_ = new ProRedPointSystemInfo();
				}
				p1.ReadMessage(RedPointInfo_);
				break;
			}
		}
	}
}
