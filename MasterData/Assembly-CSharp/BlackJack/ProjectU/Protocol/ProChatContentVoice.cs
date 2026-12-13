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
	public ProChatContentVoice(ProChatContentVoice _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Voice_ = _1.Voice_;
		VoiceLenth_ = _1.VoiceLenth_;
		AudioFrequency_ = _1.AudioFrequency_;
		AudioSampleLength_ = _1.AudioSampleLength_;
		IsOverdued_ = _1.IsOverdued_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice Clone()
	{
		return new ProChatContentVoice(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatContentVoice);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentVoice _1)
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
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (VoiceLenth != _1.VoiceLenth)
		{
			return false;
		}
		if (AudioFrequency != _1.AudioFrequency)
		{
			return false;
		}
		if (AudioSampleLength != _1.AudioSampleLength)
		{
			return false;
		}
		if (IsOverdued != _1.IsOverdued)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteBytes(Voice);
		}
		if (VoiceLenth != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VoiceLenth);
		}
		if (AudioFrequency != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AudioFrequency);
		}
		if (AudioSampleLength != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AudioSampleLength);
		}
		if (IsOverdued)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsOverdued);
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
	public void MergeFrom(ProChatContentVoice _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.Voice.Length != 0)
			{
				Voice = _1.Voice;
			}
			if (_1.VoiceLenth != 0)
			{
				VoiceLenth = _1.VoiceLenth;
			}
			if (_1.AudioFrequency != 0)
			{
				AudioFrequency = _1.AudioFrequency;
			}
			if (_1.AudioSampleLength != 0)
			{
				AudioSampleLength = _1.AudioSampleLength;
			}
			if (_1.IsOverdued)
			{
				IsOverdued = _1.IsOverdued;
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
			case 18u:
				Voice = _1.ReadBytes();
				break;
			case 24u:
				VoiceLenth = _1.ReadInt32();
				break;
			case 32u:
				AudioFrequency = _1.ReadInt32();
				break;
			case 40u:
				AudioSampleLength = _1.ReadInt32();
				break;
			case 48u:
				IsOverdued = _1.ReadBool();
				break;
			}
		}
	}
}
