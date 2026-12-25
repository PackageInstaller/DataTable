using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProVoteResultInfo : IMessage<ProVoteResultInfo>, IMessage, IEquatable<ProVoteResultInfo>, IDeepCloneable<ProVoteResultInfo>
{
	private static readonly MessageParser<ProVoteResultInfo> _parser = new MessageParser<ProVoteResultInfo>(() => new ProVoteResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int TionsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_Tions_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> Tions_ = new MapField<int, int>();

	public const int VoteIdFieldNumber = 2;

	private int VoteId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProVoteResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => VoteReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Tions => Tions_;

	[DebuggerNonUserCode]
	public int VoteId
	{
		get
		{
			return VoteId_;
		}
		set
		{
			VoteId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProVoteResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProVoteResultInfo(ProVoteResultInfo p1)
		: this()
	{
		Tions_ = p1.Tions_.Clone();
		VoteId_ = p1.VoteId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProVoteResultInfo Clone()
	{
		return new ProVoteResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProVoteResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProVoteResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Tions.Equals(p1.Tions))
		{
			return false;
		}
		if (VoteId != p1.VoteId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Tions.GetHashCode();
		if (VoteId != 0)
		{
			num ^= VoteId.GetHashCode();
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
		Tions_.WriteTo(p1, _map_Tions_codec);
		if (VoteId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(VoteId);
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
		num += Tions_.CalculateSize(_map_Tions_codec);
		if (VoteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoteId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProVoteResultInfo p1)
	{
		if (p1 != null)
		{
			Tions_.Add(p1.Tions_);
			if (p1.VoteId != 0)
			{
				VoteId = p1.VoteId;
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
			case 10u:
				Tions_.AddEntriesFrom(p1, _map_Tions_codec);
				break;
			case 16u:
				VoteId = p1.ReadInt32();
				break;
			}
		}
	}
}
