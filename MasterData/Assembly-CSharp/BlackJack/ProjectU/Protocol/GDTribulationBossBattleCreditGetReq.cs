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
	public GDTribulationBossBattleCreditGetReq(GDTribulationBossBattleCreditGetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		StageIndex_ = _1.StageIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleCreditGetReq Clone()
	{
		return new GDTribulationBossBattleCreditGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationBossBattleCreditGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationBossBattleCreditGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (StageIndex != _1.StageIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (StageIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StageIndex);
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
	public void MergeFrom(GDTribulationBossBattleCreditGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.StageIndex != 0)
			{
				StageIndex = _1.StageIndex;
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
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				StageIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
