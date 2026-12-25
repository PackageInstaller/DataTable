using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatVoiceSimpleInfo : IMessage<ProChatVoiceSimpleInfo>, IMessage, IEquatable<ProChatVoiceSimpleInfo>, IDeepCloneable<ProChatVoiceSimpleInfo>
{
	private static readonly MessageParser<ProChatVoiceSimpleInfo> _parser = new MessageParser<ProChatVoiceSimpleInfo>(() => new ProChatVoiceSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int VoiceLengthFieldNumber = 2;

	private int VoiceLength_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatVoiceSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoiceLength
	{
		get
		{
			return VoiceLength_;
		}
		set
		{
			VoiceLength_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatVoiceSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChatVoiceSimpleInfo(ProChatVoiceSimpleInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		VoiceLength_ = p1.VoiceLength_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatVoiceSimpleInfo Clone()
	{
		return new ProChatVoiceSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatVoiceSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatVoiceSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (VoiceLength != p1.VoiceLength)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (VoiceLength != 0)
		{
			num ^= VoiceLength.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (VoiceLength != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(VoiceLength);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (VoiceLength != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoiceLength);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatVoiceSimpleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.VoiceLength != 0)
			{
				VoiceLength = p1.VoiceLength;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				VoiceLength = p1.ReadInt32();
				break;
			}
		}
	}
}
