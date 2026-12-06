using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BattleVerify;

public sealed class BattleReplayNbcopResult : IMessage<BattleReplayNbcopResult>, IMessage, IEquatable<BattleReplayNbcopResult>, IDeepCloneable<BattleReplayNbcopResult>, IBufferMessage
{
	private static readonly MessageParser<BattleReplayNbcopResult> _parser = new MessageParser<BattleReplayNbcopResult>(() => new BattleReplayNbcopResult());

	private UnknownFieldSet _unknownFields;

	public const int BvopCountFieldNumber = 1;

	private int bvopCount_;

	public const int LogsFieldNumber = 2;

	private string logs_ = "";

	public const int SnapshotFieldNumber = 3;

	private ByteString snapshot_ = ByteString.Empty;

	public const int KeyframesFieldNumber = 4;

	private static readonly FieldCodec<COGIONIMADL> _repeated_keyframes_codec = FieldCodec.ForMessage(34u, COGIONIMADL.IDHIIDONIOL);

	private readonly RepeatedField<COGIONIMADL> keyframes_ = new RepeatedField<COGIONIMADL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BattleReplayNbcopResult> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleVerifyReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BvopCount
	{
		get
		{
			return bvopCount_;
		}
		set
		{
			bvopCount_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Logs
	{
		get
		{
			return logs_;
		}
		set
		{
			logs_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString Snapshot
	{
		get
		{
			return snapshot_;
		}
		set
		{
			snapshot_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<COGIONIMADL> Keyframes => keyframes_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BattleReplayNbcopResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleReplayNbcopResult(BattleReplayNbcopResult other)
		: this()
	{
		bvopCount_ = other.bvopCount_;
		logs_ = other.logs_;
		snapshot_ = other.snapshot_;
		keyframes_ = other.keyframes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleReplayNbcopResult Clone()
	{
		return new BattleReplayNbcopResult(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BattleReplayNbcopResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleReplayNbcopResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BvopCount != other.BvopCount)
		{
			return false;
		}
		if (Logs != other.Logs)
		{
			return false;
		}
		if (Snapshot != other.Snapshot)
		{
			return false;
		}
		if (!keyframes_.Equals(other.keyframes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BvopCount != 0)
		{
			num ^= BvopCount.GetHashCode();
		}
		if (Logs.Length != 0)
		{
			num ^= Logs.GetHashCode();
		}
		if (Snapshot.Length != 0)
		{
			num ^= Snapshot.GetHashCode();
		}
		num ^= keyframes_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (BvopCount != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(BvopCount);
		}
		if (Logs.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Logs);
		}
		if (Snapshot.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteBytes(Snapshot);
		}
		keyframes_.WriteTo(ref output, _repeated_keyframes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BvopCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BvopCount);
		}
		if (Logs.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Logs);
		}
		if (Snapshot.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Snapshot);
		}
		num += keyframes_.CalculateSize(_repeated_keyframes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleReplayNbcopResult other)
	{
		if (other != null)
		{
			if (other.BvopCount != 0)
			{
				BvopCount = other.BvopCount;
			}
			if (other.Logs.Length != 0)
			{
				Logs = other.Logs;
			}
			if (other.Snapshot.Length != 0)
			{
				Snapshot = other.Snapshot;
			}
			keyframes_.Add(other.keyframes_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				BvopCount = input.ReadInt32();
				break;
			case 18u:
				Logs = input.ReadString();
				break;
			case 26u:
				Snapshot = input.ReadBytes();
				break;
			case 34u:
				keyframes_.AddEntriesFrom(ref input, _repeated_keyframes_codec);
				break;
			}
		}
	}
}
