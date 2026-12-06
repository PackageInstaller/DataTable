using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ABNFDMELCNN : FNJFJGIKAEC, IMessage<ABNFDMELCNN>, IMessage, IEquatable<ABNFDMELCNN>, IDeepCloneable<ABNFDMELCNN>
{
	private static readonly MessageParser<ABNFDMELCNN> MMNJJHHIGGP = new MessageParser<ABNFDMELCNN>(() => new ABNFDMELCNN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CEBGCPMCDCB = 2;

	private int MJCHEEOAKNJ;

	public const int JOHOHEEOJJP = 3;

	private int BIBCIBOLGFJ;

	public const int BBDJNPHHDCG = 4;

	private int MKNOIKKBPLN;

	public const int DKCONGOEGFK = 5;

	private int GFGPANFFPPH;

	public const int DHFIELPFNCI = 6;

	private static readonly MapField<uint, uint>.Codec JIMPCLIJJPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> BDEPAEDGEGO = new MapField<uint, uint>();

	public const int BHGKKDFFDPE = 7;

	private int IIBAGOKDKGA;

	public const int HDIFAOOLBFO = 8;

	private int GEHGNGJJBIH;

	public const int KNGJHICELPN = 9;

	private int PHFANGALBEP;

	public const int AKAODNCIIIA = 10;

	private int PAOPOFAJCAP;

	[DebuggerNonUserCode]
	public static MessageParser<ABNFDMELCNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSlgRefreshReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IPAJJIBLMEB
	{
		get
		{
			return MJCHEEOAKNJ;
		}
		set
		{
			MJCHEEOAKNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MCLFJKJHPBE
	{
		get
		{
			return BIBCIBOLGFJ;
		}
		set
		{
			BIBCIBOLGFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JOIHLGMINBH
	{
		get
		{
			return MKNOIKKBPLN;
		}
		set
		{
			MKNOIKKBPLN = value;
		}
	}

	[DebuggerNonUserCode]
	public int EOOIAAJDIFK
	{
		get
		{
			return GFGPANFFPPH;
		}
		set
		{
			GFGPANFFPPH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DHBLNIGEOCI => BDEPAEDGEGO;

	[DebuggerNonUserCode]
	public int LLOJIMGKAPM
	{
		get
		{
			return IIBAGOKDKGA;
		}
		set
		{
			IIBAGOKDKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public int DMMAEDFFNAA
	{
		get
		{
			return GEHGNGJJBIH;
		}
		set
		{
			GEHGNGJJBIH = value;
		}
	}

	[DebuggerNonUserCode]
	public int OILEKEINBBI
	{
		get
		{
			return PHFANGALBEP;
		}
		set
		{
			PHFANGALBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public int JBPIBBFLJDE
	{
		get
		{
			return PAOPOFAJCAP;
		}
		set
		{
			PAOPOFAJCAP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int JLEBMGOCKNK => IPAJJIBLMEB;

	public int HEPEJLCBMAF => MCLFJKJHPBE;

	public int JADLANAINDH => JOIHLGMINBH;

	public int KAACBCNIFFE => EOOIAAJDIFK;

	public MapField<uint, uint> KDKGKJFHDAB => DHBLNIGEOCI;

	public int KEOIHMEEOLA => LLOJIMGKAPM;

	public int BLNCGLGPAFC => DMMAEDFFNAA;

	public int GLGHNNPPELG => OILEKEINBBI;

	public int PAHLFBNDBOP => JBPIBBFLJDE;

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
			case 16u:
				IPAJJIBLMEB = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MCLFJKJHPBE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JOIHLGMINBH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EOOIAAJDIFK = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				BDEPAEDGEGO.AddEntriesFrom(NJLELAOLJLP, JIMPCLIJJPJ);
				break;
			case 56u:
				LLOJIMGKAPM = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				DMMAEDFFNAA = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				OILEKEINBBI = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				JBPIBBFLJDE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ABNFDMELCNN()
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
		if (IPAJJIBLMEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IPAJJIBLMEB);
		}
		if (MCLFJKJHPBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MCLFJKJHPBE);
		}
		if (JOIHLGMINBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JOIHLGMINBH);
		}
		if (EOOIAAJDIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EOOIAAJDIFK);
		}
		BDEPAEDGEGO.WriteTo(PIDKCNDGKEF, JIMPCLIJJPJ);
		if (LLOJIMGKAPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(LLOJIMGKAPM);
		}
		if (DMMAEDFFNAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(DMMAEDFFNAA);
		}
		if (OILEKEINBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(OILEKEINBBI);
		}
		if (JBPIBBFLJDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(JBPIBBFLJDE);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IPAJJIBLMEB != 0)
		{
			num ^= IPAJJIBLMEB.GetHashCode();
		}
		if (MCLFJKJHPBE != 0)
		{
			num ^= MCLFJKJHPBE.GetHashCode();
		}
		if (JOIHLGMINBH != 0)
		{
			num ^= JOIHLGMINBH.GetHashCode();
		}
		if (EOOIAAJDIFK != 0)
		{
			num ^= EOOIAAJDIFK.GetHashCode();
		}
		num ^= DHBLNIGEOCI.GetHashCode();
		if (LLOJIMGKAPM != 0)
		{
			num ^= LLOJIMGKAPM.GetHashCode();
		}
		if (DMMAEDFFNAA != 0)
		{
			num ^= DMMAEDFFNAA.GetHashCode();
		}
		if (OILEKEINBBI != 0)
		{
			num ^= OILEKEINBBI.GetHashCode();
		}
		if (JBPIBBFLJDE != 0)
		{
			num ^= JBPIBBFLJDE.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABNFDMELCNN);
	}

	[DebuggerNonUserCode]
	public ABNFDMELCNN(ABNFDMELCNN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJCHEEOAKNJ = FAGMGGJEEDO.MJCHEEOAKNJ;
		BIBCIBOLGFJ = FAGMGGJEEDO.BIBCIBOLGFJ;
		MKNOIKKBPLN = FAGMGGJEEDO.MKNOIKKBPLN;
		GFGPANFFPPH = FAGMGGJEEDO.GFGPANFFPPH;
		BDEPAEDGEGO = FAGMGGJEEDO.BDEPAEDGEGO.Clone();
		IIBAGOKDKGA = FAGMGGJEEDO.IIBAGOKDKGA;
		GEHGNGJJBIH = FAGMGGJEEDO.GEHGNGJJBIH;
		PHFANGALBEP = FAGMGGJEEDO.PHFANGALBEP;
		PAOPOFAJCAP = FAGMGGJEEDO.PAOPOFAJCAP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABNFDMELCNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IPAJJIBLMEB != 0)
			{
				IPAJJIBLMEB = FAGMGGJEEDO.IPAJJIBLMEB;
			}
			if (FAGMGGJEEDO.MCLFJKJHPBE != 0)
			{
				MCLFJKJHPBE = FAGMGGJEEDO.MCLFJKJHPBE;
			}
			if (FAGMGGJEEDO.JOIHLGMINBH != 0)
			{
				JOIHLGMINBH = FAGMGGJEEDO.JOIHLGMINBH;
			}
			if (FAGMGGJEEDO.EOOIAAJDIFK != 0)
			{
				EOOIAAJDIFK = FAGMGGJEEDO.EOOIAAJDIFK;
			}
			BDEPAEDGEGO.Add(FAGMGGJEEDO.BDEPAEDGEGO);
			if (FAGMGGJEEDO.LLOJIMGKAPM != 0)
			{
				LLOJIMGKAPM = FAGMGGJEEDO.LLOJIMGKAPM;
			}
			if (FAGMGGJEEDO.DMMAEDFFNAA != 0)
			{
				DMMAEDFFNAA = FAGMGGJEEDO.DMMAEDFFNAA;
			}
			if (FAGMGGJEEDO.OILEKEINBBI != 0)
			{
				OILEKEINBBI = FAGMGGJEEDO.OILEKEINBBI;
			}
			if (FAGMGGJEEDO.JBPIBBFLJDE != 0)
			{
				JBPIBBFLJDE = FAGMGGJEEDO.JBPIBBFLJDE;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IPAJJIBLMEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IPAJJIBLMEB);
		}
		if (MCLFJKJHPBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCLFJKJHPBE);
		}
		if (JOIHLGMINBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JOIHLGMINBH);
		}
		if (EOOIAAJDIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EOOIAAJDIFK);
		}
		num += BDEPAEDGEGO.CalculateSize(JIMPCLIJJPJ);
		if (LLOJIMGKAPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LLOJIMGKAPM);
		}
		if (DMMAEDFFNAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DMMAEDFFNAA);
		}
		if (OILEKEINBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OILEKEINBBI);
		}
		if (JBPIBBFLJDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBPIBBFLJDE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ABNFDMELCNN Clone()
	{
		return new ABNFDMELCNN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ABNFDMELCNN FAGMGGJEEDO)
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
		if (IPAJJIBLMEB != FAGMGGJEEDO.IPAJJIBLMEB)
		{
			return false;
		}
		if (MCLFJKJHPBE != FAGMGGJEEDO.MCLFJKJHPBE)
		{
			return false;
		}
		if (JOIHLGMINBH != FAGMGGJEEDO.JOIHLGMINBH)
		{
			return false;
		}
		if (EOOIAAJDIFK != FAGMGGJEEDO.EOOIAAJDIFK)
		{
			return false;
		}
		if (!DHBLNIGEOCI.Equals(FAGMGGJEEDO.DHBLNIGEOCI))
		{
			return false;
		}
		if (LLOJIMGKAPM != FAGMGGJEEDO.LLOJIMGKAPM)
		{
			return false;
		}
		if (DMMAEDFFNAA != FAGMGGJEEDO.DMMAEDFFNAA)
		{
			return false;
		}
		if (OILEKEINBBI != FAGMGGJEEDO.OILEKEINBBI)
		{
			return false;
		}
		if (JBPIBBFLJDE != FAGMGGJEEDO.JBPIBBFLJDE)
		{
			return false;
		}
		return true;
	}
}
