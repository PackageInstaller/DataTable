using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailBrief : IMessage<MailBrief>, IMessage, IEquatable<MailBrief>, IDeepCloneable<MailBrief>
{
	private static readonly MessageParser<MailBrief> _parser = new MessageParser<MailBrief>(() => new MailBrief());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

	public const int InfoFieldNumber = 2;

	private MailInfo info_;

	public const int AttFieldNumber = 3;

	private MailAttachment att_;

	public const int CategoryFieldNumber = 4;

	private int category_;

	public const int ReceiverFieldNumber = 6;

	private static readonly MapField<uint, bool>.Codec _map_receiver_codec = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForBool(16u), 50u);

	private readonly MapField<uint, bool> receiver_ = new MapField<uint, bool>();

	public const int ReceiveChannelsFieldNumber = 9;

	private static readonly MapField<string, bool>.Codec _map_receiveChannels_codec = new MapField<string, bool>.Codec(FieldCodec.ForString(10u), FieldCodec.ForBool(16u), 74u);

	private readonly MapField<string, bool> receiveChannels_ = new MapField<string, bool>();

	public const int AttachShowOnlyFieldNumber = 10;

	private bool attachShowOnly_;

	public const int LevelLimitFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_levelLimit_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> levelLimit_ = new RepeatedField<int>();

	public const int RegisterTimeLimitFieldNumber = 12;

	private static readonly FieldCodec<long> _repeated_registerTimeLimit_codec = FieldCodec.ForInt64(98u);

	private readonly RepeatedField<long> registerTimeLimit_ = new RepeatedField<long>();

	public const int GmOpIdFieldNumber = 13;

	private ulong gmOpId_;

	public const int ReceivedDuringFieldNumber = 14;

	private int receivedDuring_;

	public const int ActiveTimeFieldNumber = 15;

	private long activeTime_;

	public const int GmDeleteTimeFieldNumber = 16;

	private long gmDeleteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<MailBrief> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MailId
	{
		get
		{
			return mailId_;
		}
		set
		{
			mailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailInfo Info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailAttachment Att
	{
		get
		{
			return att_;
		}
		set
		{
			att_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Category
	{
		get
		{
			return category_;
		}
		set
		{
			category_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, bool> Receiver => receiver_;

	[DebuggerNonUserCode]
	public MapField<string, bool> ReceiveChannels => receiveChannels_;

	[DebuggerNonUserCode]
	public bool AttachShowOnly
	{
		get
		{
			return attachShowOnly_;
		}
		set
		{
			attachShowOnly_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelLimit => levelLimit_;

	[DebuggerNonUserCode]
	public RepeatedField<long> RegisterTimeLimit => registerTimeLimit_;

	[DebuggerNonUserCode]
	public ulong GmOpId
	{
		get
		{
			return gmOpId_;
		}
		set
		{
			gmOpId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReceivedDuring
	{
		get
		{
			return receivedDuring_;
		}
		set
		{
			receivedDuring_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ActiveTime
	{
		get
		{
			return activeTime_;
		}
		set
		{
			activeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GmDeleteTime
	{
		get
		{
			return gmDeleteTime_;
		}
		set
		{
			gmDeleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailBrief()
	{
	}

	[DebuggerNonUserCode]
	public MailBrief(MailBrief other)
		: this()
	{
		mailId_ = other.mailId_;
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		att_ = ((other.att_ != null) ? other.att_.Clone() : null);
		category_ = other.category_;
		receiver_ = other.receiver_.Clone();
		receiveChannels_ = other.receiveChannels_.Clone();
		attachShowOnly_ = other.attachShowOnly_;
		levelLimit_ = other.levelLimit_.Clone();
		registerTimeLimit_ = other.registerTimeLimit_.Clone();
		gmOpId_ = other.gmOpId_;
		receivedDuring_ = other.receivedDuring_;
		activeTime_ = other.activeTime_;
		gmDeleteTime_ = other.gmDeleteTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailBrief Clone()
	{
		return new MailBrief(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailBrief);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailBrief other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (!object.Equals(Att, other.Att))
		{
			return false;
		}
		if (Category != other.Category)
		{
			return false;
		}
		if (!Receiver.Equals(other.Receiver))
		{
			return false;
		}
		if (!ReceiveChannels.Equals(other.ReceiveChannels))
		{
			return false;
		}
		if (AttachShowOnly != other.AttachShowOnly)
		{
			return false;
		}
		if (!levelLimit_.Equals(other.levelLimit_))
		{
			return false;
		}
		if (!registerTimeLimit_.Equals(other.registerTimeLimit_))
		{
			return false;
		}
		if (GmOpId != other.GmOpId)
		{
			return false;
		}
		if (ReceivedDuring != other.ReceivedDuring)
		{
			return false;
		}
		if (ActiveTime != other.ActiveTime)
		{
			return false;
		}
		if (GmDeleteTime != other.GmDeleteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MailId != 0L)
		{
			num ^= MailId.GetHashCode();
		}
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (att_ != null)
		{
			num ^= Att.GetHashCode();
		}
		if (Category != 0)
		{
			num ^= Category.GetHashCode();
		}
		num ^= Receiver.GetHashCode();
		num ^= ReceiveChannels.GetHashCode();
		if (AttachShowOnly)
		{
			num ^= AttachShowOnly.GetHashCode();
		}
		num ^= levelLimit_.GetHashCode();
		num ^= registerTimeLimit_.GetHashCode();
		if (GmOpId != 0L)
		{
			num ^= GmOpId.GetHashCode();
		}
		if (ReceivedDuring != 0)
		{
			num ^= ReceivedDuring.GetHashCode();
		}
		if (ActiveTime != 0L)
		{
			num ^= ActiveTime.GetHashCode();
		}
		if (GmDeleteTime != 0L)
		{
			num ^= GmDeleteTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (MailId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MailId);
		}
		if (info_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Info);
		}
		if (att_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Att);
		}
		if (Category != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Category);
		}
		receiver_.WriteTo(output, _map_receiver_codec);
		receiveChannels_.WriteTo(output, _map_receiveChannels_codec);
		if (AttachShowOnly)
		{
			output.WriteRawTag(80);
			output.WriteBool(AttachShowOnly);
		}
		levelLimit_.WriteTo(output, _repeated_levelLimit_codec);
		registerTimeLimit_.WriteTo(output, _repeated_registerTimeLimit_codec);
		if (GmOpId != 0L)
		{
			output.WriteRawTag(104);
			output.WriteUInt64(GmOpId);
		}
		if (ReceivedDuring != 0)
		{
			output.WriteRawTag(112);
			output.WriteInt32(ReceivedDuring);
		}
		if (ActiveTime != 0L)
		{
			output.WriteRawTag(120);
			output.WriteInt64(ActiveTime);
		}
		if (GmDeleteTime != 0L)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt64(GmDeleteTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (att_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Att);
		}
		if (Category != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Category);
		}
		num += receiver_.CalculateSize(_map_receiver_codec);
		num += receiveChannels_.CalculateSize(_map_receiveChannels_codec);
		if (AttachShowOnly)
		{
			num += 2;
		}
		num += levelLimit_.CalculateSize(_repeated_levelLimit_codec);
		num += registerTimeLimit_.CalculateSize(_repeated_registerTimeLimit_codec);
		if (GmOpId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GmOpId);
		}
		if (ReceivedDuring != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReceivedDuring);
		}
		if (ActiveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ActiveTime);
		}
		if (GmDeleteTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(GmDeleteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailBrief other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MailId != 0L)
		{
			MailId = other.MailId;
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new MailInfo();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.att_ != null)
		{
			if (att_ == null)
			{
				Att = new MailAttachment();
			}
			Att.MergeFrom(other.Att);
		}
		if (other.Category != 0)
		{
			Category = other.Category;
		}
		receiver_.Add(other.receiver_);
		receiveChannels_.Add(other.receiveChannels_);
		if (other.AttachShowOnly)
		{
			AttachShowOnly = other.AttachShowOnly;
		}
		levelLimit_.Add(other.levelLimit_);
		registerTimeLimit_.Add(other.registerTimeLimit_);
		if (other.GmOpId != 0L)
		{
			GmOpId = other.GmOpId;
		}
		if (other.ReceivedDuring != 0)
		{
			ReceivedDuring = other.ReceivedDuring;
		}
		if (other.ActiveTime != 0L)
		{
			ActiveTime = other.ActiveTime;
		}
		if (other.GmDeleteTime != 0L)
		{
			GmDeleteTime = other.GmDeleteTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				MailId = input.ReadUInt64();
				break;
			case 18u:
				if (info_ == null)
				{
					Info = new MailInfo();
				}
				input.ReadMessage(Info);
				break;
			case 26u:
				if (att_ == null)
				{
					Att = new MailAttachment();
				}
				input.ReadMessage(Att);
				break;
			case 32u:
				Category = input.ReadInt32();
				break;
			case 50u:
				receiver_.AddEntriesFrom(input, _map_receiver_codec);
				break;
			case 74u:
				receiveChannels_.AddEntriesFrom(input, _map_receiveChannels_codec);
				break;
			case 80u:
				AttachShowOnly = input.ReadBool();
				break;
			case 88u:
			case 90u:
				levelLimit_.AddEntriesFrom(input, _repeated_levelLimit_codec);
				break;
			case 96u:
			case 98u:
				registerTimeLimit_.AddEntriesFrom(input, _repeated_registerTimeLimit_codec);
				break;
			case 104u:
				GmOpId = input.ReadUInt64();
				break;
			case 112u:
				ReceivedDuring = input.ReadInt32();
				break;
			case 120u:
				ActiveTime = input.ReadInt64();
				break;
			case 128u:
				GmDeleteTime = input.ReadInt64();
				break;
			}
		}
	}
}
