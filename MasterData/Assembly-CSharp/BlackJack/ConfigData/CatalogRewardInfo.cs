using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CatalogRewardInfo : IMessage<CatalogRewardInfo>, IMessage, IEquatable<CatalogRewardInfo>, IDeepCloneable<CatalogRewardInfo>
{
	private static readonly MessageParser<CatalogRewardInfo> _parser = new MessageParser<CatalogRewardInfo>(() => new CatalogRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int PercentFieldNumber = 1;

	private int Percent_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<CatalogRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Percent
	{
		get
		{
			return Percent_;
		}
		set
		{
			Percent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CatalogRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public CatalogRewardInfo(CatalogRewardInfo _1)
		: this()
	{
		Percent_ = _1.Percent_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CatalogRewardInfo Clone()
	{
		return new CatalogRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CatalogRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CatalogRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Percent != _1.Percent)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Percent != 0)
		{
			num ^= Percent.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (Percent != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Percent);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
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
		if (Percent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percent);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CatalogRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Percent != 0)
			{
				Percent = _1.Percent;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
				Percent = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
