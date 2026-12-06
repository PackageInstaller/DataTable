using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOKFBNBMJCK : IMessage<MOKFBNBMJCK>, IMessage, IEquatable<MOKFBNBMJCK>, IDeepCloneable<MOKFBNBMJCK>, IBufferMessage
{
	private static readonly MessageParser<MOKFBNBMJCK> MMNJJHHIGGP = new MessageParser<MOKFBNBMJCK>(() => new MOKFBNBMJCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DPBGGLFLLOI = 1;

	private long CALJHEHLBCJ;

	public const int ODOKLNJDOMN = 2;

	private IEKHDHMPLHP NHEKGDNBPMN;

	public const int FMLIHKIPBCI = 3;

	private static readonly MapField<long, uint>.Codec MBHLOALJPDP = new MapField<long, uint>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<long, uint> HNDCAJJNOEM = new MapField<long, uint>();

	public const int FHMJDNKJHBL = 4;

	private static readonly FieldCodec<AIDDKICFGBB> OJCOFDLFJML = FieldCodec.ForMessage(34u, AIDDKICFGBB.IDHIIDONIOL);

	private readonly RepeatedField<AIDDKICFGBB> MBLNJOKMKGC = new RepeatedField<AIDDKICFGBB>();

	public const int NLKENHLNELM = 5;

	private static readonly FieldCodec<NHMELMGLPEA> ADCJJKGHJKF = FieldCodec.ForMessage(42u, NHMELMGLPEA.IDHIIDONIOL);

	private readonly RepeatedField<NHMELMGLPEA> ELODGBGGLML = new RepeatedField<NHMELMGLPEA>();

	public const int HMKEBLDADFK = 6;

	private static readonly FieldCodec<OKIBBNOBNBB> ELFPDNKLAEH = FieldCodec.ForMessage(50u, OKIBBNOBNBB.IDHIIDONIOL);

	private readonly RepeatedField<OKIBBNOBNBB> OCDGFHGMCOB = new RepeatedField<OKIBBNOBNBB>();

	public const int FKPHPKAFHII = 7;

	private static readonly FieldCodec<DOPCBAFCPHG> CJKOKOIAOIP = FieldCodec.ForMessage(58u, DOPCBAFCPHG.IDHIIDONIOL);

	private readonly RepeatedField<DOPCBAFCPHG> DGEFOBIJPIK = new RepeatedField<DOPCBAFCPHG>();

	public const int AMGLGNHLLDL = 8;

	private static readonly MapField<int, IEKHDHMPLHP>.Codec CENNAJJCHJM = new MapField<int, IEKHDHMPLHP>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, IEKHDHMPLHP.IDHIIDONIOL), 66u);

	private readonly MapField<int, IEKHDHMPLHP> FFNOLIOJLOH = new MapField<int, IEKHDHMPLHP>();

	public const int CGFLMDBDPOJ = 9;

	private MNGJHCFFDNH KLHPMLFPHIA;

	public const int EDACIBHIEPJ = 10;

	private FKNNAJNJDFE MBGKLMICCGA;

	public const int JIIMONIKLDH = 11;

	private HBAEEJMEJAD JNBLGGAHCHG;

	public const int GJFBJIEICKK = 12;

	private static readonly FieldCodec<MKKPIPELHJE> JMEMKIHLPHP = FieldCodec.ForMessage(98u, MKKPIPELHJE.IDHIIDONIOL);

	private readonly RepeatedField<MKKPIPELHJE> DKBLFEAJEIC = new RepeatedField<MKKPIPELHJE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MOKFBNBMJCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OKKOBIGLBFL
	{
		get
		{
			return CALJHEHLBCJ;
		}
		set
		{
			CALJHEHLBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEKHDHMPLHP EMJLFHOMIFE
	{
		get
		{
			return NHEKGDNBPMN;
		}
		set
		{
			NHEKGDNBPMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, uint> NDIDIGGKBMI => HNDCAJJNOEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AIDDKICFGBB> IKHDPFDBGDH => MBLNJOKMKGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NHMELMGLPEA> BAKFAMIKDIL => ELODGBGGLML;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OKIBBNOBNBB> FKMBHJGIGKJ => OCDGFHGMCOB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DOPCBAFCPHG> OIPJDBFONHD => DGEFOBIJPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, IEKHDHMPLHP> FONLBHAJPGN => FFNOLIOJLOH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNGJHCFFDNH MGCCJJDNCEI
	{
		get
		{
			return KLHPMLFPHIA;
		}
		set
		{
			KLHPMLFPHIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKNNAJNJDFE BCGNDGLJCFK
	{
		get
		{
			return MBGKLMICCGA;
		}
		set
		{
			MBGKLMICCGA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBAEEJMEJAD MMINIJCHMDB
	{
		get
		{
			return JNBLGGAHCHG;
		}
		set
		{
			JNBLGGAHCHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MKKPIPELHJE> LCIDILEDIMF => DKBLFEAJEIC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MOKFBNBMJCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OKKOBIGLBFL != FAGMGGJEEDO.OKKOBIGLBFL)
		{
			return false;
		}
		if (!object.Equals(EMJLFHOMIFE, FAGMGGJEEDO.EMJLFHOMIFE))
		{
			return false;
		}
		if (!NDIDIGGKBMI.Equals(FAGMGGJEEDO.NDIDIGGKBMI))
		{
			return false;
		}
		if (!MBLNJOKMKGC.Equals(FAGMGGJEEDO.MBLNJOKMKGC))
		{
			return false;
		}
		if (!ELODGBGGLML.Equals(FAGMGGJEEDO.ELODGBGGLML))
		{
			return false;
		}
		if (!OCDGFHGMCOB.Equals(FAGMGGJEEDO.OCDGFHGMCOB))
		{
			return false;
		}
		if (!DGEFOBIJPIK.Equals(FAGMGGJEEDO.DGEFOBIJPIK))
		{
			return false;
		}
		if (!FONLBHAJPGN.Equals(FAGMGGJEEDO.FONLBHAJPGN))
		{
			return false;
		}
		if (!object.Equals(MGCCJJDNCEI, FAGMGGJEEDO.MGCCJJDNCEI))
		{
			return false;
		}
		if (!object.Equals(BCGNDGLJCFK, FAGMGGJEEDO.BCGNDGLJCFK))
		{
			return false;
		}
		if (!object.Equals(MMINIJCHMDB, FAGMGGJEEDO.MMINIJCHMDB))
		{
			return false;
		}
		if (!DKBLFEAJEIC.Equals(FAGMGGJEEDO.DKBLFEAJEIC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOKFBNBMJCK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MOKFBNBMJCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OKKOBIGLBFL != 0L)
		{
			OKKOBIGLBFL = FAGMGGJEEDO.OKKOBIGLBFL;
		}
		if (FAGMGGJEEDO.NHEKGDNBPMN != null)
		{
			if (NHEKGDNBPMN == null)
			{
				EMJLFHOMIFE = new IEKHDHMPLHP();
			}
			EMJLFHOMIFE.MergeFrom(FAGMGGJEEDO.EMJLFHOMIFE);
		}
		HNDCAJJNOEM.Add(FAGMGGJEEDO.HNDCAJJNOEM);
		MBLNJOKMKGC.Add(FAGMGGJEEDO.MBLNJOKMKGC);
		ELODGBGGLML.Add(FAGMGGJEEDO.ELODGBGGLML);
		OCDGFHGMCOB.Add(FAGMGGJEEDO.OCDGFHGMCOB);
		DGEFOBIJPIK.Add(FAGMGGJEEDO.DGEFOBIJPIK);
		FFNOLIOJLOH.Add(FAGMGGJEEDO.FFNOLIOJLOH);
		if (FAGMGGJEEDO.KLHPMLFPHIA != null)
		{
			if (KLHPMLFPHIA == null)
			{
				MGCCJJDNCEI = new MNGJHCFFDNH();
			}
			MGCCJJDNCEI.MergeFrom(FAGMGGJEEDO.MGCCJJDNCEI);
		}
		if (FAGMGGJEEDO.MBGKLMICCGA != null)
		{
			if (MBGKLMICCGA == null)
			{
				BCGNDGLJCFK = new FKNNAJNJDFE();
			}
			BCGNDGLJCFK.MergeFrom(FAGMGGJEEDO.BCGNDGLJCFK);
		}
		if (FAGMGGJEEDO.JNBLGGAHCHG != null)
		{
			if (JNBLGGAHCHG == null)
			{
				MMINIJCHMDB = new HBAEEJMEJAD();
			}
			MMINIJCHMDB.MergeFrom(FAGMGGJEEDO.MMINIJCHMDB);
		}
		DKBLFEAJEIC.Add(FAGMGGJEEDO.DKBLFEAJEIC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OKKOBIGLBFL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OKKOBIGLBFL);
		}
		if (NHEKGDNBPMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMJLFHOMIFE);
		}
		num += HNDCAJJNOEM.CalculateSize(MBHLOALJPDP);
		num += MBLNJOKMKGC.CalculateSize(OJCOFDLFJML);
		num += ELODGBGGLML.CalculateSize(ADCJJKGHJKF);
		num += OCDGFHGMCOB.CalculateSize(ELFPDNKLAEH);
		num += DGEFOBIJPIK.CalculateSize(CJKOKOIAOIP);
		num += FFNOLIOJLOH.CalculateSize(CENNAJJCHJM);
		if (KLHPMLFPHIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MGCCJJDNCEI);
		}
		if (MBGKLMICCGA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BCGNDGLJCFK);
		}
		if (JNBLGGAHCHG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMINIJCHMDB);
		}
		num += DKBLFEAJEIC.CalculateSize(JMEMKIHLPHP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OKKOBIGLBFL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(OKKOBIGLBFL);
		}
		if (NHEKGDNBPMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EMJLFHOMIFE);
		}
		HNDCAJJNOEM.WriteTo(ref PIDKCNDGKEF, MBHLOALJPDP);
		MBLNJOKMKGC.WriteTo(ref PIDKCNDGKEF, OJCOFDLFJML);
		ELODGBGGLML.WriteTo(ref PIDKCNDGKEF, ADCJJKGHJKF);
		OCDGFHGMCOB.WriteTo(ref PIDKCNDGKEF, ELFPDNKLAEH);
		DGEFOBIJPIK.WriteTo(ref PIDKCNDGKEF, CJKOKOIAOIP);
		FFNOLIOJLOH.WriteTo(ref PIDKCNDGKEF, CENNAJJCHJM);
		if (KLHPMLFPHIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MGCCJJDNCEI);
		}
		if (MBGKLMICCGA != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(BCGNDGLJCFK);
		}
		if (JNBLGGAHCHG != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(MMINIJCHMDB);
		}
		DKBLFEAJEIC.WriteTo(ref PIDKCNDGKEF, JMEMKIHLPHP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOKFBNBMJCK(MOKFBNBMJCK FAGMGGJEEDO)
		: this()
	{
		CALJHEHLBCJ = FAGMGGJEEDO.CALJHEHLBCJ;
		NHEKGDNBPMN = ((FAGMGGJEEDO.NHEKGDNBPMN != null) ? FAGMGGJEEDO.NHEKGDNBPMN.Clone() : null);
		HNDCAJJNOEM = FAGMGGJEEDO.HNDCAJJNOEM.Clone();
		MBLNJOKMKGC = FAGMGGJEEDO.MBLNJOKMKGC.Clone();
		ELODGBGGLML = FAGMGGJEEDO.ELODGBGGLML.Clone();
		OCDGFHGMCOB = FAGMGGJEEDO.OCDGFHGMCOB.Clone();
		DGEFOBIJPIK = FAGMGGJEEDO.DGEFOBIJPIK.Clone();
		FFNOLIOJLOH = FAGMGGJEEDO.FFNOLIOJLOH.Clone();
		KLHPMLFPHIA = ((FAGMGGJEEDO.KLHPMLFPHIA != null) ? FAGMGGJEEDO.KLHPMLFPHIA.Clone() : null);
		MBGKLMICCGA = ((FAGMGGJEEDO.MBGKLMICCGA != null) ? FAGMGGJEEDO.MBGKLMICCGA.Clone() : null);
		JNBLGGAHCHG = ((FAGMGGJEEDO.JNBLGGAHCHG != null) ? FAGMGGJEEDO.JNBLGGAHCHG.Clone() : null);
		DKBLFEAJEIC = FAGMGGJEEDO.DKBLFEAJEIC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOKFBNBMJCK Clone()
	{
		return new MOKFBNBMJCK(this);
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
				OKKOBIGLBFL = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (NHEKGDNBPMN == null)
				{
					EMJLFHOMIFE = new IEKHDHMPLHP();
				}
				NJLELAOLJLP.ReadMessage(EMJLFHOMIFE);
				break;
			case 26u:
				HNDCAJJNOEM.AddEntriesFrom(ref NJLELAOLJLP, MBHLOALJPDP);
				break;
			case 34u:
				MBLNJOKMKGC.AddEntriesFrom(ref NJLELAOLJLP, OJCOFDLFJML);
				break;
			case 42u:
				ELODGBGGLML.AddEntriesFrom(ref NJLELAOLJLP, ADCJJKGHJKF);
				break;
			case 50u:
				OCDGFHGMCOB.AddEntriesFrom(ref NJLELAOLJLP, ELFPDNKLAEH);
				break;
			case 58u:
				DGEFOBIJPIK.AddEntriesFrom(ref NJLELAOLJLP, CJKOKOIAOIP);
				break;
			case 66u:
				FFNOLIOJLOH.AddEntriesFrom(ref NJLELAOLJLP, CENNAJJCHJM);
				break;
			case 74u:
				if (KLHPMLFPHIA == null)
				{
					MGCCJJDNCEI = new MNGJHCFFDNH();
				}
				NJLELAOLJLP.ReadMessage(MGCCJJDNCEI);
				break;
			case 82u:
				if (MBGKLMICCGA == null)
				{
					BCGNDGLJCFK = new FKNNAJNJDFE();
				}
				NJLELAOLJLP.ReadMessage(BCGNDGLJCFK);
				break;
			case 90u:
				if (JNBLGGAHCHG == null)
				{
					MMINIJCHMDB = new HBAEEJMEJAD();
				}
				NJLELAOLJLP.ReadMessage(MMINIJCHMDB);
				break;
			case 98u:
				DKBLFEAJEIC.AddEntriesFrom(ref NJLELAOLJLP, JMEMKIHLPHP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKKOBIGLBFL != 0L)
		{
			num ^= OKKOBIGLBFL.GetHashCode();
		}
		if (NHEKGDNBPMN != null)
		{
			num ^= EMJLFHOMIFE.GetHashCode();
		}
		num ^= NDIDIGGKBMI.GetHashCode();
		num ^= MBLNJOKMKGC.GetHashCode();
		num ^= ELODGBGGLML.GetHashCode();
		num ^= OCDGFHGMCOB.GetHashCode();
		num ^= DGEFOBIJPIK.GetHashCode();
		num ^= FONLBHAJPGN.GetHashCode();
		if (KLHPMLFPHIA != null)
		{
			num ^= MGCCJJDNCEI.GetHashCode();
		}
		if (MBGKLMICCGA != null)
		{
			num ^= BCGNDGLJCFK.GetHashCode();
		}
		if (JNBLGGAHCHG != null)
		{
			num ^= MMINIJCHMDB.GetHashCode();
		}
		num ^= DKBLFEAJEIC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOKFBNBMJCK);
	}
}
