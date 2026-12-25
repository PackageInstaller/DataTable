using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class HeadFrameRank2Id : IMessage<HeadFrameRank2Id>, IMessage, IEquatable<HeadFrameRank2Id>, IDeepCloneable<HeadFrameRank2Id>
{
	private static readonly MessageParser<HeadFrameRank2Id> _parser = new MessageParser<HeadFrameRank2Id>(() => new HeadFrameRank2Id());

	private UnknownFieldSet _unknownFields;

	public const int RankFieldNumber = 1;

	private int Rank_;

	public const int HeadFrameIdFieldNumber = 2;

	private int HeadFrameId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadFrameRank2Id> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(116);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeadFrameId
	{
		get
		{
			return HeadFrameId_;
		}
		set
		{
			HeadFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HeadFrameRank2Id()
	{
	}

	[DebuggerNonUserCode]
	public HeadFrameRank2Id(HeadFrameRank2Id p1)
		: this()
	{
		Rank_ = p1.Rank_;
		HeadFrameId_ = p1.HeadFrameId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadFrameRank2Id Clone()
	{
		return new HeadFrameRank2Id(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HeadFrameRank2Id);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadFrameRank2Id p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (HeadFrameId != p1.HeadFrameId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (HeadFrameId != 0)
		{
			num ^= HeadFrameId.GetHashCode();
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
		if (Rank != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Rank);
		}
		if (HeadFrameId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HeadFrameId);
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
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (HeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HeadFrameRank2Id p1)
	{
		if (p1 != null)
		{
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			if (p1.HeadFrameId != 0)
			{
				HeadFrameId = p1.HeadFrameId;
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
				Rank = p1.ReadInt32();
				break;
			case 16u:
				HeadFrameId = p1.ReadInt32();
				break;
			}
		}
	}
}
