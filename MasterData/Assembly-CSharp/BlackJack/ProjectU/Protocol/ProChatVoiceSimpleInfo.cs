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
	public ProChatVoiceSimpleInfo(ProChatVoiceSimpleInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		VoiceLength_ = _1.VoiceLength_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatVoiceSimpleInfo Clone()
	{
		return new ProChatVoiceSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatVoiceSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatVoiceSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (VoiceLength != _1.VoiceLength)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (VoiceLength != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(VoiceLength);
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
	public void MergeFrom(ProChatVoiceSimpleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.VoiceLength != 0)
			{
				VoiceLength = _1.VoiceLength;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				VoiceLength = _1.ReadInt32();
				break;
			}
		}
	}
}
