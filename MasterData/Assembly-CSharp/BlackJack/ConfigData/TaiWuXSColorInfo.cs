using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TaiWuXSColorInfo : IMessage<TaiWuXSColorInfo>, IMessage, IEquatable<TaiWuXSColorInfo>, IDeepCloneable<TaiWuXSColorInfo>
{
	private static readonly MessageParser<TaiWuXSColorInfo> _parser = new MessageParser<TaiWuXSColorInfo>(() => new TaiWuXSColorInfo());

	private UnknownFieldSet _unknownFields;

	public const int ColorTypeFieldNumber = 1;

	private TaiWuXiShuaiCricketColorType ColorType_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXSColorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(212);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketColorType ColorType
	{
		get
		{
			return ColorType_;
		}
		set
		{
			ColorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXSColorInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXSColorInfo(TaiWuXSColorInfo _1)
		: this()
	{
		ColorType_ = _1.ColorType_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSColorInfo Clone()
	{
		return new TaiWuXSColorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXSColorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSColorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ColorType != _1.ColorType)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			num ^= ColorType.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)ColorType);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Weight);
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ColorType);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXSColorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
			{
				ColorType = _1.ColorType;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				ColorType_ = (TaiWuXiShuaiCricketColorType)_1.ReadEnum();
				break;
			case 16u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
