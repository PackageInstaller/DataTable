using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDistrictPrestigeInfo : IMessage<ProDistrictPrestigeInfo>, IMessage, IEquatable<ProDistrictPrestigeInfo>, IDeepCloneable<ProDistrictPrestigeInfo>
{
	private static readonly MessageParser<ProDistrictPrestigeInfo> _parser = new MessageParser<ProDistrictPrestigeInfo>(() => new ProDistrictPrestigeInfo());

	private UnknownFieldSet _unknownFields;

	public const int DistrictTypeFieldNumber = 1;

	private int DistrictType_;

	public const int ExpFieldNumber = 2;

	private int Exp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDistrictPrestigeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(98);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DistrictType
	{
		get
		{
			return DistrictType_;
		}
		set
		{
			DistrictType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo(ProDistrictPrestigeInfo _1)
		: this()
	{
		DistrictType_ = _1.DistrictType_;
		Exp_ = _1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo Clone()
	{
		return new ProDistrictPrestigeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDistrictPrestigeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDistrictPrestigeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DistrictType != _1.DistrictType)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DistrictType != 0)
		{
			num ^= DistrictType.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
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
		if (DistrictType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DistrictType);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Exp);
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
		if (DistrictType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DistrictType);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDistrictPrestigeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.DistrictType != 0)
			{
				DistrictType = _1.DistrictType;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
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
				DistrictType = _1.ReadInt32();
				break;
			case 16u:
				Exp = _1.ReadInt32();
				break;
			}
		}
	}
}
