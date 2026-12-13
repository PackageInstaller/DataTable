using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerTreasureCardInfo : IMessage<ProClimbTowerTreasureCardInfo>, IMessage, IEquatable<ProClimbTowerTreasureCardInfo>, IDeepCloneable<ProClimbTowerTreasureCardInfo>
{
	private static readonly MessageParser<ProClimbTowerTreasureCardInfo> _parser = new MessageParser<ProClimbTowerTreasureCardInfo>(() => new ProClimbTowerTreasureCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int TreasureIdFieldNumber = 1;

	private int TreasureId_;

	public const int TreasureCountFieldNumber = 2;

	private int TreasureCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerTreasureCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(216);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TreasureId
	{
		get
		{
			return TreasureId_;
		}
		set
		{
			TreasureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureCount
	{
		get
		{
			return TreasureCount_;
		}
		set
		{
			TreasureCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardInfo(ProClimbTowerTreasureCardInfo _1)
		: this()
	{
		TreasureId_ = _1.TreasureId_;
		TreasureCount_ = _1.TreasureCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardInfo Clone()
	{
		return new ProClimbTowerTreasureCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerTreasureCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTreasureCardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TreasureId != _1.TreasureId)
		{
			return false;
		}
		if (TreasureCount != _1.TreasureCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TreasureId != 0)
		{
			num ^= TreasureId.GetHashCode();
		}
		if (TreasureCount != 0)
		{
			num ^= TreasureCount.GetHashCode();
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
		if (TreasureId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TreasureId);
		}
		if (TreasureCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TreasureCount);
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
		if (TreasureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureId);
		}
		if (TreasureCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerTreasureCardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TreasureId != 0)
			{
				TreasureId = _1.TreasureId;
			}
			if (_1.TreasureCount != 0)
			{
				TreasureCount = _1.TreasureCount;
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
				TreasureId = _1.ReadInt32();
				break;
			case 16u:
				TreasureCount = _1.ReadInt32();
				break;
			}
		}
	}
}
