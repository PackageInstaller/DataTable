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
	public GetPathData(GetPathData _1)
		: this()
	{
		PathType_ = _1.PathType_;
		ID_ = _1.ID_;
		P1_ = _1.P1_;
		Name_ = _1.Name_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPathData Clone()
	{
		return new GetPathData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetPathData);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPathData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PathType != _1.PathType)
		{
			return false;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PathType != GetPathType.GetPathType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)PathType);
		}
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P1);
		}
		if (Name != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Name);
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
	public void MergeFrom(GetPathData _1)
	{
		if (_1 != null)
		{
			if (_1.PathType != GetPathType.GetPathType_Unknow)
			{
				PathType = _1.PathType;
			}
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.Name != 0)
			{
				Name = _1.Name;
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
				PathType_ = (GetPathType)_1.ReadEnum();
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				P1 = _1.ReadInt32();
				break;
			case 32u:
				Name = _1.ReadInt32();
				break;
			}
		}
	}
}
