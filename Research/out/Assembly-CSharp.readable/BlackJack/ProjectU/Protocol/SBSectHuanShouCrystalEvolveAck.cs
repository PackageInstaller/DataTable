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
	public SBSectHuanShouCrystalEvolveAck(SBSectHuanShouCrystalEvolveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalInstId_ = p1.CrystalInstId_;
		NewEvolveTimes_ = p1.NewEvolveTimes_;
		RemoveTermTypes_ = p1.RemoveTermTypes_.Clone();
		NewTerm_ = ((p1.NewTerm_ != null) ? p1.NewTerm_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalEvolveAck Clone()
	{
		return new SBSectHuanShouCrystalEvolveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalEvolveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalEvolveAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CrystalInstId != p1.CrystalInstId)
		{
			return false;
		}
		if (NewEvolveTimes != p1.NewEvolveTimes)
		{
			return false;
		}
		if (!RemoveTermTypes_.Equals(p1.RemoveTermTypes_))
		{
			return false;
		}
		if (!object.Equals(NewTerm, p1.NewTerm))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CrystalInstId);
		}
		if (NewEvolveTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NewEvolveTimes);
		}
		RemoveTermTypes_.WriteTo(p1, _repeated_RemoveTermTypes_codec);
		if (NewTerm_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(NewTerm);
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
	public void MergeFrom(SBSectHuanShouCrystalEvolveAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CrystalInstId != 0L)
		{
			CrystalInstId = p1.CrystalInstId;
		}
		if (p1.NewEvolveTimes != 0)
		{
			NewEvolveTimes = p1.NewEvolveTimes;
		}
		RemoveTermTypes_.Add(p1.RemoveTermTypes_);
		if (p1.NewTerm_ != null)
		{
			if (NewTerm_ == null)
			{
				NewTerm_ = new ProSBSectHuanShouCrystalTermInfo();
			}
			NewTerm.MergeFrom(p1.NewTerm);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CrystalInstId = p1.ReadInt64();
				break;
			case 24u:
				NewEvolveTimes = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RemoveTermTypes_.AddEntriesFrom(p1, _repeated_RemoveTermTypes_codec);
				break;
			case 42u:
				if (NewTerm_ == null)
				{
					NewTerm_ = new ProSBSectHuanShouCrystalTermInfo();
				}
				p1.ReadMessage(NewTerm_);
				break;
			}
		}
	}
}
