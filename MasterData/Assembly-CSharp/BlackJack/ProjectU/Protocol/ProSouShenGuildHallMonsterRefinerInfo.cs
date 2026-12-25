using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenGuildHallMonsterRefinerInfo : IMessage<ProSouShenGuildHallMonsterRefinerInfo>, IMessage, IEquatable<ProSouShenGuildHallMonsterRefinerInfo>, IDeepCloneable<ProSouShenGuildHallMonsterRefinerInfo>
{
	private static readonly MessageParser<ProSouShenGuildHallMonsterRefinerInfo> _parser = new MessageParser<ProSouShenGuildHallMonsterRefinerInfo>(() => new ProSouShenGuildHallMonsterRefinerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int RolledCardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RolledCardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RolledCardIds_ = new RepeatedField<int>();

	public const int WeightRestoreTimeFieldNumber = 3;

	private long WeightRestoreTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenGuildHallMonsterRefinerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RolledCardIds => RolledCardIds_;

	[DebuggerNonUserCode]
	public long WeightRestoreTime
	{
		get
		{
			return WeightRestoreTime_;
		}
		set
		{
			WeightRestoreTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallMonsterRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallMonsterRefinerInfo(ProSouShenGuildHallMonsterRefinerInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		RolledCardIds_ = p1.RolledCardIds_.Clone();
		WeightRestoreTime_ = p1.WeightRestoreTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallMonsterRefinerInfo Clone()
	{
		return new ProSouShenGuildHallMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenGuildHallMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenGuildHallMonsterRefinerInfo p1)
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
		if (!RolledCardIds_.Equals(p1.RolledCardIds_))
		{
			return false;
		}
		if (WeightRestoreTime != p1.WeightRestoreTime)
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
		num ^= RolledCardIds_.GetHashCode();
		if (WeightRestoreTime != 0L)
		{
			num ^= WeightRestoreTime.GetHashCode();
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
		RolledCardIds_.WriteTo(p1, _repeated_RolledCardIds_codec);
		if (WeightRestoreTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(WeightRestoreTime);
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
		num += RolledCardIds_.CalculateSize(_repeated_RolledCardIds_codec);
		if (WeightRestoreTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeightRestoreTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenGuildHallMonsterRefinerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			RolledCardIds_.Add(p1.RolledCardIds_);
			if (p1.WeightRestoreTime != 0L)
			{
				WeightRestoreTime = p1.WeightRestoreTime;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				RolledCardIds_.AddEntriesFrom(p1, _repeated_RolledCardIds_codec);
				break;
			case 24u:
				WeightRestoreTime = p1.ReadInt64();
				break;
			}
		}
	}
}
