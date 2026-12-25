using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationBossBattleCreditGetReq : IMessage<GDTribulationBossBattleCreditGetReq>, IMessage, IEquatable<GDTribulationBossBattleCreditGetReq>, IDeepCloneable<GDTribulationBossBattleCreditGetReq>
{
	private static readonly MessageParser<GDTribulationBossBattleCreditGetReq> _parser = new MessageParser<GDTribulationBossBattleCreditGetReq>(() => new GDTribulationBossBattleCreditGetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int StageIndexFieldNumber = 3;

	private int StageIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationBossBattleCreditGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageIndex
	{
		get
		{
			return StageIndex_;
		}
		set
		{
			StageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleCreditGetReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleCreditGetReq(GDTribulationBossBattleCreditGetReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		StageIndex_ = p1.StageIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleCreditGetReq Clone()
	{
		return new GDTribulationBossBattleCreditGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationBossBattleCreditGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationBossBattleCreditGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (StageIndex != p1.StageIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (StageIndex != 0)
		{
			num ^= StageIndex.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (StageIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StageIndex);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (StageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationBossBattleCreditGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.StageIndex != 0)
			{
				StageIndex = p1.StageIndex;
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
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				StageIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
