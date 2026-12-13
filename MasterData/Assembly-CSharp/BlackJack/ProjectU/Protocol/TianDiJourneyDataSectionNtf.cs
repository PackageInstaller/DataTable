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
	public TianDiJourneyDataSectionNtf(TianDiJourneyDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		MilestoneInfo_ = ((_1.MilestoneInfo_ != null) ? _1.MilestoneInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiJourneyDataSectionNtf Clone()
	{
		return new TianDiJourneyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TianDiJourneyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiJourneyDataSectionNtf _1)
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
		if (!object.Equals(MilestoneInfo, _1.MilestoneInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (MilestoneInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(MilestoneInfo);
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
	public void MergeFrom(TianDiJourneyDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.MilestoneInfo_ != null)
		{
			if (MilestoneInfo_ == null)
			{
				MilestoneInfo_ = new ProTianDiJourneyMilestoneInfo();
			}
			MilestoneInfo.MergeFrom(_1.MilestoneInfo);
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
				if (MilestoneInfo_ == null)
				{
					MilestoneInfo_ = new ProTianDiJourneyMilestoneInfo();
				}
				_1.ReadMessage(MilestoneInfo_);
				break;
			}
		}
	}
}
