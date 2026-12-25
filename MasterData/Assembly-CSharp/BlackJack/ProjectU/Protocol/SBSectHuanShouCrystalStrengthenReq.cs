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
	public SBSectHuanShouCrystalStrengthenReq(SBSectHuanShouCrystalStrengthenReq p1)
		: this()
	{
		CrystalInstId_ = p1.CrystalInstId_;
		CurrExp_ = p1.CurrExp_;
		UseItems_ = p1.UseItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalStrengthenReq Clone()
	{
		return new SBSectHuanShouCrystalStrengthenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalStrengthenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalStrengthenReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CrystalInstId != p1.CrystalInstId)
		{
			return false;
		}
		if (CurrExp != p1.CurrExp)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(CrystalInstId);
		}
		if (CurrExp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrExp);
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
	public void MergeFrom(SBSectHuanShouCrystalStrengthenReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			if (p1.CurrExp != 0)
			{
				CurrExp = p1.CurrExp;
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
				CrystalInstId = p1.ReadInt64();
				break;
			case 16u:
				CurrExp = p1.ReadInt32();
				break;
			case 26u:
				UseItems_.AddEntriesFrom(p1, _repeated_UseItems_codec);
				break;
			}
		}
	}
}
