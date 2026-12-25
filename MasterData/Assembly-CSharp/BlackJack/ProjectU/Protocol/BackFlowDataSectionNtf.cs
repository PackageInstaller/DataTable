using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BackFlowDataSectionNtf : IMessage<BackFlowDataSectionNtf>, IMessage, IEquatable<BackFlowDataSectionNtf>, IDeepCloneable<BackFlowDataSectionNtf>
{
	private static readonly MessageParser<BackFlowDataSectionNtf> _parser = new MessageParser<BackFlowDataSectionNtf>(() => new BackFlowDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int HeadlinesInfoFieldNumber = 2;

	private ProBackFlowHeadlinesInfo HeadlinesInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BackFlowDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(66);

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
	public ProBackFlowHeadlinesInfo HeadlinesInfo
	{
		get
		{
			return HeadlinesInfo_;
		}
		set
		{
			HeadlinesInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BackFlowDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BackFlowDataSectionNtf(BackFlowDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		HeadlinesInfo_ = ((p1.HeadlinesInfo_ != null) ? p1.HeadlinesInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowDataSectionNtf Clone()
	{
		return new BackFlowDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BackFlowDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowDataSectionNtf p1)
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
		if (!object.Equals(HeadlinesInfo, p1.HeadlinesInfo))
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
		if (HeadlinesInfo_ != null)
		{
			num ^= HeadlinesInfo.GetHashCode();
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
		if (HeadlinesInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(HeadlinesInfo);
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
		if (HeadlinesInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HeadlinesInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BackFlowDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.HeadlinesInfo_ != null)
		{
			if (HeadlinesInfo_ == null)
			{
				HeadlinesInfo_ = new ProBackFlowHeadlinesInfo();
			}
			HeadlinesInfo.MergeFrom(p1.HeadlinesInfo);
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
				if (HeadlinesInfo_ == null)
				{
					HeadlinesInfo_ = new ProBackFlowHeadlinesInfo();
				}
				p1.ReadMessage(HeadlinesInfo_);
				break;
			}
		}
	}
}
