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
	public ProSouShenGuildHallMonsterRefinerInfo(ProSouShenGuildHallMonsterRefinerInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		RolledCardIds_ = _1.RolledCardIds_.Clone();
		WeightRestoreTime_ = _1.WeightRestoreTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallMonsterRefinerInfo Clone()
	{
		return new ProSouShenGuildHallMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenGuildHallMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenGuildHallMonsterRefinerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!RolledCardIds_.Equals(_1.RolledCardIds_))
		{
			return false;
		}
		if (WeightRestoreTime != _1.WeightRestoreTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		RolledCardIds_.WriteTo(_1, _repeated_RolledCardIds_codec);
		if (WeightRestoreTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(WeightRestoreTime);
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
	public void MergeFrom(ProSouShenGuildHallMonsterRefinerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			RolledCardIds_.Add(_1.RolledCardIds_);
			if (_1.WeightRestoreTime != 0L)
			{
				WeightRestoreTime = _1.WeightRestoreTime;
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
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				RolledCardIds_.AddEntriesFrom(_1, _repeated_RolledCardIds_codec);
				break;
			case 24u:
				WeightRestoreTime = _1.ReadInt64();
				break;
			}
		}
	}
}
