using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GetPathData : IMessage<GetPathData>, IMessage, IEquatable<GetPathData>, IDeepCloneable<GetPathData>
{
	private static readonly MessageParser<GetPathData> _parser = new MessageParser<GetPathData>(() => new GetPathData());

	private UnknownFieldSet _unknownFields;

	public const int PathTypeFieldNumber = 1;

	private GetPathType PathType_;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int P1FieldNumber = 3;

	private int P1_;

	public const int NameFieldNumber = 4;

	private int Name_;

	[DebuggerNonUserCode]
	public static MessageParser<GetPathData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(107);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GetPathType PathType
	{
		get
		{
			return PathType_;
		}
		set
		{
			PathType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetPathData()
	{
	}

	[DebuggerNonUserCode]
	public GetPathData(GetPathData p1)
		: this()
	{
		PathType_ = p1.PathType_;
		ID_ = p1.ID_;
		P1_ = p1.P1_;
		Name_ = p1.Name_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPathData Clone()
	{
		return new GetPathData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetPathData);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPathData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PathType != p1.PathType)
		{
			return false;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PathType != GetPathType.GetPathType_Unknow)
		{
			num ^= PathType.GetHashCode();
		}
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (Name != 0)
		{
			num ^= Name.GetHashCode();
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
		if (PathType != GetPathType.GetPathType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)PathType);
		}
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P1);
		}
		if (Name != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Name);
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
		if (PathType != GetPathType.GetPathType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PathType);
		}
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (Name != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetPathData p1)
	{
		if (p1 != null)
		{
			if (p1.PathType != GetPathType.GetPathType_Unknow)
			{
				PathType = p1.PathType;
			}
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.Name != 0)
			{
				Name = p1.Name;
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
				PathType_ = (GetPathType)p1.ReadEnum();
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				P1 = p1.ReadInt32();
				break;
			case 32u:
				Name = p1.ReadInt32();
				break;
			}
		}
	}
}
