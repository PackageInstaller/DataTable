using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalEvolveAck : IMessage<SBSectHuanShouCrystalEvolveAck>, IMessage, IEquatable<SBSectHuanShouCrystalEvolveAck>, IDeepCloneable<SBSectHuanShouCrystalEvolveAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalEvolveAck> _parser = new MessageParser<SBSectHuanShouCrystalEvolveAck>(() => new SBSectHuanShouCrystalEvolveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalInstIdFieldNumber = 2;

	private long CrystalInstId_;

	public const int NewEvolveTimesFieldNumber = 3;

	private int NewEvolveTimes_;

	public const int RemoveTermTypesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RemoveTermTypes_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RemoveTermTypes_ = new RepeatedField<int>();

	public const int NewTermFieldNumber = 5;

	private ProSBSectHuanShouCrystalTermInfo NewTerm_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalEvolveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(3);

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
	public long CrystalInstId
	{
		get
		{
			return CrystalInstId_;
		}
		set
		{
			CrystalInstId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewEvolveTimes
	{
		get
		{
			return NewEvolveTimes_;
		}
		set
		{
			NewEvolveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RemoveTermTypes => RemoveTermTypes_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalTermInfo NewTerm
	{
		get
		{
			return NewTerm_;
		}
		set
		{
			NewTerm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveAck(SBSectHuanShouCrystalEvolveAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalInstId_ = _1.CrystalInstId_;
		NewEvolveTimes_ = _1.NewEvolveTimes_;
		RemoveTermTypes_ = _1.RemoveTermTypes_.Clone();
		NewTerm_ = ((_1.NewTerm_ != null) ? _1.NewTerm_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveAck Clone()
	{
		return new SBSectHuanShouCrystalEvolveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalEvolveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalEvolveAck _1)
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
		if (CrystalInstId != _1.CrystalInstId)
		{
			return false;
		}
		if (NewEvolveTimes != _1.NewEvolveTimes)
		{
			return false;
		}
		if (!RemoveTermTypes_.Equals(_1.RemoveTermTypes_))
		{
			return false;
		}
		if (!object.Equals(NewTerm, _1.NewTerm))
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
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (NewEvolveTimes != 0)
		{
			num ^= NewEvolveTimes.GetHashCode();
		}
		num ^= RemoveTermTypes_.GetHashCode();
		if (NewTerm_ != null)
		{
			num ^= NewTerm.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CrystalInstId);
		}
		if (NewEvolveTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NewEvolveTimes);
		}
		RemoveTermTypes_.WriteTo(_1, _repeated_RemoveTermTypes_codec);
		if (NewTerm_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(NewTerm);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (NewEvolveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewEvolveTimes);
		}
		num += RemoveTermTypes_.CalculateSize(_repeated_RemoveTermTypes_codec);
		if (NewTerm_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewTerm);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalEvolveAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CrystalInstId != 0L)
		{
			CrystalInstId = _1.CrystalInstId;
		}
		if (_1.NewEvolveTimes != 0)
		{
			NewEvolveTimes = _1.NewEvolveTimes;
		}
		RemoveTermTypes_.Add(_1.RemoveTermTypes_);
		if (_1.NewTerm_ != null)
		{
			if (NewTerm_ == null)
			{
				NewTerm_ = new ProSBSectHuanShouCrystalTermInfo();
			}
			NewTerm.MergeFrom(_1.NewTerm);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				CrystalInstId = _1.ReadInt64();
				break;
			case 24u:
				NewEvolveTimes = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RemoveTermTypes_.AddEntriesFrom(_1, _repeated_RemoveTermTypes_codec);
				break;
			case 42u:
				if (NewTerm_ == null)
				{
					NewTerm_ = new ProSBSectHuanShouCrystalTermInfo();
				}
				_1.ReadMessage(NewTerm_);
				break;
			}
		}
	}
}
