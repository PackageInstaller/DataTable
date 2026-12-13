using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectShiTuRelationReadyAck : IMessage<SBSectShiTuRelationReadyAck>, IMessage, IEquatable<SBSectShiTuRelationReadyAck>, IDeepCloneable<SBSectShiTuRelationReadyAck>
{
	private static readonly MessageParser<SBSectShiTuRelationReadyAck> _parser = new MessageParser<SBSectShiTuRelationReadyAck>(() => new SBSectShiTuRelationReadyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ShiFuIdsFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_ShiFuIds_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ShiFuIds_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectShiTuRelationReadyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ShiFuIds => ShiFuIds_;

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyAck(SBSectShiTuRelationReadyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ShiFuIds_ = _1.ShiFuIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyAck Clone()
	{
		return new SBSectShiTuRelationReadyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectShiTuRelationReadyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShiTuRelationReadyAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!ShiFuIds_.Equals(_1.ShiFuIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= ShiFuIds_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		ShiFuIds_.WriteTo(_1, _repeated_ShiFuIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += ShiFuIds_.CalculateSize(_repeated_ShiFuIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectShiTuRelationReadyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			ShiFuIds_.Add(_1.ShiFuIds_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				ShiFuIds_.AddEntriesFrom(_1, _repeated_ShiFuIds_codec);
				break;
			}
		}
	}
}
