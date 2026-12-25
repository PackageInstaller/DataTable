using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaPlayerSimpleInfo : IMessage<ProArenaPlayerSimpleInfo>, IMessage, IEquatable<ProArenaPlayerSimpleInfo>, IDeepCloneable<ProArenaPlayerSimpleInfo>
{
	private static readonly MessageParser<ProArenaPlayerSimpleInfo> _parser = new MessageParser<ProArenaPlayerSimpleInfo>(() => new ProArenaPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpeInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpeInfo_;

	public const int ArenaPointsFieldNumber = 2;

	private uint ArenaPoints_;

	public const int DefensiveBattlePowerFieldNumber = 3;

	private int DefensiveBattlePower_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(174);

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
	public int DefensiveBattlePower
	{
		get
		{
			return DefensiveBattlePower_;
		}
		set
		{
			DefensiveBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerSimpleInfo(ProArenaPlayerSimpleInfo p1)
		: this()
	{
		SimpeInfo_ = ((p1.SimpeInfo_ != null) ? p1.SimpeInfo_.Clone() : null);
		ArenaPoints_ = p1.ArenaPoints_;
		DefensiveBattlePower_ = p1.DefensiveBattlePower_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerSimpleInfo Clone()
	{
		return new ProArenaPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaPlayerSimpleInfo p1)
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
		if (ArenaPoints != p1.ArenaPoints)
		{
			return false;
		}
		if (DefensiveBattlePower != p1.DefensiveBattlePower)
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
		if (ArenaPoints != 0)
		{
			num ^= ArenaPoints.GetHashCode();
		}
		if (DefensiveBattlePower != 0)
		{
			num ^= DefensiveBattlePower.GetHashCode();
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
		if (ArenaPoints != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt32(ArenaPoints);
		}
		if (DefensiveBattlePower != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DefensiveBattlePower);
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
		if (ArenaPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ArenaPoints);
		}
		if (DefensiveBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefensiveBattlePower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaPlayerSimpleInfo p1)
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
		if (p1.ArenaPoints != 0)
		{
			ArenaPoints = p1.ArenaPoints;
		}
		if (p1.DefensiveBattlePower != 0)
		{
			DefensiveBattlePower = p1.DefensiveBattlePower;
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
				ArenaPoints = p1.ReadUInt32();
				break;
			case 24u:
				DefensiveBattlePower = p1.ReadInt32();
				break;
			}
		}
	}
}
