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
	public ProPendingDelegateMissionInfo(ProPendingDelegateMissionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Characters_ = _1.Characters_.Clone();
		GuildSharedInfo_ = ((_1.GuildSharedInfo_ != null) ? _1.GuildSharedInfo_.Clone() : null);
		ReduceTimeSecond_ = _1.ReduceTimeSecond_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPendingDelegateMissionInfo Clone()
	{
		return new ProPendingDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPendingDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPendingDelegateMissionInfo _1)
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
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (!object.Equals(GuildSharedInfo, _1.GuildSharedInfo))
		{
			return false;
		}
		if (ReduceTimeSecond != _1.ReduceTimeSecond)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (GuildSharedInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(GuildSharedInfo);
		}
		if (ReduceTimeSecond != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ReduceTimeSecond);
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
	public void MergeFrom(ProPendingDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		Characters_.Add(_1.Characters_);
		if (_1.GuildSharedInfo_ != null)
		{
			if (GuildSharedInfo_ == null)
			{
				GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
			}
			GuildSharedInfo.MergeFrom(_1.GuildSharedInfo);
		}
		if (_1.ReduceTimeSecond != 0)
		{
			ReduceTimeSecond = _1.ReduceTimeSecond;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 26u:
				if (GuildSharedInfo_ == null)
				{
					GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
				}
				_1.ReadMessage(GuildSharedInfo_);
				break;
			case 32u:
				ReduceTimeSecond = _1.ReadInt32();
				break;
			}
		}
	}
}
