using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiJourneyDataSectionNtf : IMessage<TianDiJourneyDataSectionNtf>, IMessage, IEquatable<TianDiJourneyDataSectionNtf>, IDeepCloneable<TianDiJourneyDataSectionNtf>
{
	private static readonly MessageParser<TianDiJourneyDataSectionNtf> _parser = new MessageParser<TianDiJourneyDataSectionNtf>(() => new TianDiJourneyDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int MilestoneInfoFieldNumber = 2;

	private ProTianDiJourneyMilestoneInfo MilestoneInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TianDiJourneyDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(60);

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
	public ProTianDiJourneyMilestoneInfo MilestoneInfo
	{
		get
		{
			return MilestoneInfo_;
		}
		set
		{
			MilestoneInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TianDiJourneyDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public TianDiJourneyDataSectionNtf(TianDiJourneyDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		MilestoneInfo_ = ((p1.MilestoneInfo_ != null) ? p1.MilestoneInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiJourneyDataSectionNtf Clone()
	{
		return new TianDiJourneyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiJourneyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiJourneyDataSectionNtf p1)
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
		if (!object.Equals(MilestoneInfo, p1.MilestoneInfo))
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
		if (MilestoneInfo_ != null)
		{
			num ^= MilestoneInfo.GetHashCode();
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
		if (MilestoneInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(MilestoneInfo);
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
		if (MilestoneInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MilestoneInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiJourneyDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.MilestoneInfo_ != null)
		{
			if (MilestoneInfo_ == null)
			{
				MilestoneInfo_ = new ProTianDiJourneyMilestoneInfo();
			}
			MilestoneInfo.MergeFrom(p1.MilestoneInfo);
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
				if (MilestoneInfo_ == null)
				{
					MilestoneInfo_ = new ProTianDiJourneyMilestoneInfo();
				}
				p1.ReadMessage(MilestoneInfo_);
				break;
			}
		}
	}
}
