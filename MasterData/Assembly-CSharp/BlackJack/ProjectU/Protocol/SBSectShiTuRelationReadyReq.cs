using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectShiTuRelationReadyReq : IMessage<SBSectShiTuRelationReadyReq>, IMessage, IEquatable<SBSectShiTuRelationReadyReq>, IDeepCloneable<SBSectShiTuRelationReadyReq>
{
	private static readonly MessageParser<SBSectShiTuRelationReadyReq> _parser = new MessageParser<SBSectShiTuRelationReadyReq>(() => new SBSectShiTuRelationReadyReq());

	private UnknownFieldSet _unknownFields;

	public const int ShiFuIdsFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_ShiFuIds_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ShiFuIds_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectShiTuRelationReadyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ShiFuIds => ShiFuIds_;

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyReq(SBSectShiTuRelationReadyReq _1)
		: this()
	{
		ShiFuIds_ = _1.ShiFuIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyReq Clone()
	{
		return new SBSectShiTuRelationReadyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectShiTuRelationReadyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShiTuRelationReadyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		num += ShiFuIds_.CalculateSize(_repeated_ShiFuIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectShiTuRelationReadyReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ShiFuIds_.AddEntriesFrom(_1, _repeated_ShiFuIds_codec);
			}
		}
	}
}
