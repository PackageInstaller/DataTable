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
	public ProGuildRedPointPushlishDelegateMissionInfo(ProGuildRedPointPushlishDelegateMissionInfo _1)
		: this()
	{
		PushlishUserId_ = _1.PushlishUserId_;
		DelegateMissionId_ = _1.DelegateMissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointPushlishDelegateMissionInfo Clone()
	{
		return new ProGuildRedPointPushlishDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildRedPointPushlishDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildRedPointPushlishDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PushlishUserId != _1.PushlishUserId)
		{
			return false;
		}
		if (DelegateMissionId != _1.DelegateMissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PushlishUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(PushlishUserId);
		}
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DelegateMissionId);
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
	public void MergeFrom(ProGuildRedPointPushlishDelegateMissionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PushlishUserId.Length != 0)
			{
				PushlishUserId = _1.PushlishUserId;
			}
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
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
			case 10u:
				PushlishUserId = _1.ReadString();
				break;
			case 16u:
				DelegateMissionId = _1.ReadInt32();
				break;
			}
		}
	}
}
