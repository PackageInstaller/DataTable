using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BattleVerify;

public sealed class BattleReplayResult : IMessage<BattleReplayResult>, IMessage, IEquatable<BattleReplayResult>, IDeepCloneable<BattleReplayResult>, IBufferMessage
{
	private static readonly MessageParser<BattleReplayResult> _parser = new MessageParser<BattleReplayResult>(() => new BattleReplayResult());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private NBCRecorder data_;

	public const int ClassNameMapFieldNumber = 2;

	private static readonly MapField<int, string>.Codec _map_classNameMap_codec = new MapField<int, string>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForString(18u, ""), 18u);

	private readonly MapField<int, string> classNameMap_ = new MapField<int, string>();

	public const int NbcopResultFieldNumber = 3;

	private static readonly FieldCodec<BattleReplayNbcopResult> _repeated_nbcopResult_codec = FieldCodec.ForMessage(26u, BattleReplayNbcopResult.Parser);

	private readonly RepeatedField<BattleReplayNbcopResult> nbcopResult_ = new RepeatedField<BattleReplayNbcopResult>();

	public const int RoleSowInfoFieldNumber = 4;

	private static readonly FieldCodec<RoleShowInfo> _repeated_roleSowInfo_codec = FieldCodec.ForMessage(34u, RoleShowInfo.Parser);

	private readonly RepeatedField<RoleShowInfo> roleSowInfo_ = new RepeatedField<RoleShowInfo>();

	public const int OtherInfoFieldNumber = 5;

	private static readonly FieldCodec<ReplayInfoPair> _repeated_otherInfo_codec = FieldCodec.ForMessage(42u, ReplayInfoPair.Parser);

	private readonly RepeatedField<ReplayInfoPair> otherInfo_ = new RepeatedField<ReplayInfoPair>();

	public const int InfoForAIFieldNumber = 6;

	private string infoForAI_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BattleReplayResult> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BattleVerifyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCRecorder Data
	{
		get
		{
			return data_;
		}
		set
		{
			data_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, string> ClassNameMap => classNameMap_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BattleReplayNbcopResult> NbcopResult => nbcopResult_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<RoleShowInfo> RoleSowInfo => roleSowInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ReplayInfoPair> OtherInfo => otherInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string InfoForAI
	{
		get
		{
			return infoForAI_;
		}
		set
		{
			infoForAI_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleReplayResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleReplayResult(BattleReplayResult other)
		: this()
	{
		data_ = ((other.data_ != null) ? other.data_.Clone() : null);
		classNameMap_ = other.classNameMap_.Clone();
		nbcopResult_ = other.nbcopResult_.Clone();
		roleSowInfo_ = other.roleSowInfo_.Clone();
		otherInfo_ = other.otherInfo_.Clone();
		infoForAI_ = other.infoForAI_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleReplayResult Clone()
	{
		return new BattleReplayResult(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BattleReplayResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleReplayResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Data, other.Data))
		{
			return false;
		}
		if (!ClassNameMap.Equals(other.ClassNameMap))
		{
			return false;
		}
		if (!nbcopResult_.Equals(other.nbcopResult_))
		{
			return false;
		}
		if (!roleSowInfo_.Equals(other.roleSowInfo_))
		{
			return false;
		}
		if (!otherInfo_.Equals(other.otherInfo_))
		{
			return false;
		}
		if (InfoForAI != other.InfoForAI)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (data_ != null)
		{
			num ^= Data.GetHashCode();
		}
		num ^= ClassNameMap.GetHashCode();
		num ^= nbcopResult_.GetHashCode();
		num ^= roleSowInfo_.GetHashCode();
		num ^= otherInfo_.GetHashCode();
		if (InfoForAI.Length != 0)
		{
			num ^= InfoForAI.GetHashCode();
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (data_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Data);
		}
		classNameMap_.WriteTo(ref output, _map_classNameMap_codec);
		nbcopResult_.WriteTo(ref output, _repeated_nbcopResult_codec);
		roleSowInfo_.WriteTo(ref output, _repeated_roleSowInfo_codec);
		otherInfo_.WriteTo(ref output, _repeated_otherInfo_codec);
		if (InfoForAI.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(InfoForAI);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (data_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Data);
		}
		num += classNameMap_.CalculateSize(_map_classNameMap_codec);
		num += nbcopResult_.CalculateSize(_repeated_nbcopResult_codec);
		num += roleSowInfo_.CalculateSize(_repeated_roleSowInfo_codec);
		num += otherInfo_.CalculateSize(_repeated_otherInfo_codec);
		if (InfoForAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InfoForAI);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleReplayResult other)
	{
		if (other == null)
		{
			return;
		}
		if (other.data_ != null)
		{
			if (data_ == null)
			{
				Data = new NBCRecorder();
			}
			Data.MergeFrom(other.Data);
		}
		classNameMap_.Add(other.classNameMap_);
		nbcopResult_.Add(other.nbcopResult_);
		roleSowInfo_.Add(other.roleSowInfo_);
		otherInfo_.Add(other.otherInfo_);
		if (other.InfoForAI.Length != 0)
		{
			InfoForAI = other.InfoForAI;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (data_ == null)
				{
					Data = new NBCRecorder();
				}
				input.ReadMessage(Data);
				break;
			case 18u:
				classNameMap_.AddEntriesFrom(ref input, _map_classNameMap_codec);
				break;
			case 26u:
				nbcopResult_.AddEntriesFrom(ref input, _repeated_nbcopResult_codec);
				break;
			case 34u:
				roleSowInfo_.AddEntriesFrom(ref input, _repeated_roleSowInfo_codec);
				break;
			case 42u:
				otherInfo_.AddEntriesFrom(ref input, _repeated_otherInfo_codec);
				break;
			case 50u:
				InfoForAI = input.ReadString();
				break;
			}
		}
	}
}
