using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ComposeDataSectionNtf : IMessage<ComposeDataSectionNtf>, IMessage, IEquatable<ComposeDataSectionNtf>, IDeepCloneable<ComposeDataSectionNtf>
{
	private static readonly MessageParser<ComposeDataSectionNtf> _parser = new MessageParser<ComposeDataSectionNtf>(() => new ComposeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SelectTimesFieldNumber = 2;

	private int SelectTimes_;

	public const int EnergyConsumeCount4WakanFieldNumber = 3;

	private int EnergyConsumeCount4Wakan_;

	[DebuggerNonUserCode]
	public static MessageParser<ComposeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(19);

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
	public int SelectTimes
	{
		get
		{
			return SelectTimes_;
		}
		set
		{
			SelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyConsumeCount4Wakan
	{
		get
		{
			return EnergyConsumeCount4Wakan_;
		}
		set
		{
			EnergyConsumeCount4Wakan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ComposeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ComposeDataSectionNtf(ComposeDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		SelectTimes_ = p1.SelectTimes_;
		EnergyConsumeCount4Wakan_ = p1.EnergyConsumeCount4Wakan_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComposeDataSectionNtf Clone()
	{
		return new ComposeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ComposeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComposeDataSectionNtf p1)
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
		if (SelectTimes != p1.SelectTimes)
		{
			return false;
		}
		if (EnergyConsumeCount4Wakan != p1.EnergyConsumeCount4Wakan)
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
		if (SelectTimes != 0)
		{
			num ^= SelectTimes.GetHashCode();
		}
		if (EnergyConsumeCount4Wakan != 0)
		{
			num ^= EnergyConsumeCount4Wakan.GetHashCode();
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
		if (SelectTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectTimes);
		}
		if (EnergyConsumeCount4Wakan != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EnergyConsumeCount4Wakan);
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
		if (SelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimes);
		}
		if (EnergyConsumeCount4Wakan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyConsumeCount4Wakan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ComposeDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.SelectTimes != 0)
			{
				SelectTimes = p1.SelectTimes;
			}
			if (p1.EnergyConsumeCount4Wakan != 0)
			{
				EnergyConsumeCount4Wakan = p1.EnergyConsumeCount4Wakan;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 16u:
				SelectTimes = p1.ReadInt32();
				break;
			case 24u:
				EnergyConsumeCount4Wakan = p1.ReadInt32();
				break;
			}
		}
	}
}
