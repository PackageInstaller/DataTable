using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaTopRankPlayer : IMessage<ProArenaTopRankPlayer>, IMessage, IEquatable<ProArenaTopRankPlayer>, IDeepCloneable<ProArenaTopRankPlayer>
{
	private static readonly MessageParser<ProArenaTopRankPlayer> _parser = new MessageParser<ProArenaTopRankPlayer>(() => new ProArenaTopRankPlayer());

	private UnknownFieldSet _unknownFields;

	public const int SimpeInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpeInfo_;

	public const int ArenaLevelFieldNumber = 2;

	private int ArenaLevel_;

	public const int ArenaPointsFieldNumber = 3;

	private uint ArenaPoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaTopRankPlayer> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo SimpeInfo
	{
		get
		{
			return SimpeInfo_;
		}
		set
		{
			SimpeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaLevel
	{
		get
		{
			return ArenaLevel_;
		}
		set
		{
			ArenaLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ArenaPoints
	{
		get
		{
			return ArenaPoints_;
		}
		set
		{
			ArenaPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaTopRankPlayer()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaTopRankPlayer(ProArenaTopRankPlayer p1)
		: this()
	{
		SimpeInfo_ = ((p1.SimpeInfo_ != null) ? p1.SimpeInfo_.Clone() : null);
		ArenaLevel_ = p1.ArenaLevel_;
		ArenaPoints_ = p1.ArenaPoints_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaTopRankPlayer Clone()
	{
		return new ProArenaTopRankPlayer(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaTopRankPlayer);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaTopRankPlayer p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpeInfo, p1.SimpeInfo))
		{
			return false;
		}
		if (ArenaLevel != p1.ArenaLevel)
		{
			return false;
		}
		if (ArenaPoints != p1.ArenaPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SimpeInfo_ != null)
		{
			num ^= SimpeInfo.GetHashCode();
		}
		if (ArenaLevel != 0)
		{
			num ^= ArenaLevel.GetHashCode();
		}
		if (ArenaPoints != 0)
		{
			num ^= ArenaPoints.GetHashCode();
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
		if (SimpeInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SimpeInfo);
		}
		if (ArenaLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ArenaLevel);
		}
		if (ArenaPoints != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt32(ArenaPoints);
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
		if (SimpeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpeInfo);
		}
		if (ArenaLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaLevel);
		}
		if (ArenaPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ArenaPoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaTopRankPlayer p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SimpeInfo_ != null)
		{
			if (SimpeInfo_ == null)
			{
				SimpeInfo_ = new ProPlayerSimplestInfo();
			}
			SimpeInfo.MergeFrom(p1.SimpeInfo);
		}
		if (p1.ArenaLevel != 0)
		{
			ArenaLevel = p1.ArenaLevel;
		}
		if (p1.ArenaPoints != 0)
		{
			ArenaPoints = p1.ArenaPoints;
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
			case 10u:
				if (SimpeInfo_ == null)
				{
					SimpeInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(SimpeInfo_);
				break;
			case 16u:
				ArenaLevel = p1.ReadInt32();
				break;
			case 24u:
				ArenaPoints = p1.ReadUInt32();
				break;
			}
		}
	}
}
