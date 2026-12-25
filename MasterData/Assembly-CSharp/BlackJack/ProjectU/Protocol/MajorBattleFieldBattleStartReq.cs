using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldBattleStartReq : IMessage<MajorBattleFieldBattleStartReq>, IMessage, IEquatable<MajorBattleFieldBattleStartReq>, IDeepCloneable<MajorBattleFieldBattleStartReq>
{
	private static readonly MessageParser<MajorBattleFieldBattleStartReq> _parser = new MessageParser<MajorBattleFieldBattleStartReq>(() => new MajorBattleFieldBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int TeamIdFieldNumber = 2;

	private int TeamId_;

	public const int PathGridIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PathGridIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PathGridIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(16);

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
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PathGridIds => PathGridIds_;

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleStartReq(MajorBattleFieldBattleStartReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		TeamId_ = p1.TeamId_;
		PathGridIds_ = p1.PathGridIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleStartReq Clone()
	{
		return new MajorBattleFieldBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldBattleStartReq p1)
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
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!PathGridIds_.Equals(p1.PathGridIds_))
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
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= PathGridIds_.GetHashCode();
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
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamId);
		}
		PathGridIds_.WriteTo(p1, _repeated_PathGridIds_codec);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += PathGridIds_.CalculateSize(_repeated_PathGridIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			PathGridIds_.Add(p1.PathGridIds_);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				TeamId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PathGridIds_.AddEntriesFrom(p1, _repeated_PathGridIds_codec);
				break;
			}
		}
	}
}
