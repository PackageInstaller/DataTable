using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentVoice : IMessage<ProChatContentVoice>, IMessage, IEquatable<ProChatContentVoice>, IDeepCloneable<ProChatContentVoice>
{
	private static readonly MessageParser<ProChatContentVoice> _parser = new MessageParser<ProChatContentVoice>(() => new ProChatContentVoice());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int VoiceFieldNumber = 2;

	private ByteString Voice_ = ByteString.Empty;

	public const int VoiceLenthFieldNumber = 3;

	private int VoiceLenth_;

	public const int AudioFrequencyFieldNumber = 4;

	private int AudioFrequency_;

	public const int AudioSampleLengthFieldNumber = 5;

	private int AudioSampleLength_;

	public const int IsOverduedFieldNumber = 6;

	private bool IsOverdued_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentVoice> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ByteString Voice
	{
		get
		{
			return Voice_;
		}
		set
		{
			Voice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int VoiceLenth
	{
		get
		{
			return VoiceLenth_;
		}
		set
		{
			VoiceLenth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AudioFrequency
	{
		get
		{
			return AudioFrequency_;
		}
		set
		{
			AudioFrequency_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AudioSampleLength
	{
		get
		{
			return AudioSampleLength_;
		}
		set
		{
			AudioSampleLength_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOverdued
	{
		get
		{
			return IsOverdued_;
		}
		set
		{
			IsOverdued_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice(ProChatContentVoice p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Voice_ = p1.Voice_;
		VoiceLenth_ = p1.VoiceLenth_;
		AudioFrequency_ = p1.AudioFrequency_;
		AudioSampleLength_ = p1.AudioSampleLength_;
		IsOverdued_ = p1.IsOverdued_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice Clone()
	{
		return new ProChatContentVoice(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatContentVoice);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentVoice p1)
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
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (VoiceLenth != p1.VoiceLenth)
		{
			return false;
		}
		if (AudioFrequency != p1.AudioFrequency)
		{
			return false;
		}
		if (AudioSampleLength != p1.AudioSampleLength)
		{
			return false;
		}
		if (IsOverdued != p1.IsOverdued)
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
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		if (VoiceLenth != 0)
		{
			num ^= VoiceLenth.GetHashCode();
		}
		if (AudioFrequency != 0)
		{
			num ^= AudioFrequency.GetHashCode();
		}
		if (AudioSampleLength != 0)
		{
			num ^= AudioSampleLength.GetHashCode();
		}
		if (IsOverdued)
		{
			num ^= IsOverdued.GetHashCode();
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
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteBytes(Voice);
		}
		if (VoiceLenth != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VoiceLenth);
		}
		if (AudioFrequency != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AudioFrequency);
		}
		if (AudioSampleLength != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AudioSampleLength);
		}
		if (IsOverdued)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsOverdued);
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
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Voice);
		}
		if (VoiceLenth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoiceLenth);
		}
		if (AudioFrequency != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AudioFrequency);
		}
		if (AudioSampleLength != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AudioSampleLength);
		}
		if (IsOverdued)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentVoice p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Voice.Length != 0)
			{
				Voice = p1.Voice;
			}
			if (p1.VoiceLenth != 0)
			{
				VoiceLenth = p1.VoiceLenth;
			}
			if (p1.AudioFrequency != 0)
			{
				AudioFrequency = p1.AudioFrequency;
			}
			if (p1.AudioSampleLength != 0)
			{
				AudioSampleLength = p1.AudioSampleLength;
			}
			if (p1.IsOverdued)
			{
				IsOverdued = p1.IsOverdued;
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
			case 18u:
				Voice = p1.ReadBytes();
				break;
			case 24u:
				VoiceLenth = p1.ReadInt32();
				break;
			case 32u:
				AudioFrequency = p1.ReadInt32();
				break;
			case 40u:
				AudioSampleLength = p1.ReadInt32();
				break;
			case 48u:
				IsOverdued = p1.ReadBool();
				break;
			}
		}
	}
}
