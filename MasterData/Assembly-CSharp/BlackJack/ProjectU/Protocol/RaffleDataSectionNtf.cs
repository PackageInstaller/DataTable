using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RaffleDataSectionNtf : IMessage<RaffleDataSectionNtf>, IMessage, IEquatable<RaffleDataSectionNtf>, IDeepCloneable<RaffleDataSectionNtf>
{
	private static readonly MessageParser<RaffleDataSectionNtf> _parser = new MessageParser<RaffleDataSectionNtf>(() => new RaffleDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int RaffleFieldNumber = 2;

	private ProRaffle Raffle_;

	[DebuggerNonUserCode]
	public static MessageParser<RaffleDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(57);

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
	public ProRaffle Raffle
	{
		get
		{
			return Raffle_;
		}
		set
		{
			Raffle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RaffleDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RaffleDataSectionNtf(RaffleDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Raffle_ = ((_1.Raffle_ != null) ? _1.Raffle_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RaffleDataSectionNtf Clone()
	{
		return new RaffleDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RaffleDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RaffleDataSectionNtf _1)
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
		if (!object.Equals(Raffle, _1.Raffle))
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
		if (Raffle_ != null)
		{
			num ^= Raffle.GetHashCode();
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
		if (Raffle_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Raffle);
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
		if (Raffle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Raffle);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RaffleDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.Raffle_ != null)
		{
			if (Raffle_ == null)
			{
				Raffle_ = new ProRaffle();
			}
			Raffle.MergeFrom(_1.Raffle);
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
				if (Raffle_ == null)
				{
					Raffle_ = new ProRaffle();
				}
				_1.ReadMessage(Raffle_);
				break;
			}
		}
	}
}
