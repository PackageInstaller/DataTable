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
	public ProArenaTopRankPlayer(ProArenaTopRankPlayer _1)
		: this()
	{
		SimpeInfo_ = ((_1.SimpeInfo_ != null) ? _1.SimpeInfo_.Clone() : null);
		ArenaLevel_ = _1.ArenaLevel_;
		ArenaPoints_ = _1.ArenaPoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaTopRankPlayer Clone()
	{
		return new ProArenaTopRankPlayer(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArenaTopRankPlayer);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaTopRankPlayer _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpeInfo, _1.SimpeInfo))
		{
			return false;
		}
		if (ArenaLevel != _1.ArenaLevel)
		{
			return false;
		}
		if (ArenaPoints != _1.ArenaPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SimpeInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SimpeInfo);
		}
		if (ArenaLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ArenaLevel);
		}
		if (ArenaPoints != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt32(ArenaPoints);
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
	public void MergeFrom(ProArenaTopRankPlayer _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SimpeInfo_ != null)
		{
			if (SimpeInfo_ == null)
			{
				SimpeInfo_ = new ProPlayerSimplestInfo();
			}
			SimpeInfo.MergeFrom(_1.SimpeInfo);
		}
		if (_1.ArenaLevel != 0)
		{
			ArenaLevel = _1.ArenaLevel;
		}
		if (_1.ArenaPoints != 0)
		{
			ArenaPoints = _1.ArenaPoints;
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
			case 10u:
				if (SimpeInfo_ == null)
				{
					SimpeInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(SimpeInfo_);
				break;
			case 16u:
				ArenaLevel = _1.ReadInt32();
				break;
			case 24u:
				ArenaPoints = _1.ReadUInt32();
				break;
			}
		}
	}
}
