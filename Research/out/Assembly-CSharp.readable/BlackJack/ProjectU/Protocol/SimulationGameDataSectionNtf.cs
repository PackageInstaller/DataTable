using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameDataSectionNtf : IMessage<SimulationGameDataSectionNtf>, IMessage, IEquatable<SimulationGameDataSectionNtf>, IDeepCloneable<SimulationGameDataSectionNtf>
{
	private static readonly MessageParser<SimulationGameDataSectionNtf> _parser = new MessageParser<SimulationGameDataSectionNtf>(() => new SimulationGameDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProSimulationGameInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProSimulationGameInfo.Parser);

	private readonly RepeatedField<ProSimulationGameInfo> Infos_ = new RepeatedField<ProSimulationGameInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(103);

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
	public RepeatedField<ProSimulationGameInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public SimulationGameDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameDataSectionNtf(SimulationGameDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Infos_ = p1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameDataSectionNtf Clone()
	{
		return new SimulationGameDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameDataSectionNtf p1)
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
		if (!Infos_.Equals(p1.Infos_))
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
		num ^= Infos_.GetHashCode();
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
		Infos_.WriteTo(p1, _repeated_Infos_codec);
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
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Infos_.Add(p1.Infos_);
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
			case 18u:
				Infos_.AddEntriesFrom(p1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
