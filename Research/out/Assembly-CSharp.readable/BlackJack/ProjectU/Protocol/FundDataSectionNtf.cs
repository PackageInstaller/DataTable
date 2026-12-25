using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FundDataSectionNtf : IMessage<FundDataSectionNtf>, IMessage, IEquatable<FundDataSectionNtf>, IDeepCloneable<FundDataSectionNtf>
{
	private static readonly MessageParser<FundDataSectionNtf> _parser = new MessageParser<FundDataSectionNtf>(() => new FundDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int FundInfoFieldNumber = 2;

	private ProFundInfo FundInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FundDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(49);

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
	public ProFundInfo FundInfo
	{
		get
		{
			return FundInfo_;
		}
		set
		{
			FundInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FundDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FundDataSectionNtf(FundDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		FundInfo_ = ((p1.FundInfo_ != null) ? p1.FundInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FundDataSectionNtf Clone()
	{
		return new FundDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FundDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FundDataSectionNtf p1)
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
		if (!object.Equals(FundInfo, p1.FundInfo))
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
		if (FundInfo_ != null)
		{
			num ^= FundInfo.GetHashCode();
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
		if (FundInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(FundInfo);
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
		if (FundInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FundInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FundDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.FundInfo_ != null)
		{
			if (FundInfo_ == null)
			{
				FundInfo_ = new ProFundInfo();
			}
			FundInfo.MergeFrom(p1.FundInfo);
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
				if (FundInfo_ == null)
				{
					FundInfo_ = new ProFundInfo();
				}
				p1.ReadMessage(FundInfo_);
				break;
			}
		}
	}
}
