using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GNENLJNGAEO : IMessage<GNENLJNGAEO>, IMessage, IEquatable<GNENLJNGAEO>, IDeepCloneable<GNENLJNGAEO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GNENLJNGAEO> MMNJJHHIGGP = new MessageParser<GNENLJNGAEO>(() => new GNENLJNGAEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MFDLKKFLCIB = 1;

	private static readonly FieldCodec<KJJMGKGAOAK> IPDHKJCIGAM = FieldCodec.ForMessage(10u, KJJMGKGAOAK.IDHIIDONIOL);

	private readonly RepeatedField<KJJMGKGAOAK> EPPOOOPBGLI = new RepeatedField<KJJMGKGAOAK>();

	public const int AFKLAPFCBNI = 2;

	private static readonly MapField<uint, uint>.Codec HKGJGPKMDOA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> CKOAIKJDOMI = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GNENLJNGAEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KJJMGKGAOAK> JDHPLLHFJOB => EPPOOOPBGLI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AOAACCJIGPG => CKOAIKJDOMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GNENLJNGAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EPPOOOPBGLI.Equals(FAGMGGJEEDO.EPPOOOPBGLI))
		{
			return false;
		}
		if (!AOAACCJIGPG.Equals(FAGMGGJEEDO.AOAACCJIGPG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNENLJNGAEO Clone()
	{
		return new GNENLJNGAEO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				EPPOOOPBGLI.AddEntriesFrom(ref NJLELAOLJLP, IPDHKJCIGAM);
				break;
			case 18u:
				CKOAIKJDOMI.AddEntriesFrom(ref NJLELAOLJLP, HKGJGPKMDOA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EPPOOOPBGLI.CalculateSize(IPDHKJCIGAM);
		num += CKOAIKJDOMI.CalculateSize(HKGJGPKMDOA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11061u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNENLJNGAEO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GNENLJNGAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EPPOOOPBGLI.Add(FAGMGGJEEDO.EPPOOOPBGLI);
			CKOAIKJDOMI.Add(FAGMGGJEEDO.CKOAIKJDOMI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNENLJNGAEO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EPPOOOPBGLI.GetHashCode();
		num ^= AOAACCJIGPG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNENLJNGAEO(GNENLJNGAEO FAGMGGJEEDO)
		: this()
	{
		EPPOOOPBGLI = FAGMGGJEEDO.EPPOOOPBGLI.Clone();
		CKOAIKJDOMI = FAGMGGJEEDO.CKOAIKJDOMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EPPOOOPBGLI.WriteTo(ref PIDKCNDGKEF, IPDHKJCIGAM);
		CKOAIKJDOMI.WriteTo(ref PIDKCNDGKEF, HKGJGPKMDOA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
