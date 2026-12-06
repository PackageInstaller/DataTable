using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace GF2.BattleRecorder;

public sealed class NBCRecorder : IMessage<NBCRecorder>, IMessage, IEquatable<NBCRecorder>, IDeepCloneable<NBCRecorder>, IBufferMessage
{
	private static readonly MessageParser<NBCRecorder> _parser = new MessageParser<NBCRecorder>(() => new NBCRecorder());

	private UnknownFieldSet _unknownFields;

	public const int NBCOPsFieldNumber = 4;

	private static readonly FieldCodec<NBCOP> _repeated_nBCOPs_codec = FieldCodec.ForMessage(34u, NBCOP.Parser);

	private readonly RepeatedField<NBCOP> nBCOPs_ = new RepeatedField<NBCOP>();

	public const int StageFieldNumber = 2;

	private StageBattle stage_;

	public const int StageStartFieldNumber = 5;

	private StageBattle stageStart_;

	public const int StageIntoFieldNumber = 6;

	private StageBattle stageInto_;

	public const int BVOPsFieldNumber = 7;

	private static readonly FieldCodec<BFNINMDGFLE> _repeated_bVOPs_codec = FieldCodec.ForMessage(58u, BFNINMDGFLE.IDHIIDONIOL);

	private readonly RepeatedField<BFNINMDGFLE> bVOPs_ = new RepeatedField<BFNINMDGFLE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBCRecorder> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleCommandReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NBCOP> NBCOPs => nBCOPs_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public StageBattle Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public StageBattle StageStart
	{
		get
		{
			return stageStart_;
		}
		set
		{
			stageStart_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public StageBattle StageInto
	{
		get
		{
			return stageInto_;
		}
		set
		{
			stageInto_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BFNINMDGFLE> BVOPs => bVOPs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCRecorder()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCRecorder(NBCRecorder other)
		: this()
	{
		nBCOPs_ = other.nBCOPs_.Clone();
		stage_ = ((other.stage_ != null) ? other.stage_.Clone() : null);
		stageStart_ = ((other.stageStart_ != null) ? other.stageStart_.Clone() : null);
		stageInto_ = ((other.stageInto_ != null) ? other.stageInto_.Clone() : null);
		bVOPs_ = other.bVOPs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCRecorder Clone()
	{
		return new NBCRecorder(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NBCRecorder);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBCRecorder other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!nBCOPs_.Equals(other.nBCOPs_))
		{
			return false;
		}
		if (!object.Equals(Stage, other.Stage))
		{
			return false;
		}
		if (!object.Equals(StageStart, other.StageStart))
		{
			return false;
		}
		if (!object.Equals(StageInto, other.StageInto))
		{
			return false;
		}
		if (!bVOPs_.Equals(other.bVOPs_))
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
		num ^= nBCOPs_.GetHashCode();
		if (stage_ != null)
		{
			num ^= Stage.GetHashCode();
		}
		if (stageStart_ != null)
		{
			num ^= StageStart.GetHashCode();
		}
		if (stageInto_ != null)
		{
			num ^= StageInto.GetHashCode();
		}
		num ^= bVOPs_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (stage_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Stage);
		}
		nBCOPs_.WriteTo(ref output, _repeated_nBCOPs_codec);
		if (stageStart_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(StageStart);
		}
		if (stageInto_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(StageInto);
		}
		bVOPs_.WriteTo(ref output, _repeated_bVOPs_codec);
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
		num += nBCOPs_.CalculateSize(_repeated_nBCOPs_codec);
		if (stage_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Stage);
		}
		if (stageStart_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StageStart);
		}
		if (stageInto_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StageInto);
		}
		num += bVOPs_.CalculateSize(_repeated_bVOPs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NBCRecorder other)
	{
		if (other == null)
		{
			return;
		}
		nBCOPs_.Add(other.nBCOPs_);
		if (other.stage_ != null)
		{
			if (stage_ == null)
			{
				Stage = new StageBattle();
			}
			Stage.MergeFrom(other.Stage);
		}
		if (other.stageStart_ != null)
		{
			if (stageStart_ == null)
			{
				StageStart = new StageBattle();
			}
			StageStart.MergeFrom(other.StageStart);
		}
		if (other.stageInto_ != null)
		{
			if (stageInto_ == null)
			{
				StageInto = new StageBattle();
			}
			StageInto.MergeFrom(other.StageInto);
		}
		bVOPs_.Add(other.bVOPs_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 18u:
				if (stage_ == null)
				{
					Stage = new StageBattle();
				}
				input.ReadMessage(Stage);
				break;
			case 34u:
				nBCOPs_.AddEntriesFrom(ref input, _repeated_nBCOPs_codec);
				break;
			case 42u:
				if (stageStart_ == null)
				{
					StageStart = new StageBattle();
				}
				input.ReadMessage(StageStart);
				break;
			case 50u:
				if (stageInto_ == null)
				{
					StageInto = new StageBattle();
				}
				input.ReadMessage(StageInto);
				break;
			case 58u:
				bVOPs_.AddEntriesFrom(ref input, _repeated_bVOPs_codec);
				break;
			}
		}
	}
}
