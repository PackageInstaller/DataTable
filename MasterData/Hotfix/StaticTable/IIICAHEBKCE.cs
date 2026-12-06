using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IIICAHEBKCE : FNJFJGIKAEC, IMessage<IIICAHEBKCE>, IMessage, IEquatable<IIICAHEBKCE>, IDeepCloneable<IIICAHEBKCE>
{
	private static readonly MessageParser<IIICAHEBKCE> MMNJJHHIGGP = new MessageParser<IIICAHEBKCE>(() => new IIICAHEBKCE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int ONLHHDMDDPL = 4;

	private static readonly FieldCodec<uint> GOOLPCHPMGN = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AFMBMPONJAA = new RepeatedField<uint>();

	public const int GEKOLJAEIBM = 5;

	private JHCFGJPMEPJ ICKOOCNGEHO;

	public const int EEKNOFPCPBP = 6;

	private JHCFGJPMEPJ MDILLEJKOKH;

	public const int JHNFLJGMLJN = 7;

	private uint OCCELBOOKHD;

	public const int NDAGJNOJBIP = 8;

	private uint KAELIFKAJMK;

	public const int BKPHLGDFPCH = 9;

	private uint MJJOHABAGBH;

	[DebuggerNonUserCode]
	public static MessageParser<IIICAHEBKCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomDispatchPlaceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFKHHCLLGDN => AFMBMPONJAA;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ ODOGJLIGNNF
	{
		get
		{
			return ICKOOCNGEHO;
		}
		set
		{
			ICKOOCNGEHO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GICJJDPCHNE
	{
		get
		{
			return MDILLEJKOKH;
		}
		set
		{
			MDILLEJKOKH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGFNEAKACDG
	{
		get
		{
			return KAELIFKAJMK;
		}
		set
		{
			KAELIFKAJMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public RepeatedField<uint> AFGENGNGGDF => PFKHHCLLGDN;

	public JHCFGJPMEPJ INIJCFJPPFG => ODOGJLIGNNF;

	public JHCFGJPMEPJ MHCMBJDGLPF => GICJJDPCHNE;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public uint GGJLKLIECAM => NGFNEAKACDG;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		AFMBMPONJAA.WriteTo(PIDKCNDGKEF, GOOLPCHPMGN);
		if (ICKOOCNGEHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ODOGJLIGNNF);
		}
		if (MDILLEJKOKH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GICJJDPCHNE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (NGFNEAKACDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NGFNEAKACDG);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 32u:
			case 34u:
				AFMBMPONJAA.AddEntriesFrom(NJLELAOLJLP, GOOLPCHPMGN);
				break;
			case 42u:
				if (ICKOOCNGEHO == null)
				{
					ICKOOCNGEHO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(ICKOOCNGEHO);
				break;
			case 50u:
				if (MDILLEJKOKH == null)
				{
					MDILLEJKOKH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(MDILLEJKOKH);
				break;
			case 56u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NGFNEAKACDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IIICAHEBKCE(IIICAHEBKCE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		AFMBMPONJAA = FAGMGGJEEDO.AFMBMPONJAA.Clone();
		ODOGJLIGNNF = ((FAGMGGJEEDO.ICKOOCNGEHO != null) ? FAGMGGJEEDO.ODOGJLIGNNF.Clone() : null);
		GICJJDPCHNE = ((FAGMGGJEEDO.MDILLEJKOKH != null) ? FAGMGGJEEDO.GICJJDPCHNE.Clone() : null);
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		KAELIFKAJMK = FAGMGGJEEDO.KAELIFKAJMK;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IIICAHEBKCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		AFMBMPONJAA.Add(FAGMGGJEEDO.AFMBMPONJAA);
		if (FAGMGGJEEDO.ICKOOCNGEHO != null)
		{
			if (ICKOOCNGEHO == null)
			{
				ICKOOCNGEHO = new JHCFGJPMEPJ();
			}
			ODOGJLIGNNF.MergeFrom(FAGMGGJEEDO.ODOGJLIGNNF);
		}
		if (FAGMGGJEEDO.MDILLEJKOKH != null)
		{
			if (MDILLEJKOKH == null)
			{
				MDILLEJKOKH = new JHCFGJPMEPJ();
			}
			GICJJDPCHNE.MergeFrom(FAGMGGJEEDO.GICJJDPCHNE);
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.NGFNEAKACDG != 0)
		{
			NGFNEAKACDG = FAGMGGJEEDO.NGFNEAKACDG;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
	}

	[DebuggerNonUserCode]
	public IIICAHEBKCE Clone()
	{
		return new IIICAHEBKCE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IIICAHEBKCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (!AFMBMPONJAA.Equals(FAGMGGJEEDO.AFMBMPONJAA))
		{
			return false;
		}
		if (!object.Equals(ODOGJLIGNNF, FAGMGGJEEDO.ODOGJLIGNNF))
		{
			return false;
		}
		if (!object.Equals(GICJJDPCHNE, FAGMGGJEEDO.GICJJDPCHNE))
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (NGFNEAKACDG != FAGMGGJEEDO.NGFNEAKACDG)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IIICAHEBKCE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		num ^= AFMBMPONJAA.GetHashCode();
		if (ICKOOCNGEHO != null)
		{
			num ^= ODOGJLIGNNF.GetHashCode();
		}
		if (MDILLEJKOKH != null)
		{
			num ^= GICJJDPCHNE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (NGFNEAKACDG != 0)
		{
			num ^= NGFNEAKACDG.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		num += AFMBMPONJAA.CalculateSize(GOOLPCHPMGN);
		if (ICKOOCNGEHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODOGJLIGNNF);
		}
		if (MDILLEJKOKH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GICJJDPCHNE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (NGFNEAKACDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGFNEAKACDG);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIICAHEBKCE);
	}
}
