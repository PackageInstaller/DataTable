using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TaiWuXSKingGridInfo : IMessage<TaiWuXSKingGridInfo>, IMessage, IEquatable<TaiWuXSKingGridInfo>, IDeepCloneable<TaiWuXSKingGridInfo>
{
	private static readonly MessageParser<TaiWuXSKingGridInfo> _parser = new MessageParser<TaiWuXSKingGridInfo>(() => new TaiWuXSKingGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int LuckFieldNumber = 1;

	private int Luck_;

	public const int KingGridCountFieldNumber = 2;

	private int KingGridCount_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXSKingGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(216);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Luck
	{
		get
		{
			return Luck_;
		}
		set
		{
			Luck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KingGridCount
	{
		get
		{
			return KingGridCount_;
		}
		set
		{
			KingGridCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXSKingGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXSKingGridInfo(TaiWuXSKingGridInfo _1)
		: this()
	{
		Luck_ = _1.Luck_;
		KingGridCount_ = _1.KingGridCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSKingGridInfo Clone()
	{
		return new TaiWuXSKingGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXSKingGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSKingGridInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Luck != _1.Luck)
		{
			return false;
		}
		if (KingGridCount != _1.KingGridCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Luck != 0)
		{
			num ^= Luck.GetHashCode();
		}
		if (KingGridCount != 0)
		{
			num ^= KingGridCount.GetHashCode();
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
		if (Luck != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Luck);
		}
		if (KingGridCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(KingGridCount);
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
		if (Luck != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Luck);
		}
		if (KingGridCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KingGridCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXSKingGridInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Luck != 0)
			{
				Luck = _1.Luck;
			}
			if (_1.KingGridCount != 0)
			{
				KingGridCount = _1.KingGridCount;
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
				Luck = _1.ReadInt32();
				break;
			case 16u:
				KingGridCount = _1.ReadInt32();
				break;
			}
		}
	}
}
