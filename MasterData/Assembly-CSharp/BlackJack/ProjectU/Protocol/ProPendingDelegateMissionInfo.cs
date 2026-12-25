using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPendingDelegateMissionInfo : IMessage<ProPendingDelegateMissionInfo>, IMessage, IEquatable<ProPendingDelegateMissionInfo>, IDeepCloneable<ProPendingDelegateMissionInfo>
{
	private static readonly MessageParser<ProPendingDelegateMissionInfo> _parser = new MessageParser<ProPendingDelegateMissionInfo>(() => new ProPendingDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int GuildSharedInfoFieldNumber = 3;

	private ProDelegateMissionGuildSharedInfo GuildSharedInfo_;

	public const int ReduceTimeSecondFieldNumber = 4;

	private int ReduceTimeSecond_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPendingDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(96);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildSharedInfo GuildSharedInfo
	{
		get
		{
			return GuildSharedInfo_;
		}
		set
		{
			GuildSharedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReduceTimeSecond
	{
		get
		{
			return ReduceTimeSecond_;
		}
		set
		{
			ReduceTimeSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPendingDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPendingDelegateMissionInfo(ProPendingDelegateMissionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Characters_ = p1.Characters_.Clone();
		GuildSharedInfo_ = ((p1.GuildSharedInfo_ != null) ? p1.GuildSharedInfo_.Clone() : null);
		ReduceTimeSecond_ = p1.ReduceTimeSecond_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPendingDelegateMissionInfo Clone()
	{
		return new ProPendingDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPendingDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPendingDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (!object.Equals(GuildSharedInfo, p1.GuildSharedInfo))
		{
			return false;
		}
		if (ReduceTimeSecond != p1.ReduceTimeSecond)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (GuildSharedInfo_ != null)
		{
			num ^= GuildSharedInfo.GetHashCode();
		}
		if (ReduceTimeSecond != 0)
		{
			num ^= ReduceTimeSecond.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (GuildSharedInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GuildSharedInfo);
		}
		if (ReduceTimeSecond != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ReduceTimeSecond);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (GuildSharedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildSharedInfo);
		}
		if (ReduceTimeSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReduceTimeSecond);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPendingDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		Characters_.Add(p1.Characters_);
		if (p1.GuildSharedInfo_ != null)
		{
			if (GuildSharedInfo_ == null)
			{
				GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
			}
			GuildSharedInfo.MergeFrom(p1.GuildSharedInfo);
		}
		if (p1.ReduceTimeSecond != 0)
		{
			ReduceTimeSecond = p1.ReduceTimeSecond;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 26u:
				if (GuildSharedInfo_ == null)
				{
					GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
				}
				p1.ReadMessage(GuildSharedInfo_);
				break;
			case 32u:
				ReduceTimeSecond = p1.ReadInt32();
				break;
			}
		}
	}
}
