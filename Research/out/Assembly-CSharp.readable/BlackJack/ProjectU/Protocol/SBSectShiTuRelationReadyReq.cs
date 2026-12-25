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
	public SBSectShiTuRelationReadyReq(SBSectShiTuRelationReadyReq p1)
		: this()
	{
		ShiFuIds_ = p1.ShiFuIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShiTuRelationReadyReq Clone()
	{
		return new SBSectShiTuRelationReadyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectShiTuRelationReadyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShiTuRelationReadyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ShiFuIds_.Equals(p1.ShiFuIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		ShiFuIds_.WriteTo(p1, _repeated_ShiFuIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SBSectShiTuRelationReadyReq p1)
	{
		if (p1 != null)
		{
			ShiFuIds_.Add(p1.ShiFuIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ShiFuIds_.AddEntriesFrom(p1, _repeated_ShiFuIds_codec);
			}
		}
	}
}
