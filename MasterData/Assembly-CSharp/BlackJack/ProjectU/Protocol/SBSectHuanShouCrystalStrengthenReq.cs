using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalStrengthenReq : IMessage<SBSectHuanShouCrystalStrengthenReq>, IMessage, IEquatable<SBSectHuanShouCrystalStrengthenReq>, IDeepCloneable<SBSectHuanShouCrystalStrengthenReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalStrengthenReq> _parser = new MessageParser<SBSectHuanShouCrystalStrengthenReq>(() => new SBSectHuanShouCrystalStrengthenReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalInstIdFieldNumber = 1;

	private long CrystalInstId_;

	public const int CurrExpFieldNumber = 2;

	private int CurrExp_;

	public const int UseItemsFieldNumber = 3;

	private static readonly FieldCodec<ProItemInfo> _repeated_UseItems_codec = FieldCodec.ForMessage(26u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> UseItems_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalStrengthenReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int CurrExp
	{
		get
		{
			return CurrExp_;
		}
		set
		{
			CurrExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> UseItems => UseItems_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenReq(SBSectHuanShouCrystalStrengthenReq _1)
		: this()
	{
		CrystalInstId_ = _1.CrystalInstId_;
		CurrExp_ = _1.CurrExp_;
		UseItems_ = _1.UseItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenReq Clone()
	{
		return new SBSectHuanShouCrystalStrengthenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalStrengthenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalStrengthenReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CrystalInstId != _1.CrystalInstId)
		{
			return false;
		}
		if (CurrExp != _1.CurrExp)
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
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (CurrExp != 0)
		{
			num ^= CurrExp.GetHashCode();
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
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(CrystalInstId);
		}
		if (CurrExp != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrExp);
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
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (CurrExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrExp);
		}
		num += UseItems_.CalculateSize(_repeated_UseItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalStrengthenReq _1)
	{
		if (_1 != null)
		{
			if (_1.CrystalInstId != 0L)
			{
				CrystalInstId = _1.CrystalInstId;
			}
			if (_1.CurrExp != 0)
			{
				CurrExp = _1.CurrExp;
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
				CrystalInstId = _1.ReadInt64();
				break;
			case 16u:
				CurrExp = _1.ReadInt32();
				break;
			case 26u:
				UseItems_.AddEntriesFrom(_1, _repeated_UseItems_codec);
				break;
			}
		}
	}
}
