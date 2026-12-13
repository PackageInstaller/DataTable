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
	public BackFlowDataSectionNtf(BackFlowDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		HeadlinesInfo_ = ((_1.HeadlinesInfo_ != null) ? _1.HeadlinesInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowDataSectionNtf Clone()
	{
		return new BackFlowDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BackFlowDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowDataSectionNtf _1)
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
		if (!object.Equals(HeadlinesInfo, _1.HeadlinesInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (HeadlinesInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(HeadlinesInfo);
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
	public void MergeFrom(BackFlowDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.HeadlinesInfo_ != null)
		{
			if (HeadlinesInfo_ == null)
			{
				HeadlinesInfo_ = new ProBackFlowHeadlinesInfo();
			}
			HeadlinesInfo.MergeFrom(_1.HeadlinesInfo);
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
				if (HeadlinesInfo_ == null)
				{
					HeadlinesInfo_ = new ProBackFlowHeadlinesInfo();
				}
				_1.ReadMessage(HeadlinesInfo_);
				break;
			}
		}
	}
}
