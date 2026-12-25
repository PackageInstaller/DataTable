using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetMissionRewardReq : IMessage<BotGameGetMissionRewardReq>, IMessage, IEquatable<BotGameGetMissionRewardReq>, IDeepCloneable<BotGameGetMissionRewardReq>
{
	private static readonly MessageParser<BotGameGetMissionRewardReq> _parser = new MessageParser<BotGameGetMissionRewardReq>(() => new BotGameGetMissionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int MissionIdFieldNumber = 2;

	private int MissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetMissionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(12);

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
	public BotGameGetMissionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetMissionRewardReq(BotGameGetMissionRewardReq p1)
		: this()
	{
		MissionId_ = p1.MissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetMissionRewardReq Clone()
	{
		return new BotGameGetMissionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetMissionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetMissionRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MissionId != p1.MissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MissionId);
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
	public void MergeFrom(BotGameGetMissionRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.MissionId != 0)
			{
				MissionId = p1.MissionId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				MissionId = p1.ReadInt32();
			}
		}
	}
}
