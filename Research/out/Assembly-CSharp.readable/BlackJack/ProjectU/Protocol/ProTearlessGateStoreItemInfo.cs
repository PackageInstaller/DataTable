using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateStoreItemInfo : IMessage<ProTearlessGateStoreItemInfo>, IMessage, IEquatable<ProTearlessGateStoreItemInfo>, IDeepCloneable<ProTearlessGateStoreItemInfo>
{
	private static readonly MessageParser<ProTearlessGateStoreItemInfo> _parser = new MessageParser<ProTearlessGateStoreItemInfo>(() => new ProTearlessGateStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int StoreItemIdFieldNumber = 2;

	private int StoreItemId_;

	public const int SellNumFieldNumber = 3;

	private int SellNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemId
	{
		get
		{
			return StoreItemId_;
		}
		set
		{
			StoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SellNum
	{
		get
		{
			return SellNum_;
		}
		set
		{
			SellNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStoreItemInfo(ProTearlessGateStoreItemInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		StoreItemId_ = p1.StoreItemId_;
		SellNum_ = p1.SellNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStoreItemInfo Clone()
	{
		return new ProTearlessGateStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (StoreItemId != p1.StoreItemId)
		{
			return false;
		}
		if (SellNum != p1.SellNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
		if (SellNum != 0)
		{
			num ^= SellNum.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (StoreItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreItemId);
		}
		if (SellNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SellNum);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
		if (SellNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateStoreItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.StoreItemId != 0)
			{
				StoreItemId = p1.StoreItemId;
			}
			if (p1.SellNum != 0)
			{
				SellNum = p1.SellNum;
			}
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				StoreItemId = p1.ReadInt32();
				break;
			case 24u:
				SellNum = p1.ReadInt32();
				break;
			}
		}
	}
}
