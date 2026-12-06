using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PEJAJHKMJKB : IMessage<PEJAJHKMJKB>, IMessage, IEquatable<PEJAJHKMJKB>, IDeepCloneable<PEJAJHKMJKB>, IBufferMessage
{
	private static readonly MessageParser<PEJAJHKMJKB> MMNJJHHIGGP = new MessageParser<PEJAJHKMJKB>(() => new PEJAJHKMJKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 1;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(10u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	public const int GCDPNIAGFDI = 2;

	private static readonly MapField<uint, bool>.Codec HBKPBIPPLIP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> OFPHJABODPE = new MapField<uint, bool>();

	public const int PBJCJJJPDOJ = 3;

	private static readonly MapField<uint, bool>.Codec BGEGKJFFJDO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> CCNCKCLDLEL = new MapField<uint, bool>();

	public const int EDPOPMEFEPE = 12;

	private static readonly MapField<uint, bool>.Codec MEKKANACKJM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 98u);

	private readonly MapField<uint, bool> IMPGIKEEPMM = new MapField<uint, bool>();

	public const int ACIGNEGFJEL = 5;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec GDABLIFBDED = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 42u);

	private readonly MapField<ulong, MNMMEGENCKD> DFOOPEKDBPB = new MapField<ulong, MNMMEGENCKD>();

	public const int DAGCIPDCHIE = 6;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec CFKMEDCBNDL = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 50u);

	private readonly MapField<ulong, MNMMEGENCKD> CNPBIJCGFLL = new MapField<ulong, MNMMEGENCKD>();

	public const int AEFNCOIOEDB = 7;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec PMEJJKEFLEB = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 58u);

	private readonly MapField<ulong, MNMMEGENCKD> DNBALNKMIIL = new MapField<ulong, MNMMEGENCKD>();

	public const int ENFCMAPINBD = 8;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec MLCBCHOMBAP = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 66u);

	private readonly MapField<ulong, MNMMEGENCKD> ACAFDPIOJED = new MapField<ulong, MNMMEGENCKD>();

	public const int KEDOMJPEHPG = 9;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec KDIODBLFIHP = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 74u);

	private readonly MapField<ulong, MNMMEGENCKD> ECDCHPEENBH = new MapField<ulong, MNMMEGENCKD>();

	public const int CPKKKJBPCON = 10;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec DPIFGOPLDOM = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 82u);

	private readonly MapField<ulong, MNMMEGENCKD> AMENBODJKPO = new MapField<ulong, MNMMEGENCKD>();

	public const int CILBFBLKOGJ = 11;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec LHCPBCKGEDK = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 90u);

	private readonly MapField<ulong, MNMMEGENCKD> KCKKOLFCOCJ = new MapField<ulong, MNMMEGENCKD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEJAJHKMJKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> BCOCAKLHABK => OFPHJABODPE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> HDJMCLGAPJN => CCNCKCLDLEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> IJOBDMJAJJO => IMPGIKEEPMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> NDHPAOLAAIL => DFOOPEKDBPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> GDJKBLAAGPA => CNPBIJCGFLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> OHFNJNPENJL => DNBALNKMIIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, MNMMEGENCKD> NPALDKPCKFO => ACAFDPIOJED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> FDKDLAKOKAL => ECDCHPEENBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, MNMMEGENCKD> EENBFENBMAO => AMENBODJKPO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, MNMMEGENCKD> DBNNKBILIIH => KCKKOLFCOCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEJAJHKMJKB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PEJAJHKMJKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
		{
			return false;
		}
		if (!BCOCAKLHABK.Equals(FAGMGGJEEDO.BCOCAKLHABK))
		{
			return false;
		}
		if (!HDJMCLGAPJN.Equals(FAGMGGJEEDO.HDJMCLGAPJN))
		{
			return false;
		}
		if (!IJOBDMJAJJO.Equals(FAGMGGJEEDO.IJOBDMJAJJO))
		{
			return false;
		}
		if (!NDHPAOLAAIL.Equals(FAGMGGJEEDO.NDHPAOLAAIL))
		{
			return false;
		}
		if (!GDJKBLAAGPA.Equals(FAGMGGJEEDO.GDJKBLAAGPA))
		{
			return false;
		}
		if (!OHFNJNPENJL.Equals(FAGMGGJEEDO.OHFNJNPENJL))
		{
			return false;
		}
		if (!NPALDKPCKFO.Equals(FAGMGGJEEDO.NPALDKPCKFO))
		{
			return false;
		}
		if (!FDKDLAKOKAL.Equals(FAGMGGJEEDO.FDKDLAKOKAL))
		{
			return false;
		}
		if (!EENBFENBMAO.Equals(FAGMGGJEEDO.EENBFENBMAO))
		{
			return false;
		}
		if (!DBNNKBILIIH.Equals(FAGMGGJEEDO.DBNNKBILIIH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEJAJHKMJKB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEJAJHKMJKB(PEJAJHKMJKB FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE.Clone();
		CCNCKCLDLEL = FAGMGGJEEDO.CCNCKCLDLEL.Clone();
		IMPGIKEEPMM = FAGMGGJEEDO.IMPGIKEEPMM.Clone();
		DFOOPEKDBPB = FAGMGGJEEDO.DFOOPEKDBPB.Clone();
		CNPBIJCGFLL = FAGMGGJEEDO.CNPBIJCGFLL.Clone();
		DNBALNKMIIL = FAGMGGJEEDO.DNBALNKMIIL.Clone();
		ACAFDPIOJED = FAGMGGJEEDO.ACAFDPIOJED.Clone();
		ECDCHPEENBH = FAGMGGJEEDO.ECDCHPEENBH.Clone();
		AMENBODJKPO = FAGMGGJEEDO.AMENBODJKPO.Clone();
		KCKKOLFCOCJ = FAGMGGJEEDO.KCKKOLFCOCJ.Clone();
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
			case 10u:
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
				break;
			case 18u:
				OFPHJABODPE.AddEntriesFrom(ref NJLELAOLJLP, HBKPBIPPLIP);
				break;
			case 26u:
				CCNCKCLDLEL.AddEntriesFrom(ref NJLELAOLJLP, BGEGKJFFJDO);
				break;
			case 42u:
				DFOOPEKDBPB.AddEntriesFrom(ref NJLELAOLJLP, GDABLIFBDED);
				break;
			case 50u:
				CNPBIJCGFLL.AddEntriesFrom(ref NJLELAOLJLP, CFKMEDCBNDL);
				break;
			case 58u:
				DNBALNKMIIL.AddEntriesFrom(ref NJLELAOLJLP, PMEJJKEFLEB);
				break;
			case 66u:
				ACAFDPIOJED.AddEntriesFrom(ref NJLELAOLJLP, MLCBCHOMBAP);
				break;
			case 74u:
				ECDCHPEENBH.AddEntriesFrom(ref NJLELAOLJLP, KDIODBLFIHP);
				break;
			case 82u:
				AMENBODJKPO.AddEntriesFrom(ref NJLELAOLJLP, DPIFGOPLDOM);
				break;
			case 90u:
				KCKKOLFCOCJ.AddEntriesFrom(ref NJLELAOLJLP, LHCPBCKGEDK);
				break;
			case 98u:
				IMPGIKEEPMM.AddEntriesFrom(ref NJLELAOLJLP, MEKKANACKJM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
		OFPHJABODPE.WriteTo(ref PIDKCNDGKEF, HBKPBIPPLIP);
		CCNCKCLDLEL.WriteTo(ref PIDKCNDGKEF, BGEGKJFFJDO);
		DFOOPEKDBPB.WriteTo(ref PIDKCNDGKEF, GDABLIFBDED);
		CNPBIJCGFLL.WriteTo(ref PIDKCNDGKEF, CFKMEDCBNDL);
		DNBALNKMIIL.WriteTo(ref PIDKCNDGKEF, PMEJJKEFLEB);
		ACAFDPIOJED.WriteTo(ref PIDKCNDGKEF, MLCBCHOMBAP);
		ECDCHPEENBH.WriteTo(ref PIDKCNDGKEF, KDIODBLFIHP);
		AMENBODJKPO.WriteTo(ref PIDKCNDGKEF, DPIFGOPLDOM);
		KCKKOLFCOCJ.WriteTo(ref PIDKCNDGKEF, LHCPBCKGEDK);
		IMPGIKEEPMM.WriteTo(ref PIDKCNDGKEF, MEKKANACKJM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
		num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
		num += OFPHJABODPE.CalculateSize(HBKPBIPPLIP);
		num += CCNCKCLDLEL.CalculateSize(BGEGKJFFJDO);
		num += IMPGIKEEPMM.CalculateSize(MEKKANACKJM);
		num += DFOOPEKDBPB.CalculateSize(GDABLIFBDED);
		num += CNPBIJCGFLL.CalculateSize(CFKMEDCBNDL);
		num += DNBALNKMIIL.CalculateSize(PMEJJKEFLEB);
		num += ACAFDPIOJED.CalculateSize(MLCBCHOMBAP);
		num += ECDCHPEENBH.CalculateSize(KDIODBLFIHP);
		num += AMENBODJKPO.CalculateSize(DPIFGOPLDOM);
		num += KCKKOLFCOCJ.CalculateSize(LHCPBCKGEDK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PEJAJHKMJKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			OFPHJABODPE.Add(FAGMGGJEEDO.OFPHJABODPE);
			CCNCKCLDLEL.Add(FAGMGGJEEDO.CCNCKCLDLEL);
			IMPGIKEEPMM.Add(FAGMGGJEEDO.IMPGIKEEPMM);
			DFOOPEKDBPB.Add(FAGMGGJEEDO.DFOOPEKDBPB);
			CNPBIJCGFLL.Add(FAGMGGJEEDO.CNPBIJCGFLL);
			DNBALNKMIIL.Add(FAGMGGJEEDO.DNBALNKMIIL);
			ACAFDPIOJED.Add(FAGMGGJEEDO.ACAFDPIOJED);
			ECDCHPEENBH.Add(FAGMGGJEEDO.ECDCHPEENBH);
			AMENBODJKPO.Add(FAGMGGJEEDO.AMENBODJKPO);
			KCKKOLFCOCJ.Add(FAGMGGJEEDO.KCKKOLFCOCJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCMECKLNNCK.GetHashCode();
		num ^= BCOCAKLHABK.GetHashCode();
		num ^= HDJMCLGAPJN.GetHashCode();
		num ^= IJOBDMJAJJO.GetHashCode();
		num ^= NDHPAOLAAIL.GetHashCode();
		num ^= GDJKBLAAGPA.GetHashCode();
		num ^= OHFNJNPENJL.GetHashCode();
		num ^= NPALDKPCKFO.GetHashCode();
		num ^= FDKDLAKOKAL.GetHashCode();
		num ^= EENBFENBMAO.GetHashCode();
		num ^= DBNNKBILIIH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEJAJHKMJKB Clone()
	{
		return new PEJAJHKMJKB(this);
	}
}
