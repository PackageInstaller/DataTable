using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CampDialogAck : IMessage<CampDialogAck>, IMessage, IEquatable<CampDialogAck>, IDeepCloneable<CampDialogAck>
{
	private static readonly MessageParser<CampDialogAck> _parser = new MessageParser<CampDialogAck>(() => new CampDialogAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int OperationInCampIdFieldNumber = 2;

	private int OperationInCampId_;

	public const int RefreshInCampIdFieldNumber = 3;

	private int RefreshInCampId_;

	public const int CharInCampIdFieldNumber = 4;

	private int CharInCampId_;

	public const int SelectIndexFieldNumber = 5;

	private int SelectIndex_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CampDialogAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int OperationInCampId
	{
		get
		{
			return OperationInCampId_;
		}
		set
		{
			OperationInCampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RefreshInCampId
	{
		get
		{
			return RefreshInCampId_;
		}
		set
		{
			RefreshInCampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharInCampId
	{
		get
		{
			return CharInCampId_;
		}
		set
		{
			CharInCampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public CampDialogAck()
	{
	}

	[DebuggerNonUserCode]
	public CampDialogAck(CampDialogAck p1)
		: this()
	{
		Result_ = p1.Result_;
		OperationInCampId_ = p1.OperationInCampId_;
		RefreshInCampId_ = p1.RefreshInCampId_;
		CharInCampId_ = p1.CharInCampId_;
		SelectIndex_ = p1.SelectIndex_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CampDialogAck Clone()
	{
		return new CampDialogAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CampDialogAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CampDialogAck p1)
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
		if (OperationInCampId != p1.OperationInCampId)
		{
			return false;
		}
		if (RefreshInCampId != p1.RefreshInCampId)
		{
			return false;
		}
		if (CharInCampId != p1.CharInCampId)
		{
			return false;
		}
		if (SelectIndex != p1.SelectIndex)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (OperationInCampId != 0)
		{
			num ^= OperationInCampId.GetHashCode();
		}
		if (RefreshInCampId != 0)
		{
			num ^= RefreshInCampId.GetHashCode();
		}
		if (CharInCampId != 0)
		{
			num ^= CharInCampId.GetHashCode();
		}
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (OperationInCampId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(OperationInCampId);
		}
		if (RefreshInCampId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RefreshInCampId);
		}
		if (CharInCampId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharInCampId);
		}
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SelectIndex);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (OperationInCampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationInCampId);
		}
		if (RefreshInCampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshInCampId);
		}
		if (CharInCampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharInCampId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CampDialogAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.OperationInCampId != 0)
			{
				OperationInCampId = p1.OperationInCampId;
			}
			if (p1.RefreshInCampId != 0)
			{
				RefreshInCampId = p1.RefreshInCampId;
			}
			if (p1.CharInCampId != 0)
			{
				CharInCampId = p1.CharInCampId;
			}
			if (p1.SelectIndex != 0)
			{
				SelectIndex = p1.SelectIndex;
			}
			Rewards_.Add(p1.Rewards_);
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
				OperationInCampId = p1.ReadInt32();
				break;
			case 24u:
				RefreshInCampId = p1.ReadInt32();
				break;
			case 32u:
				CharInCampId = p1.ReadInt32();
				break;
			case 40u:
				SelectIndex = p1.ReadInt32();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
