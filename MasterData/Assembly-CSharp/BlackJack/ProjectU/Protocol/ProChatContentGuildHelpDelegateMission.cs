using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentGuildHelpDelegateMission : IMessage<ProChatContentGuildHelpDelegateMission>, IMessage, IEquatable<ProChatContentGuildHelpDelegateMission>, IDeepCloneable<ProChatContentGuildHelpDelegateMission>
{
	private static readonly MessageParser<ProChatContentGuildHelpDelegateMission> _parser = new MessageParser<ProChatContentGuildHelpDelegateMission>(() => new ProChatContentGuildHelpDelegateMission());

	private UnknownFieldSet _unknownFields;

	public const int DelegateMissionIdFieldNumber = 1;

	private int DelegateMissionId_;

	public const int TargetNameFieldNumber = 2;

	private string TargetName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentGuildHelpDelegateMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string TargetName
	{
		get
		{
			return TargetName_;
		}
		set
		{
			TargetName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildHelpDelegateMission()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildHelpDelegateMission(ProChatContentGuildHelpDelegateMission _1)
		: this()
	{
		DelegateMissionId_ = _1.DelegateMissionId_;
		TargetName_ = _1.TargetName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildHelpDelegateMission Clone()
	{
		return new ProChatContentGuildHelpDelegateMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatContentGuildHelpDelegateMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentGuildHelpDelegateMission _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DelegateMissionId != _1.DelegateMissionId)
		{
			return false;
		}
		if (TargetName != _1.TargetName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		if (TargetName.Length != 0)
		{
			num ^= TargetName.GetHashCode();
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
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DelegateMissionId);
		}
		if (TargetName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(TargetName);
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
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (TargetName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentGuildHelpDelegateMission _1)
	{
		if (_1 != null)
		{
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
			}
			if (_1.TargetName.Length != 0)
			{
				TargetName = _1.TargetName;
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
				DelegateMissionId = _1.ReadInt32();
				break;
			case 18u:
				TargetName = _1.ReadString();
				break;
			}
		}
	}
}
