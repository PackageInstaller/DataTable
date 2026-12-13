using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSaveExploreClientDataReq : IMessage<SouShenSaveExploreClientDataReq>, IMessage, IEquatable<SouShenSaveExploreClientDataReq>, IDeepCloneable<SouShenSaveExploreClientDataReq>
{
	private static readonly MessageParser<SouShenSaveExploreClientDataReq> _parser = new MessageParser<SouShenSaveExploreClientDataReq>(() => new SouShenSaveExploreClientDataReq());

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int AreaId_;

	public const int PlaceIdFieldNumber = 2;

	private int PlaceId_;

	public const int XFieldNumber = 3;

	private float X_;

	public const int YFieldNumber = 4;

	private float Y_;

	public const int ZFieldNumber = 5;

	private float Z_;

	public const int TimeFieldNumber = 6;

	private long Time_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSaveExploreClientDataReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AreaId
	{
		get
		{
			return AreaId_;
		}
		set
		{
			AreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaceId
	{
		get
		{
			return PlaceId_;
		}
		set
		{
			PlaceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Z
	{
		get
		{
			return Z_;
		}
		set
		{
			Z_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq(SouShenSaveExploreClientDataReq _1)
		: this()
	{
		AreaId_ = _1.AreaId_;
		PlaceId_ = _1.PlaceId_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		Z_ = _1.Z_;
		Time_ = _1.Time_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq Clone()
	{
		return new SouShenSaveExploreClientDataReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenSaveExploreClientDataReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSaveExploreClientDataReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AreaId != _1.AreaId)
		{
			return false;
		}
		if (PlaceId != _1.PlaceId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, _1.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, _1.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Z, _1.Z))
		{
			return false;
		}
		if (Time != _1.Time)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		if (PlaceId != 0)
		{
			num ^= PlaceId.GetHashCode();
		}
		if (X != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (Y != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (Z != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Z);
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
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
		if (AreaId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AreaId);
		}
		if (PlaceId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PlaceId);
		}
		if (X != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(X);
		}
		if (Y != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(Y);
		}
		if (Z != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(Z);
		}
		if (Time != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(Time);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (PlaceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaceId);
		}
		if (X != 0f)
		{
			num += 5;
		}
		if (Y != 0f)
		{
			num += 5;
		}
		if (Z != 0f)
		{
			num += 5;
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenSaveExploreClientDataReq _1)
	{
		if (_1 != null)
		{
			if (_1.AreaId != 0)
			{
				AreaId = _1.AreaId;
			}
			if (_1.PlaceId != 0)
			{
				PlaceId = _1.PlaceId;
			}
			if (_1.X != 0f)
			{
				X = _1.X;
			}
			if (_1.Y != 0f)
			{
				Y = _1.Y;
			}
			if (_1.Z != 0f)
			{
				Z = _1.Z;
			}
			if (_1.Time != 0L)
			{
				Time = _1.Time;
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
				AreaId = _1.ReadInt32();
				break;
			case 16u:
				PlaceId = _1.ReadInt32();
				break;
			case 29u:
				X = _1.ReadFloat();
				break;
			case 37u:
				Y = _1.ReadFloat();
				break;
			case 45u:
				Z = _1.ReadFloat();
				break;
			case 48u:
				Time = _1.ReadInt64();
				break;
			}
		}
	}
}
