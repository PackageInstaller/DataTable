using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleMapInfo : IMessage<ProPeakArenaBattleMapInfo>, IMessage, IEquatable<ProPeakArenaBattleMapInfo>, IDeepCloneable<ProPeakArenaBattleMapInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleMapInfo> _parser = new MessageParser<ProPeakArenaBattleMapInfo>(() => new ProPeakArenaBattleMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int MapIdFieldNumber = 1;

	private int MapId_;

	public const int BattleNumFieldNumber = 2;

	private int BattleNum_;

	public const int WinNumFieldNumber = 3;

	private int WinNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(74);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleNum
	{
		get
		{
			return BattleNum_;
		}
		set
		{
			BattleNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinNum
	{
		get
		{
			return WinNum_;
		}
		set
		{
			WinNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleMapInfo(ProPeakArenaBattleMapInfo _1)
		: this()
	{
		MapId_ = _1.MapId_;
		BattleNum_ = _1.BattleNum_;
		WinNum_ = _1.WinNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleMapInfo Clone()
	{
		return new ProPeakArenaBattleMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleMapInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (BattleNum != _1.BattleNum)
		{
			return false;
		}
		if (WinNum != _1.WinNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (BattleNum != 0)
		{
			num ^= BattleNum.GetHashCode();
		}
		if (WinNum != 0)
		{
			num ^= WinNum.GetHashCode();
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
		if (MapId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MapId);
		}
		if (BattleNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleNum);
		}
		if (WinNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WinNum);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (BattleNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleNum);
		}
		if (WinNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleMapInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MapId != 0)
			{
				MapId = _1.MapId;
			}
			if (_1.BattleNum != 0)
			{
				BattleNum = _1.BattleNum;
			}
			if (_1.WinNum != 0)
			{
				WinNum = _1.WinNum;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				MapId = _1.ReadInt32();
				break;
			case 16u:
				BattleNum = _1.ReadInt32();
				break;
			case 24u:
				WinNum = _1.ReadInt32();
				break;
			}
		}
	}
}
