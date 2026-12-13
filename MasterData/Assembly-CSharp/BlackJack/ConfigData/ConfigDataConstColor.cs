using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataConstColor : IMessage<ConfigDataConstColor>, IMessage, IEquatable<ConfigDataConstColor>, IDeepCloneable<ConfigDataConstColor>
{
	private static readonly MessageParser<ConfigDataConstColor> _parser = new MessageParser<ConfigDataConstColor>(() => new ConfigDataConstColor());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RFieldNumber = 3;

	private float R_;

	public const int GFieldNumber = 4;

	private float G_;

	public const int BFieldNumber = 5;

	private float B_;

	public const int AFieldNumber = 6;

	private float A_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataConstColor> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataConstColorReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public float R
	{
		get
		{
			return R_;
		}
		set
		{
			R_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float G
	{
		get
		{
			return G_;
		}
		set
		{
			G_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float B
	{
		get
		{
			return B_;
		}
		set
		{
			B_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float A
	{
		get
		{
			return A_;
		}
		set
		{
			A_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataConstColor()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataConstColor(ConfigDataConstColor _1)
		: this()
	{
		ID_ = _1.ID_;
		R_ = _1.R_;
		G_ = _1.G_;
		B_ = _1.B_;
		A_ = _1.A_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataConstColor Clone()
	{
		return new ConfigDataConstColor(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataConstColor);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataConstColor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(R, _1.R))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G, _1.G))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(B, _1.B))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(A, _1.A))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (R != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(R);
		}
		if (G != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G);
		}
		if (B != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(B);
		}
		if (A != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(A);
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (R != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(R);
		}
		if (G != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(G);
		}
		if (B != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(B);
		}
		if (A != 0f)
		{
			_1.WriteRawTag(53);
			_1.WriteFloat(A);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (R != 0f)
		{
			num += 5;
		}
		if (G != 0f)
		{
			num += 5;
		}
		if (B != 0f)
		{
			num += 5;
		}
		if (A != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataConstColor _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.R != 0f)
			{
				R = _1.R;
			}
			if (_1.G != 0f)
			{
				G = _1.G;
			}
			if (_1.B != 0f)
			{
				B = _1.B;
			}
			if (_1.A != 0f)
			{
				A = _1.A;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 29u:
				R = _1.ReadFloat();
				break;
			case 37u:
				G = _1.ReadFloat();
				break;
			case 45u:
				B = _1.ReadFloat();
				break;
			case 53u:
				A = _1.ReadFloat();
				break;
			}
		}
	}
}
