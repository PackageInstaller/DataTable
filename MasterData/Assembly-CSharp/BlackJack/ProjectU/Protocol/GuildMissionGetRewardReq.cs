using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildMissionGetRewardReq : IMessage<GuildMissionGetRewardReq>, IMessage, IEquatable<GuildMissionGetRewardReq>, IDeepCloneable<GuildMissionGetRewardReq>
{
	private static readonly MessageParser<GuildMissionGetRewardReq> _parser = new MessageParser<GuildMissionGetRewardReq>(() => new GuildMissionGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int MissionIdFieldNumber = 1;

	private int MissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildMissionGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(78);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildMissionGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildMissionGetRewardReq(GuildMissionGetRewardReq _1)
		: this()
	{
		MissionId_ = _1.MissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildMissionGetRewardReq Clone()
	{
		return new GuildMissionGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildMissionGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildMissionGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MissionId != _1.MissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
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
		if (MissionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MissionId);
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
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildMissionGetRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.MissionId != 0)
			{
				MissionId = _1.MissionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				MissionId = _1.ReadInt32();
			}
		}
	}
}
