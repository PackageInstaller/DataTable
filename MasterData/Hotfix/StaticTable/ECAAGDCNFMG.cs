using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECAAGDCNFMG : FNJFJGIKAEC, IMessage<ECAAGDCNFMG>, IMessage, IEquatable<ECAAGDCNFMG>, IDeepCloneable<ECAAGDCNFMG>
{
	private static readonly MessageParser<ECAAGDCNFMG> MMNJJHHIGGP = new MessageParser<ECAAGDCNFMG>(() => new ECAAGDCNFMG());

	public const int IKMAALEJAJO = 1;

	private uint FHNHHMKHFDL;

	public const int PFKCANIBGNM = 2;

	private uint FOFOMGHPCLP;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 4;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int GJCLGOEBCFA = 5;

	private static readonly MapField<uint, uint>.Codec PKOCHHBBMJK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> BMNAMFEOBME = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ECAAGDCNFMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPDLOFANENP
	{
		get
		{
			return FOFOMGHPCLP;
		}
		set
		{
			FOFOMGHPCLP = value;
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
	public MapField<uint, uint> OBEEKBKENCN => BMNAMFEOBME;

	public uint BGDKPFLMGCN => NCJEBBJBGDG;

	public uint HMDIKCIHKDD => OPDLOFANENP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public MapField<uint, uint> BLCHODPPAEG => OBEEKBKENCN;

	[DebuggerNonUserCode]
	public bool Equals(ECAAGDCNFMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (OPDLOFANENP != FAGMGGJEEDO.OPDLOFANENP)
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
		if (!OBEEKBKENCN.Equals(FAGMGGJEEDO.OBEEKBKENCN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECAAGDCNFMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
		{
			NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
		}
		if (FAGMGGJEEDO.OPDLOFANENP != 0)
		{
			OPDLOFANENP = FAGMGGJEEDO.OPDLOFANENP;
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
		BMNAMFEOBME.Add(FAGMGGJEEDO.BMNAMFEOBME);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECAAGDCNFMG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (OPDLOFANENP != 0)
		{
			num ^= OPDLOFANENP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num ^ OBEEKBKENCN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ECAAGDCNFMG Clone()
	{
		return new ECAAGDCNFMG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (OPDLOFANENP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDLOFANENP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		return num + BMNAMFEOBME.CalculateSize(PKOCHHBBMJK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ECAAGDCNFMG(ECAAGDCNFMG FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		FOFOMGHPCLP = FAGMGGJEEDO.FOFOMGHPCLP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		BMNAMFEOBME = FAGMGGJEEDO.BMNAMFEOBME.Clone();
	}

	public override long GetID()
	{
		return NCJEBBJBGDG;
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
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OPDLOFANENP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 42u:
				BMNAMFEOBME.AddEntriesFrom(NJLELAOLJLP, PKOCHHBBMJK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (OPDLOFANENP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPDLOFANENP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		BMNAMFEOBME.WriteTo(PIDKCNDGKEF, PKOCHHBBMJK);
	}

	[DebuggerNonUserCode]
	public ECAAGDCNFMG()
	{
	}
}
