using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KPHLCLACBEF : IMessage<KPHLCLACBEF>, IMessage, IEquatable<KPHLCLACBEF>, IDeepCloneable<KPHLCLACBEF>, IBufferMessage
{
	private static readonly MessageParser<KPHLCLACBEF> MMNJJHHIGGP = new MessageParser<KPHLCLACBEF>(() => new KPHLCLACBEF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KMKOAOLMOFG = 1;

	private static readonly MapField<ulong, ulong>.Codec LKKFPFEOEEP = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 10u);

	private readonly MapField<ulong, ulong> FMLAFIJHGAJ = new MapField<ulong, ulong>();

	public const int MHENHLFEKOP = 2;

	private static readonly MapField<ulong, ulong>.Codec DPGMJPCGEFK = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 18u);

	private readonly MapField<ulong, ulong> FMNJBLLJEFA = new MapField<ulong, ulong>();

	public const int PFCLPAGHADN = 3;

	private static readonly MapField<ulong, DHJNJLCNCHG>.Codec PCBKCFBKDDC = new MapField<ulong, DHJNJLCNCHG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DHJNJLCNCHG.IDHIIDONIOL), 26u);

	private readonly MapField<ulong, DHJNJLCNCHG> CDMAHKGMPEO = new MapField<ulong, DHJNJLCNCHG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KPHLCLACBEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SocialReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ulong> COFNEJPNEJO => FMLAFIJHGAJ;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ulong> LPPFJPFPGFD => FMNJBLLJEFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, DHJNJLCNCHG> GMIPJNKIHKE => CDMAHKGMPEO;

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
			case 10u:
				FMLAFIJHGAJ.AddEntriesFrom(ref NJLELAOLJLP, LKKFPFEOEEP);
				break;
			case 18u:
				FMNJBLLJEFA.AddEntriesFrom(ref NJLELAOLJLP, DPGMJPCGEFK);
				break;
			case 26u:
				CDMAHKGMPEO.AddEntriesFrom(ref NJLELAOLJLP, PCBKCFBKDDC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KPHLCLACBEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FMLAFIJHGAJ.Add(FAGMGGJEEDO.FMLAFIJHGAJ);
			FMNJBLLJEFA.Add(FAGMGGJEEDO.FMNJBLLJEFA);
			CDMAHKGMPEO.Add(FAGMGGJEEDO.CDMAHKGMPEO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FMLAFIJHGAJ.CalculateSize(LKKFPFEOEEP);
		num += FMNJBLLJEFA.CalculateSize(DPGMJPCGEFK);
		num += CDMAHKGMPEO.CalculateSize(PCBKCFBKDDC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPHLCLACBEF Clone()
	{
		return new KPHLCLACBEF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPHLCLACBEF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FMLAFIJHGAJ.WriteTo(ref PIDKCNDGKEF, LKKFPFEOEEP);
		FMNJBLLJEFA.WriteTo(ref PIDKCNDGKEF, DPGMJPCGEFK);
		CDMAHKGMPEO.WriteTo(ref PIDKCNDGKEF, PCBKCFBKDDC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KPHLCLACBEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!COFNEJPNEJO.Equals(FAGMGGJEEDO.COFNEJPNEJO))
		{
			return false;
		}
		if (!LPPFJPFPGFD.Equals(FAGMGGJEEDO.LPPFJPFPGFD))
		{
			return false;
		}
		if (!GMIPJNKIHKE.Equals(FAGMGGJEEDO.GMIPJNKIHKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= COFNEJPNEJO.GetHashCode();
		num ^= LPPFJPFPGFD.GetHashCode();
		num ^= GMIPJNKIHKE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPHLCLACBEF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPHLCLACBEF(KPHLCLACBEF FAGMGGJEEDO)
		: this()
	{
		FMLAFIJHGAJ = FAGMGGJEEDO.FMLAFIJHGAJ.Clone();
		FMNJBLLJEFA = FAGMGGJEEDO.FMNJBLLJEFA.Clone();
		CDMAHKGMPEO = FAGMGGJEEDO.CDMAHKGMPEO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
