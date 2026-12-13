using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalStrengthenAck : IMessage<SBSectHuanShouCrystalStrengthenAck>, IMessage, IEquatable<SBSectHuanShouCrystalStrengthenAck>, IDeepCloneable<SBSectHuanShouCrystalStrengthenAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalStrengthenAck> _parser = new MessageParser<SBSectHuanShouCrystalStrengthenAck>(() => new SBSectHuanShouCrystalStrengthenAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalInstIdFieldNumber = 2;

	private long CrystalInstId_;

	public const int NewExpFieldNumber = 3;

	private int NewExp_;

	public const int UseItemsFieldNumber = 4;

	private static readonly FieldCodec<ProItemInfo> _repeated_UseItems_codec = FieldCodec.ForMessage(34u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> UseItems_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalStrengthenAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int NewExp
	{
		get
		{
			return NewExp_;
		}
		set
		{
			NewExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> UseItems => UseItems_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenAck(SBSectHuanShouCrystalStrengthenAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalInstId_ = _1.CrystalInstId_;
		NewExp_ = _1.NewExp_;
		UseItems_ = _1.UseItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenAck Clone()
	{
		return new SBSectHuanShouCrystalStrengthenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalStrengthenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalStrengthenAck _1)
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
		if (NewExp != _1.NewExp)
		{
			return false;
		}
		if (!UseItems_.Equals(_1.UseItems_))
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
		if (NewExp != 0)
		{
			num ^= NewExp.GetHashCode();
		}
		num ^= UseItems_.GetHashCode();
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
		if (NewExp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NewExp);
		}
		UseItems_.WriteTo(_1, _repeated_UseItems_codec);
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
		if (NewExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewExp);
		}
		num += UseItems_.CalculateSize(_repeated_UseItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalStrengthenAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CrystalInstId != 0L)
			{
				CrystalInstId = _1.CrystalInstId;
			}
			if (_1.NewExp != 0)
			{
				NewExp = _1.NewExp;
			}
			UseItems_.Add(_1.UseItems_);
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
			case 16u:
				CrystalInstId = _1.ReadInt64();
				break;
			case 24u:
				NewExp = _1.ReadInt32();
				break;
			case 34u:
				UseItems_.AddEntriesFrom(_1, _repeated_UseItems_codec);
				break;
			}
		}
	}
}
