using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralDataSectionNtf : IMessage<DunHuangMuralDataSectionNtf>, IMessage, IEquatable<DunHuangMuralDataSectionNtf>, IDeepCloneable<DunHuangMuralDataSectionNtf>
{
	private static readonly MessageParser<DunHuangMuralDataSectionNtf> _parser = new MessageParser<DunHuangMuralDataSectionNtf>(() => new DunHuangMuralDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DunHuangMuralInfoFieldNumber = 2;

	private ProDunHuangMuralInfo DunHuangMuralInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(62);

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
	public ProDunHuangMuralInfo DunHuangMuralInfo
	{
		get
		{
			return DunHuangMuralInfo_;
		}
		set
		{
			DunHuangMuralInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf(DunHuangMuralDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		DunHuangMuralInfo_ = ((p1.DunHuangMuralInfo_ != null) ? p1.DunHuangMuralInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf Clone()
	{
		return new DunHuangMuralDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DunHuangMuralDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralDataSectionNtf p1)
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
		if (!object.Equals(DunHuangMuralInfo, p1.DunHuangMuralInfo))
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
		if (DunHuangMuralInfo_ != null)
		{
			num ^= DunHuangMuralInfo.GetHashCode();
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
		if (DunHuangMuralInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DunHuangMuralInfo);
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
		if (DunHuangMuralInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DunHuangMuralInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DunHuangMuralDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.DunHuangMuralInfo_ != null)
		{
			if (DunHuangMuralInfo_ == null)
			{
				DunHuangMuralInfo_ = new ProDunHuangMuralInfo();
			}
			DunHuangMuralInfo.MergeFrom(p1.DunHuangMuralInfo);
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
				if (DunHuangMuralInfo_ == null)
				{
					DunHuangMuralInfo_ = new ProDunHuangMuralInfo();
				}
				p1.ReadMessage(DunHuangMuralInfo_);
				break;
			}
		}
	}
}
