using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildRedPointPushlishDelegateMissionInfo : IMessage<ProGuildRedPointPushlishDelegateMissionInfo>, IMessage, IEquatable<ProGuildRedPointPushlishDelegateMissionInfo>, IDeepCloneable<ProGuildRedPointPushlishDelegateMissionInfo>
{
	private static readonly MessageParser<ProGuildRedPointPushlishDelegateMissionInfo> _parser = new MessageParser<ProGuildRedPointPushlishDelegateMissionInfo>(() => new ProGuildRedPointPushlishDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int PushlishUserIdFieldNumber = 1;

	private string PushlishUserId_ = "";

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildRedPointPushlishDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(86);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string PushlishUserId
	{
		get
		{
			return PushlishUserId_;
		}
		set
		{
			PushlishUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointPushlishDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointPushlishDelegateMissionInfo(ProGuildRedPointPushlishDelegateMissionInfo p1)
		: this()
	{
		PushlishUserId_ = p1.PushlishUserId_;
		DelegateMissionId_ = p1.DelegateMissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointPushlishDelegateMissionInfo Clone()
	{
		return new ProGuildRedPointPushlishDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildRedPointPushlishDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildRedPointPushlishDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PushlishUserId != p1.PushlishUserId)
		{
			return false;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PushlishUserId.Length != 0)
		{
			num ^= PushlishUserId.GetHashCode();
		}
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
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
		if (PushlishUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(PushlishUserId);
		}
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DelegateMissionId);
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
		if (PushlishUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PushlishUserId);
		}
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildRedPointPushlishDelegateMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PushlishUserId.Length != 0)
			{
				PushlishUserId = p1.PushlishUserId;
			}
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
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
				PushlishUserId = p1.ReadString();
				break;
			case 16u:
				DelegateMissionId = p1.ReadInt32();
				break;
			}
		}
	}
}
