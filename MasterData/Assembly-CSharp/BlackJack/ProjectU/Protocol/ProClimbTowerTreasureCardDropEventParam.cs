using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerTreasureCardDropEventParam : IMessage<ProClimbTowerTreasureCardDropEventParam>, IMessage, IEquatable<ProClimbTowerTreasureCardDropEventParam>, IDeepCloneable<ProClimbTowerTreasureCardDropEventParam>
{
	private static readonly MessageParser<ProClimbTowerTreasureCardDropEventParam> _parser = new MessageParser<ProClimbTowerTreasureCardDropEventParam>(() => new ProClimbTowerTreasureCardDropEventParam());

	private UnknownFieldSet _unknownFields;

	public const int TreasureCardIdFieldNumber = 1;

	private int TreasureCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerTreasureCardDropEventParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TreasureCardId
	{
		get
		{
			return TreasureCardId_;
		}
		set
		{
			TreasureCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventParam()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventParam(ProClimbTowerTreasureCardDropEventParam p1)
		: this()
	{
		TreasureCardId_ = p1.TreasureCardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventParam Clone()
	{
		return new ProClimbTowerTreasureCardDropEventParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerTreasureCardDropEventParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTreasureCardDropEventParam p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TreasureCardId != p1.TreasureCardId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TreasureCardId != 0)
		{
			num ^= TreasureCardId.GetHashCode();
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
		if (TreasureCardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TreasureCardId);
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
		if (TreasureCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureCardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerTreasureCardDropEventParam p1)
	{
		if (p1 != null)
		{
			if (p1.TreasureCardId != 0)
			{
				TreasureCardId = p1.TreasureCardId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TreasureCardId = p1.ReadInt32();
			}
		}
	}
}
