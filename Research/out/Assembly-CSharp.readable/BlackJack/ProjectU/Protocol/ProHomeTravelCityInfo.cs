using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelCityInfo : IMessage<ProHomeTravelCityInfo>, IMessage, IEquatable<ProHomeTravelCityInfo>, IDeepCloneable<ProHomeTravelCityInfo>
{
	private static readonly MessageParser<ProHomeTravelCityInfo> _parser = new MessageParser<ProHomeTravelCityInfo>(() => new ProHomeTravelCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(288);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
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
	public ProHomeTravelCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelCityInfo(ProHomeTravelCityInfo p1)
		: this()
	{
		CityId_ = p1.CityId_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelCityInfo Clone()
	{
		return new ProHomeTravelCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelCityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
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
	public void MergeFrom(ProHomeTravelCityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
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
				CityId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Exp = p1.ReadInt32();
				break;
			}
		}
	}
}
