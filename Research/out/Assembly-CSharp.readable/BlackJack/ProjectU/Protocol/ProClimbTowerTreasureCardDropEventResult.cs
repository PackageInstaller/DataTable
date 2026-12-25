using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerTreasureCardDropEventResult : IMessage<ProClimbTowerTreasureCardDropEventResult>, IMessage, IEquatable<ProClimbTowerTreasureCardDropEventResult>, IDeepCloneable<ProClimbTowerTreasureCardDropEventResult>
{
	private static readonly MessageParser<ProClimbTowerTreasureCardDropEventResult> _parser = new MessageParser<ProClimbTowerTreasureCardDropEventResult>(() => new ProClimbTowerTreasureCardDropEventResult());

	private UnknownFieldSet _unknownFields;

	public const int TreasureCardIdFieldNumber = 1;

	private int TreasureCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerTreasureCardDropEventResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(18);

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
	public ProClimbTowerTreasureCardDropEventResult()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventResult(ProClimbTowerTreasureCardDropEventResult p1)
		: this()
	{
		TreasureCardId_ = p1.TreasureCardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventResult Clone()
	{
		return new ProClimbTowerTreasureCardDropEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerTreasureCardDropEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTreasureCardDropEventResult p1)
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
	public void MergeFrom(ProClimbTowerTreasureCardDropEventResult p1)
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
