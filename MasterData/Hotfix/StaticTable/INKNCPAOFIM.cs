using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INKNCPAOFIM : FNJFJGIKAEC, IMessage<INKNCPAOFIM>, IMessage, IEquatable<INKNCPAOFIM>, IDeepCloneable<INKNCPAOFIM>
{
	private static readonly MessageParser<INKNCPAOFIM> MMNJJHHIGGP = new MessageParser<INKNCPAOFIM>(() => new INKNCPAOFIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MKMPMDPNBPJ = 2;

	private string DMBKKGHGENC = "";

	public const int JAOCDHIENGI = 3;

	private JPKBLHJDOAI KDMFJFCKDMN;

	public const int MFKLMJOCBCD = 4;

	private JPKBLHJDOAI OPEKJDGDDOB;

	public const int MPGLJCEIJNG = 5;

	private string MDKKCIPOAOA = "";

	public const int GFHKEJHMNLN = 6;

	private string LJJPNILODCJ = "";

	public const int NLAMEBIOEAJ = 7;

	private string EADEAODDJND = "";

	public const int KIMGIBOPKNH = 8;

	private uint IAFEAACLHCK;

	public const int OIANOIGIPGA = 9;

	private static readonly MapField<uint, uint>.Codec MDIOINJHFMM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> LLCGKCPGMAO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<INKNCPAOFIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExThemeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string INHDPABKLCG
	{
		get
		{
			return DMBKKGHGENC;
		}
		set
		{
			DMBKKGHGENC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PDPCNIKKCKL
	{
		get
		{
			return KDMFJFCKDMN;
		}
		set
		{
			KDMFJFCKDMN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NCOOFCCCBOO
	{
		get
		{
			return OPEKJDGDDOB;
		}
		set
		{
			OPEKJDGDDOB = value;
		}
	}

	[DebuggerNonUserCode]
	public string OLBPLGGNIJM
	{
		get
		{
			return MDKKCIPOAOA;
		}
		set
		{
			MDKKCIPOAOA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OHLLIMACAID
	{
		get
		{
			return LJJPNILODCJ;
		}
		set
		{
			LJJPNILODCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FJODJPHEMMI
	{
		get
		{
			return EADEAODDJND;
		}
		set
		{
			EADEAODDJND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NCHHFGFICIE => LLCGKCPGMAO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GOKOPALKJAI => INHDPABKLCG;

	public JPKBLHJDOAI FFDHEHBMLEA => PDPCNIKKCKL;

	public JPKBLHJDOAI IPEJCHFJEIH => NCOOFCCCBOO;

	public string PPNEEBPKPLD => OLBPLGGNIJM;

	public string FHJMPGGIPKE => OHLLIMACAID;

	public string FBJCGEFPPIK => FJODJPHEMMI;

	public uint MGKMNPILIHJ => EKHBJHLEMNL;

	public MapField<uint, uint> IKIPEACMCDA => NCHHFGFICIE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public INKNCPAOFIM Clone()
	{
		return new INKNCPAOFIM(this);
	}

	[DebuggerNonUserCode]
	public INKNCPAOFIM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(INKNCPAOFIM FAGMGGJEEDO)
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
		if (INHDPABKLCG != FAGMGGJEEDO.INHDPABKLCG)
		{
			return false;
		}
		if (!object.Equals(PDPCNIKKCKL, FAGMGGJEEDO.PDPCNIKKCKL))
		{
			return false;
		}
		if (!object.Equals(NCOOFCCCBOO, FAGMGGJEEDO.NCOOFCCCBOO))
		{
			return false;
		}
		if (OLBPLGGNIJM != FAGMGGJEEDO.OLBPLGGNIJM)
		{
			return false;
		}
		if (OHLLIMACAID != FAGMGGJEEDO.OHLLIMACAID)
		{
			return false;
		}
		if (FJODJPHEMMI != FAGMGGJEEDO.FJODJPHEMMI)
		{
			return false;
		}
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
		{
			return false;
		}
		if (!NCHHFGFICIE.Equals(FAGMGGJEEDO.NCHHFGFICIE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INKNCPAOFIM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INKNCPAOFIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.INHDPABKLCG.Length != 0)
		{
			INHDPABKLCG = FAGMGGJEEDO.INHDPABKLCG;
		}
		if (FAGMGGJEEDO.KDMFJFCKDMN != null)
		{
			if (KDMFJFCKDMN == null)
			{
				KDMFJFCKDMN = new JPKBLHJDOAI();
			}
			PDPCNIKKCKL.MergeFrom(FAGMGGJEEDO.PDPCNIKKCKL);
		}
		if (FAGMGGJEEDO.OPEKJDGDDOB != null)
		{
			if (OPEKJDGDDOB == null)
			{
				OPEKJDGDDOB = new JPKBLHJDOAI();
			}
			NCOOFCCCBOO.MergeFrom(FAGMGGJEEDO.NCOOFCCCBOO);
		}
		if (FAGMGGJEEDO.OLBPLGGNIJM.Length != 0)
		{
			OLBPLGGNIJM = FAGMGGJEEDO.OLBPLGGNIJM;
		}
		if (FAGMGGJEEDO.OHLLIMACAID.Length != 0)
		{
			OHLLIMACAID = FAGMGGJEEDO.OHLLIMACAID;
		}
		if (FAGMGGJEEDO.FJODJPHEMMI.Length != 0)
		{
			FJODJPHEMMI = FAGMGGJEEDO.FJODJPHEMMI;
		}
		if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
		{
			EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
		}
		LLCGKCPGMAO.Add(FAGMGGJEEDO.LLCGKCPGMAO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (INHDPABKLCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(INHDPABKLCG);
		}
		if (KDMFJFCKDMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PDPCNIKKCKL);
		}
		if (OPEKJDGDDOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NCOOFCCCBOO);
		}
		if (OLBPLGGNIJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OLBPLGGNIJM);
		}
		if (OHLLIMACAID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OHLLIMACAID);
		}
		if (FJODJPHEMMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(FJODJPHEMMI);
		}
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		LLCGKCPGMAO.WriteTo(PIDKCNDGKEF, MDIOINJHFMM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (INHDPABKLCG.Length != 0)
		{
			num ^= INHDPABKLCG.GetHashCode();
		}
		if (KDMFJFCKDMN != null)
		{
			num ^= PDPCNIKKCKL.GetHashCode();
		}
		if (OPEKJDGDDOB != null)
		{
			num ^= NCOOFCCCBOO.GetHashCode();
		}
		if (OLBPLGGNIJM.Length != 0)
		{
			num ^= OLBPLGGNIJM.GetHashCode();
		}
		if (OHLLIMACAID.Length != 0)
		{
			num ^= OHLLIMACAID.GetHashCode();
		}
		if (FJODJPHEMMI.Length != 0)
		{
			num ^= FJODJPHEMMI.GetHashCode();
		}
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		return num ^ NCHHFGFICIE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public INKNCPAOFIM(INKNCPAOFIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DMBKKGHGENC = FAGMGGJEEDO.DMBKKGHGENC;
		PDPCNIKKCKL = ((FAGMGGJEEDO.KDMFJFCKDMN != null) ? FAGMGGJEEDO.PDPCNIKKCKL.Clone() : null);
		NCOOFCCCBOO = ((FAGMGGJEEDO.OPEKJDGDDOB != null) ? FAGMGGJEEDO.NCOOFCCCBOO.Clone() : null);
		MDKKCIPOAOA = FAGMGGJEEDO.MDKKCIPOAOA;
		LJJPNILODCJ = FAGMGGJEEDO.LJJPNILODCJ;
		EADEAODDJND = FAGMGGJEEDO.EADEAODDJND;
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		LLCGKCPGMAO = FAGMGGJEEDO.LLCGKCPGMAO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (INHDPABKLCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(INHDPABKLCG);
		}
		if (KDMFJFCKDMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PDPCNIKKCKL);
		}
		if (OPEKJDGDDOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NCOOFCCCBOO);
		}
		if (OLBPLGGNIJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OLBPLGGNIJM);
		}
		if (OHLLIMACAID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OHLLIMACAID);
		}
		if (FJODJPHEMMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJODJPHEMMI);
		}
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		return num + LLCGKCPGMAO.CalculateSize(MDIOINJHFMM);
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
				INHDPABKLCG = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (KDMFJFCKDMN == null)
				{
					KDMFJFCKDMN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KDMFJFCKDMN);
				break;
			case 34u:
				if (OPEKJDGDDOB == null)
				{
					OPEKJDGDDOB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OPEKJDGDDOB);
				break;
			case 42u:
				OLBPLGGNIJM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OHLLIMACAID = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				FJODJPHEMMI = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				LLCGKCPGMAO.AddEntriesFrom(NJLELAOLJLP, MDIOINJHFMM);
				break;
			}
		}
	}
}
