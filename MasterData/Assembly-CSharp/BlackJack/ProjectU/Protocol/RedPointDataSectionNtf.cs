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
	public RedPointDataSectionNtf(RedPointDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		RedPointInfo_ = ((_1.RedPointInfo_ != null) ? _1.RedPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RedPointDataSectionNtf Clone()
	{
		return new RedPointDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RedPointDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RedPointDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!object.Equals(RedPointInfo, _1.RedPointInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (RedPointInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(RedPointInfo);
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
	public void MergeFrom(RedPointDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.RedPointInfo_ != null)
		{
			if (RedPointInfo_ == null)
			{
				RedPointInfo_ = new ProRedPointSystemInfo();
			}
			RedPointInfo.MergeFrom(_1.RedPointInfo);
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				if (RedPointInfo_ == null)
				{
					RedPointInfo_ = new ProRedPointSystemInfo();
				}
				_1.ReadMessage(RedPointInfo_);
				break;
			}
		}
	}
}
