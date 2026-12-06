using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDLEHLFJDAA : FNJFJGIKAEC, IMessage<BDLEHLFJDAA>, IMessage, IEquatable<BDLEHLFJDAA>, IDeepCloneable<BDLEHLFJDAA>
{
	private static readonly MessageParser<BDLEHLFJDAA> MMNJJHHIGGP = new MessageParser<BDLEHLFJDAA>(() => new BDLEHLFJDAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int OHDLDDKACKN = 5;

	private static readonly FieldCodec<uint> ABKHCAMOHPO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OHEKKFEFIIN = new RepeatedField<uint>();

	public const int ACJOIOJCNFI = 6;

	private uint OHHNPFCDMGA;

	public const int PJFONPECMPL = 7;

	private string CMMMOIAHKFP = "";

	public const int CGNPHDONEIE = 8;

	private string ABLCAIPCBII = "";

	public const int NAAICDHACFH = 9;

	private string BBOMHFAGDNG = "";

	public const int EGNOKAJBKAK = 10;

	private uint LECJLIPPBEB;

	public const int HFNEDOLDPOE = 11;

	private uint JCJCNHJNLHA;

	public const int GGKFBHKANLA = 12;

	private uint ANIGEPFCIAD;

	public const int KFFMBDJNKKP = 13;

	private uint EACCAJKCJAG;

	public const int MJBPDGNDJGN = 14;

	private uint HEGLOHLJPIK;

	public const int CLGKFBJKMIL = 15;

	private uint IPMLEKIEDNC;

	public const int EKKILMLPIGO = 16;

	private uint ENAKOCKAELG;

	[DebuggerNonUserCode]
	public static MessageParser<BDLEHLFJDAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MBEDLJGCBED
	{
		get
		{
			return CMMMOIAHKFP;
		}
		set
		{
			CMMMOIAHKFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HIEOOFNPHJJ
	{
		get
		{
			return ABLCAIPCBII;
		}
		set
		{
			ABLCAIPCBII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OOBNBGGAELE
	{
		get
		{
			return BBOMHFAGDNG;
		}
		set
		{
			BBOMHFAGDNG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NIHDLBLFKJJ
	{
		get
		{
			return LECJLIPPBEB;
		}
		set
		{
			LECJLIPPBEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLHCKGPGMHL
	{
		get
		{
			return IPMLEKIEDNC;
		}
		set
		{
			IPMLEKIEDNC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKENDDLOJAL
	{
		get
		{
			return ENAKOCKAELG;
		}
		set
		{
			ENAKOCKAELG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> PLDNADKNAIA => KMJFHKHIHJC;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public string CLAGLPLMDJD => MBEDLJGCBED;

	public string KIDBNGFCIPG => HIEOOFNPHJJ;

	public string LKNGEHDBLJB => OOBNBGGAELE;

	public uint LNEDAIBACKJ => NIHDLBLFKJJ;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint DJDIEELCCBG => CEHCLFNIAGB;

	public uint IHDHNGABEDC => BLHCKGPGMHL;

	public uint LIOGPAIGCND => OKENDDLOJAL;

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
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= OHEKKFEFIIN.GetHashCode();
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (MBEDLJGCBED.Length != 0)
		{
			num ^= MBEDLJGCBED.GetHashCode();
		}
		if (HIEOOFNPHJJ.Length != 0)
		{
			num ^= HIEOOFNPHJJ.GetHashCode();
		}
		if (OOBNBGGAELE.Length != 0)
		{
			num ^= OOBNBGGAELE.GetHashCode();
		}
		if (NIHDLBLFKJJ != 0)
		{
			num ^= NIHDLBLFKJJ.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (CEHCLFNIAGB != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (BLHCKGPGMHL != 0)
		{
			num ^= BLHCKGPGMHL.GetHashCode();
		}
		if (OKENDDLOJAL != 0)
		{
			num ^= OKENDDLOJAL.GetHashCode();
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
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (MBEDLJGCBED.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBEDLJGCBED);
		}
		if (HIEOOFNPHJJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HIEOOFNPHJJ);
		}
		if (OOBNBGGAELE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOBNBGGAELE);
		}
		if (NIHDLBLFKJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIHDLBLFKJJ);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (CEHCLFNIAGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEHCLFNIAGB);
		}
		if (BLHCKGPGMHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLHCKGPGMHL);
		}
		if (OKENDDLOJAL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OKENDDLOJAL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDLEHLFJDAA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
		if (FAGMGGJEEDO.JINKPHMFNAN != 0)
		{
			JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
		}
		if (FAGMGGJEEDO.MBEDLJGCBED.Length != 0)
		{
			MBEDLJGCBED = FAGMGGJEEDO.MBEDLJGCBED;
		}
		if (FAGMGGJEEDO.HIEOOFNPHJJ.Length != 0)
		{
			HIEOOFNPHJJ = FAGMGGJEEDO.HIEOOFNPHJJ;
		}
		if (FAGMGGJEEDO.OOBNBGGAELE.Length != 0)
		{
			OOBNBGGAELE = FAGMGGJEEDO.OOBNBGGAELE;
		}
		if (FAGMGGJEEDO.NIHDLBLFKJJ != 0)
		{
			NIHDLBLFKJJ = FAGMGGJEEDO.NIHDLBLFKJJ;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.CEHCLFNIAGB != 0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
		if (FAGMGGJEEDO.BLHCKGPGMHL != 0)
		{
			BLHCKGPGMHL = FAGMGGJEEDO.BLHCKGPGMHL;
		}
		if (FAGMGGJEEDO.OKENDDLOJAL != 0)
		{
			OKENDDLOJAL = FAGMGGJEEDO.OKENDDLOJAL;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 48u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				MBEDLJGCBED = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				HIEOOFNPHJJ = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				OOBNBGGAELE = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				NIHDLBLFKJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				BLHCKGPGMHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				OKENDDLOJAL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BDLEHLFJDAA(BDLEHLFJDAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		CMMMOIAHKFP = FAGMGGJEEDO.CMMMOIAHKFP;
		ABLCAIPCBII = FAGMGGJEEDO.ABLCAIPCBII;
		BBOMHFAGDNG = FAGMGGJEEDO.BBOMHFAGDNG;
		LECJLIPPBEB = FAGMGGJEEDO.LECJLIPPBEB;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		IPMLEKIEDNC = FAGMGGJEEDO.IPMLEKIEDNC;
		ENAKOCKAELG = FAGMGGJEEDO.ENAKOCKAELG;
	}

	[DebuggerNonUserCode]
	public BDLEHLFJDAA Clone()
	{
		return new BDLEHLFJDAA(this);
	}

	[DebuggerNonUserCode]
	public BDLEHLFJDAA()
	{
	}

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
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (MBEDLJGCBED.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MBEDLJGCBED);
		}
		if (HIEOOFNPHJJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HIEOOFNPHJJ);
		}
		if (OOBNBGGAELE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OOBNBGGAELE);
		}
		if (NIHDLBLFKJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(NIHDLBLFKJJ);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (CEHCLFNIAGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CEHCLFNIAGB);
		}
		if (BLHCKGPGMHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(BLHCKGPGMHL);
		}
		if (OKENDDLOJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(OKENDDLOJAL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BDLEHLFJDAA FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (MBEDLJGCBED != FAGMGGJEEDO.MBEDLJGCBED)
		{
			return false;
		}
		if (HIEOOFNPHJJ != FAGMGGJEEDO.HIEOOFNPHJJ)
		{
			return false;
		}
		if (OOBNBGGAELE != FAGMGGJEEDO.OOBNBGGAELE)
		{
			return false;
		}
		if (NIHDLBLFKJJ != FAGMGGJEEDO.NIHDLBLFKJJ)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (BLHCKGPGMHL != FAGMGGJEEDO.BLHCKGPGMHL)
		{
			return false;
		}
		if (OKENDDLOJAL != FAGMGGJEEDO.OKENDDLOJAL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDLEHLFJDAA);
	}
}
