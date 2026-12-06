using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HABJNDEDFKO : FNJFJGIKAEC, IMessage<HABJNDEDFKO>, IMessage, IEquatable<HABJNDEDFKO>, IDeepCloneable<HABJNDEDFKO>
{
	private static readonly MessageParser<HABJNDEDFKO> MMNJJHHIGGP = new MessageParser<HABJNDEDFKO>(() => new HABJNDEDFKO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int NGPAJKKGMKN = 4;

	private uint PAAAFDCHCJJ;

	public const int BKJENNJDMGE = 5;

	private uint INFKIHNDNEH;

	public const int CCBNAFCODNB = 6;

	private uint EAGHOAJIIFB;

	public const int PGPJGKNGCPH = 7;

	private uint CEDNBBAGNKF;

	public const int LIJPCCEBKOM = 8;

	private uint FNALDIDKLLB;

	public const int JGOJGHDCAHK = 9;

	private uint GMEBOLJCNFI;

	[DebuggerNonUserCode]
	public static MessageParser<HABJNDEDFKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABCDILNIIID
	{
		get
		{
			return INFKIHNDNEH;
		}
		set
		{
			INFKIHNDNEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKJCHNFBBJH
	{
		get
		{
			return CEDNBBAGNKF;
		}
		set
		{
			CEDNBBAGNKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGBMPGMDOHP
	{
		get
		{
			return FNALDIDKLLB;
		}
		set
		{
			FNALDIDKLLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLGJFIAHCGJ
	{
		get
		{
			return GMEBOLJCNFI;
		}
		set
		{
			GMEBOLJCNFI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint KGGMGNODPBD => FKFPPADFNOP;

	public uint ENDBPGBOKFL => ABCDILNIIID;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint LAKPLEBJDHM => HKJCHNFBBJH;

	public uint MMKGAHDNNPP => KGBMPGMDOHP;

	public uint MELEPGJIGHO => PLGJFIAHCGJ;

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
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		if (ABCDILNIIID != 0)
		{
			num ^= ABCDILNIIID.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (HKJCHNFBBJH != 0)
		{
			num ^= HKJCHNFBBJH.GetHashCode();
		}
		if (KGBMPGMDOHP != 0)
		{
			num ^= KGBMPGMDOHP.GetHashCode();
		}
		if (PLGJFIAHCGJ != 0)
		{
			num ^= PLGJFIAHCGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HABJNDEDFKO(HABJNDEDFKO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		INFKIHNDNEH = FAGMGGJEEDO.INFKIHNDNEH;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		CEDNBBAGNKF = FAGMGGJEEDO.CEDNBBAGNKF;
		FNALDIDKLLB = FAGMGGJEEDO.FNALDIDKLLB;
		GMEBOLJCNFI = FAGMGGJEEDO.GMEBOLJCNFI;
	}

	[DebuggerNonUserCode]
	public HABJNDEDFKO Clone()
	{
		return new HABJNDEDFKO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HABJNDEDFKO FAGMGGJEEDO)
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
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
		{
			return false;
		}
		if (ABCDILNIIID != FAGMGGJEEDO.ABCDILNIIID)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (HKJCHNFBBJH != FAGMGGJEEDO.HKJCHNFBBJH)
		{
			return false;
		}
		if (KGBMPGMDOHP != FAGMGGJEEDO.KGBMPGMDOHP)
		{
			return false;
		}
		if (PLGJFIAHCGJ != FAGMGGJEEDO.PLGJFIAHCGJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HABJNDEDFKO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HABJNDEDFKO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.FKFPPADFNOP != 0)
		{
			FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
		}
		if (FAGMGGJEEDO.ABCDILNIIID != 0)
		{
			ABCDILNIIID = FAGMGGJEEDO.ABCDILNIIID;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.HKJCHNFBBJH != 0)
		{
			HKJCHNFBBJH = FAGMGGJEEDO.HKJCHNFBBJH;
		}
		if (FAGMGGJEEDO.KGBMPGMDOHP != 0)
		{
			KGBMPGMDOHP = FAGMGGJEEDO.KGBMPGMDOHP;
		}
		if (FAGMGGJEEDO.PLGJFIAHCGJ != 0)
		{
			PLGJFIAHCGJ = FAGMGGJEEDO.PLGJFIAHCGJ;
		}
	}

	[DebuggerNonUserCode]
	public HABJNDEDFKO()
	{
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
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ABCDILNIIID = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HKJCHNFBBJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KGBMPGMDOHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PLGJFIAHCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (FKFPPADFNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		if (ABCDILNIIID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABCDILNIIID);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (HKJCHNFBBJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKJCHNFBBJH);
		}
		if (KGBMPGMDOHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGBMPGMDOHP);
		}
		if (PLGJFIAHCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLGJFIAHCGJ);
		}
		return num;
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
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		if (ABCDILNIIID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ABCDILNIIID);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (HKJCHNFBBJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HKJCHNFBBJH);
		}
		if (KGBMPGMDOHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KGBMPGMDOHP);
		}
		if (PLGJFIAHCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PLGJFIAHCGJ);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
