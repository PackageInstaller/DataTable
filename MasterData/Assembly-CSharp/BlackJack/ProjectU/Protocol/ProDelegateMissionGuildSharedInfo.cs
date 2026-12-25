using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDelegateMissionGuildSharedInfo : IMessage<ProDelegateMissionGuildSharedInfo>, IMessage, IEquatable<ProDelegateMissionGuildSharedInfo>, IDeepCloneable<ProDelegateMissionGuildSharedInfo>
{
	private static readonly MessageParser<ProDelegateMissionGuildSharedInfo> _parser = new MessageParser<ProDelegateMissionGuildSharedInfo>(() => new ProDelegateMissionGuildSharedInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeqFieldNumber = 1;

	private ulong Seq_;

	public const int SharedAssistUsersFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_SharedAssistUsers_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> SharedAssistUsers_ = new RepeatedField<string>();

	public const int NextAskSharedTimeFieldNumber = 3;

	private long NextAskSharedTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDelegateMissionGuildSharedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(94);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Seq
	{
		get
		{
			return Seq_;
		}
		set
		{
			Seq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> SharedAssistUsers => SharedAssistUsers_;

	[DebuggerNonUserCode]
	public long NextAskSharedTime
	{
		get
		{
			return NextAskSharedTime_;
		}
		set
		{
			NextAskSharedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildSharedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildSharedInfo(ProDelegateMissionGuildSharedInfo p1)
		: this()
	{
		Seq_ = p1.Seq_;
		SharedAssistUsers_ = p1.SharedAssistUsers_.Clone();
		NextAskSharedTime_ = p1.NextAskSharedTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildSharedInfo Clone()
	{
		return new ProDelegateMissionGuildSharedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDelegateMissionGuildSharedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDelegateMissionGuildSharedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Seq != p1.Seq)
		{
			return false;
		}
		if (!SharedAssistUsers_.Equals(p1.SharedAssistUsers_))
		{
			return false;
		}
		if (NextAskSharedTime != p1.NextAskSharedTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Seq != 0L)
		{
			num ^= Seq.GetHashCode();
		}
		num ^= SharedAssistUsers_.GetHashCode();
		if (NextAskSharedTime != 0L)
		{
			num ^= NextAskSharedTime.GetHashCode();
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
		if (Seq != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(Seq);
		}
		SharedAssistUsers_.WriteTo(p1, _repeated_SharedAssistUsers_codec);
		if (NextAskSharedTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(NextAskSharedTime);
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
		if (Seq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Seq);
		}
		num += SharedAssistUsers_.CalculateSize(_repeated_SharedAssistUsers_codec);
		if (NextAskSharedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextAskSharedTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDelegateMissionGuildSharedInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Seq != 0L)
			{
				Seq = p1.Seq;
			}
			SharedAssistUsers_.Add(p1.SharedAssistUsers_);
			if (p1.NextAskSharedTime != 0L)
			{
				NextAskSharedTime = p1.NextAskSharedTime;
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
				Seq = p1.ReadUInt64();
				break;
			case 18u:
				SharedAssistUsers_.AddEntriesFrom(p1, _repeated_SharedAssistUsers_codec);
				break;
			case 24u:
				NextAskSharedTime = p1.ReadInt64();
				break;
			}
		}
	}
}
