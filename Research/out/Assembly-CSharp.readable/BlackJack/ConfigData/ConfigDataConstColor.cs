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
	public ConfigDataConstColor(ConfigDataConstColor p1)
		: this()
	{
		ID_ = p1.ID_;
		R_ = p1.R_;
		G_ = p1.G_;
		B_ = p1.B_;
		A_ = p1.A_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataConstColor Clone()
	{
		return new ConfigDataConstColor(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataConstColor);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataConstColor p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(R, p1.R))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G, p1.G))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(B, p1.B))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(A, p1.A))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (R != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(R);
		}
		if (G != 0f)
		{
			p1.WriteRawTag(37);
			p1.WriteFloat(G);
		}
		if (B != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(B);
		}
		if (A != 0f)
		{
			p1.WriteRawTag(53);
			p1.WriteFloat(A);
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
	public void MergeFrom(ConfigDataConstColor p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.R != 0f)
			{
				R = p1.R;
			}
			if (p1.G != 0f)
			{
				G = p1.G;
			}
			if (p1.B != 0f)
			{
				B = p1.B;
			}
			if (p1.A != 0f)
			{
				A = p1.A;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 29u:
				R = p1.ReadFloat();
				break;
			case 37u:
				G = p1.ReadFloat();
				break;
			case 45u:
				B = p1.ReadFloat();
				break;
			case 53u:
				A = p1.ReadFloat();
				break;
			}
		}
	}
}
