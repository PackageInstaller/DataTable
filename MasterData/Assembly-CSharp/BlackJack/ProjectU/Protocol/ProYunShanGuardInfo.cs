using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanGuardInfo : IMessage<ProYunShanGuardInfo>, IMessage, IEquatable<ProYunShanGuardInfo>, IDeepCloneable<ProYunShanGuardInfo>
{
	private static readonly MessageParser<ProYunShanGuardInfo> _parser = new MessageParser<ProYunShanGuardInfo>(() => new ProYunShanGuardInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private int InstanceId_;

	public const int ItemIdFieldNumber = 2;

	private int ItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanGuardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanGuardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanGuardInfo(ProYunShanGuardInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		ItemId_ = _1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanGuardInfo Clone()
	{
		return new ProYunShanGuardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanGuardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanGuardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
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
		if (InstanceId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(InstanceId);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ItemId);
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
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanGuardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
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
				InstanceId = _1.ReadInt32();
				break;
			case 16u:
				ItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
