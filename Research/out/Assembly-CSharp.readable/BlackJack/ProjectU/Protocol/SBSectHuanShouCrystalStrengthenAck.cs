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
	public SBSectHuanShouCrystalStrengthenAck(SBSectHuanShouCrystalStrengthenAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalInstId_ = p1.CrystalInstId_;
		NewExp_ = p1.NewExp_;
		UseItems_ = p1.UseItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenAck Clone()
	{
		return new SBSectHuanShouCrystalStrengthenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalStrengthenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalStrengthenAck p1)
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
		if (NewExp != p1.NewExp)
		{
			return false;
		}
		if (!UseItems_.Equals(p1.UseItems_))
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
		if (NewExp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NewExp);
		}
		UseItems_.WriteTo(p1, _repeated_UseItems_codec);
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
	public void MergeFrom(SBSectHuanShouCrystalStrengthenAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			if (p1.NewExp != 0)
			{
				NewExp = p1.NewExp;
			}
			UseItems_.Add(p1.UseItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				NewExp = p1.ReadInt32();
				break;
			case 34u:
				UseItems_.AddEntriesFrom(p1, _repeated_UseItems_codec);
				break;
			}
		}
	}
}
