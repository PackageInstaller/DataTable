using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ENBBJLEAKBK : IMessage<ENBBJLEAKBK>, IMessage, IEquatable<ENBBJLEAKBK>, IDeepCloneable<ENBBJLEAKBK>, IBufferMessage
{
	private static readonly MessageParser<ENBBJLEAKBK> MMNJJHHIGGP = new MessageParser<ENBBJLEAKBK>(() => new ENBBJLEAKBK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int LNEOLFIMIGM = 2;

	private static readonly FieldCodec<uint> ABPLDBOMLPF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JKLABCMNOPH = new RepeatedField<uint>();

	public const int MKMJHAGMOBB = 3;

	private static readonly FieldCodec<uint> IADDHMIGFJD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FALIPEPGAIO = new RepeatedField<uint>();

	public const int HMDKGNOOOPN = 4;

	private static readonly MapField<int, JGKHKCPAJMH>.Codec BMPPEPMILGE = new MapField<int, JGKHKCPAJMH>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, JGKHKCPAJMH.IDHIIDONIOL), 34u);

	private readonly MapField<int, JGKHKCPAJMH> FHCMHLMOONH = new MapField<int, JGKHKCPAJMH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ENBBJLEAKBK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OELCDJDJPFP => JKLABCMNOPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JCOMPPIOEOE => FALIPEPGAIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, JGKHKCPAJMH> PKDCMOHFJNI => FHCMHLMOONH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENBBJLEAKBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			JKLABCMNOPH.Add(FAGMGGJEEDO.JKLABCMNOPH);
			FALIPEPGAIO.Add(FAGMGGJEEDO.FALIPEPGAIO);
			FHCMHLMOONH.Add(FAGMGGJEEDO.FHCMHLMOONH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENBBJLEAKBK Clone()
	{
		return new ENBBJLEAKBK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += JKLABCMNOPH.CalculateSize(ABPLDBOMLPF);
		num += FALIPEPGAIO.CalculateSize(IADDHMIGFJD);
		num += FHCMHLMOONH.CalculateSize(BMPPEPMILGE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENBBJLEAKBK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENBBJLEAKBK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= JKLABCMNOPH.GetHashCode();
		num ^= FALIPEPGAIO.GetHashCode();
		num ^= PKDCMOHFJNI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENBBJLEAKBK(ENBBJLEAKBK FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JKLABCMNOPH = FAGMGGJEEDO.JKLABCMNOPH.Clone();
		FALIPEPGAIO = FAGMGGJEEDO.FALIPEPGAIO.Clone();
		FHCMHLMOONH = FAGMGGJEEDO.FHCMHLMOONH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JKLABCMNOPH.AddEntriesFrom(ref NJLELAOLJLP, ABPLDBOMLPF);
				break;
			case 24u:
			case 26u:
				FALIPEPGAIO.AddEntriesFrom(ref NJLELAOLJLP, IADDHMIGFJD);
				break;
			case 34u:
				FHCMHLMOONH.AddEntriesFrom(ref NJLELAOLJLP, BMPPEPMILGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		JKLABCMNOPH.WriteTo(ref PIDKCNDGKEF, ABPLDBOMLPF);
		FALIPEPGAIO.WriteTo(ref PIDKCNDGKEF, IADDHMIGFJD);
		FHCMHLMOONH.WriteTo(ref PIDKCNDGKEF, BMPPEPMILGE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ENBBJLEAKBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!JKLABCMNOPH.Equals(FAGMGGJEEDO.JKLABCMNOPH))
		{
			return false;
		}
		if (!FALIPEPGAIO.Equals(FAGMGGJEEDO.FALIPEPGAIO))
		{
			return false;
		}
		if (!PKDCMOHFJNI.Equals(FAGMGGJEEDO.PKDCMOHFJNI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
