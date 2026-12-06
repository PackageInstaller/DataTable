using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBODIIGNLIF : FNJFJGIKAEC, IMessage<GBODIIGNLIF>, IMessage, IEquatable<GBODIIGNLIF>, IDeepCloneable<GBODIIGNLIF>
{
	private static readonly MessageParser<GBODIIGNLIF> MMNJJHHIGGP = new MessageParser<GBODIIGNLIF>(() => new GBODIIGNLIF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int JCNLKOMMJIL = 3;

	private JPKBLHJDOAI PJEKBOPKADI;

	public const int HMCENDHEBFN = 4;

	private string FEHKNDOEOBC = "";

	public const int CKKJNFPOIEF = 5;

	private string DEMNKNDBLGH = "";

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int LFIBBHBAAKN = 7;

	private string MCMDAMPELKO = "";

	public const int DMOFCIEGJMJ = 8;

	private uint JIMKFPAPJNE;

	public const int EJMIGNNKDDL = 9;

	private JPKBLHJDOAI BEJOKNHEFLC;

	public const int ILODPIGIPJP = 10;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int JNGHIIEFIJK = 11;

	private uint PMDGHKGJEJN;

	public const int ECKECIBJHCI = 12;

	private long BJDMHGMOCKL;

	public const int BCCEFLIDMHI = 13;

	private JPKBLHJDOAI JKAOKDGPFGH;

	public const int HFNEDOLDPOE = 14;

	private uint JCJCNHJNLHA;

	[DebuggerNonUserCode]
	public static MessageParser<GBODIIGNLIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryParagraphReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IFMOHDAGFMB
	{
		get
		{
			return PJEKBOPKADI;
		}
		set
		{
			PJEKBOPKADI = value;
		}
	}

	[DebuggerNonUserCode]
	public string JEEHHEAGIMJ
	{
		get
		{
			return FEHKNDOEOBC;
		}
		set
		{
			FEHKNDOEOBC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public string FFAKCOKLPIH
	{
		get
		{
			return MCMDAMPELKO;
		}
		set
		{
			MCMDAMPELKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CIHOBLAFLGL
	{
		get
		{
			return JIMKFPAPJNE;
		}
		set
		{
			JIMKFPAPJNE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NNPMCMMBNHG
	{
		get
		{
			return BEJOKNHEFLC;
		}
		set
		{
			BEJOKNHEFLC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKMCLPFKCEP
	{
		get
		{
			return PMDGHKGJEJN;
		}
		set
		{
			PMDGHKGJEJN = value;
		}
	}

	[DebuggerNonUserCode]
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PEJFOPDPKOK
	{
		get
		{
			return JKAOKDGPFGH;
		}
		set
		{
			JKAOKDGPFGH = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI NACIJHEKJAI => IFMOHDAGFMB;

	public string AJEDMHAAOKH => JEEHHEAGIMJ;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public string MNEOJAHEEJA => FFAKCOKLPIH;

	public uint JCECOLIPJCB => CIHOBLAFLGL;

	public JPKBLHJDOAI BDJMOJPFCLI => NNPMCMMBNHG;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public uint PAENOOMJPAJ => LKMCLPFKCEP;

	public long LMPKNNDBFFF => FJGEBJEBPJG;

	public JPKBLHJDOAI AJDAIIDPHDE => PEJFOPDPKOK;

	public uint NLNIODAMACF => BJHCINKIEBB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PJEKBOPKADI != null)
		{
			num ^= IFMOHDAGFMB.GetHashCode();
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			num ^= JEEHHEAGIMJ.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (FFAKCOKLPIH.Length != 0)
		{
			num ^= FFAKCOKLPIH.GetHashCode();
		}
		if (CIHOBLAFLGL != 0)
		{
			num ^= CIHOBLAFLGL.GetHashCode();
		}
		if (BEJOKNHEFLC != null)
		{
			num ^= NNPMCMMBNHG.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		if (LKMCLPFKCEP != 0)
		{
			num ^= LKMCLPFKCEP.GetHashCode();
		}
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (JKAOKDGPFGH != null)
		{
			num ^= PEJFOPDPKOK.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GBODIIGNLIF(GBODIIGNLIF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IFMOHDAGFMB = ((FAGMGGJEEDO.PJEKBOPKADI != null) ? FAGMGGJEEDO.IFMOHDAGFMB.Clone() : null);
		FEHKNDOEOBC = FAGMGGJEEDO.FEHKNDOEOBC;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		MCMDAMPELKO = FAGMGGJEEDO.MCMDAMPELKO;
		JIMKFPAPJNE = FAGMGGJEEDO.JIMKFPAPJNE;
		NNPMCMMBNHG = ((FAGMGGJEEDO.BEJOKNHEFLC != null) ? FAGMGGJEEDO.NNPMCMMBNHG.Clone() : null);
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		PMDGHKGJEJN = FAGMGGJEEDO.PMDGHKGJEJN;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		PEJFOPDPKOK = ((FAGMGGJEEDO.JKAOKDGPFGH != null) ? FAGMGGJEEDO.PEJFOPDPKOK.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
	}

	[DebuggerNonUserCode]
	public GBODIIGNLIF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GBODIIGNLIF FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(IFMOHDAGFMB, FAGMGGJEEDO.IFMOHDAGFMB))
		{
			return false;
		}
		if (JEEHHEAGIMJ != FAGMGGJEEDO.JEEHHEAGIMJ)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (FFAKCOKLPIH != FAGMGGJEEDO.FFAKCOKLPIH)
		{
			return false;
		}
		if (CIHOBLAFLGL != FAGMGGJEEDO.CIHOBLAFLGL)
		{
			return false;
		}
		if (!object.Equals(NNPMCMMBNHG, FAGMGGJEEDO.NNPMCMMBNHG))
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (LKMCLPFKCEP != FAGMGGJEEDO.LKMCLPFKCEP)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (!object.Equals(PEJFOPDPKOK, FAGMGGJEEDO.PEJFOPDPKOK))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GBODIIGNLIF Clone()
	{
		return new GBODIIGNLIF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PJEKBOPKADI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IFMOHDAGFMB);
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JEEHHEAGIMJ);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (FFAKCOKLPIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(FFAKCOKLPIH);
		}
		if (CIHOBLAFLGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIHOBLAFLGL);
		}
		if (BEJOKNHEFLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NNPMCMMBNHG);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		if (LKMCLPFKCEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LKMCLPFKCEP);
		}
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
		if (JKAOKDGPFGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(PEJFOPDPKOK);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PJEKBOPKADI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFMOHDAGFMB);
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JEEHHEAGIMJ);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (FFAKCOKLPIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FFAKCOKLPIH);
		}
		if (CIHOBLAFLGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIHOBLAFLGL);
		}
		if (BEJOKNHEFLC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNPMCMMBNHG);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		if (LKMCLPFKCEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKMCLPFKCEP);
		}
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		if (JKAOKDGPFGH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEJFOPDPKOK);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBODIIGNLIF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBODIIGNLIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PJEKBOPKADI != null)
		{
			if (PJEKBOPKADI == null)
			{
				PJEKBOPKADI = new JPKBLHJDOAI();
			}
			IFMOHDAGFMB.MergeFrom(FAGMGGJEEDO.IFMOHDAGFMB);
		}
		if (FAGMGGJEEDO.JEEHHEAGIMJ.Length != 0)
		{
			JEEHHEAGIMJ = FAGMGGJEEDO.JEEHHEAGIMJ;
		}
		if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.FFAKCOKLPIH.Length != 0)
		{
			FFAKCOKLPIH = FAGMGGJEEDO.FFAKCOKLPIH;
		}
		if (FAGMGGJEEDO.CIHOBLAFLGL != 0)
		{
			CIHOBLAFLGL = FAGMGGJEEDO.CIHOBLAFLGL;
		}
		if (FAGMGGJEEDO.BEJOKNHEFLC != null)
		{
			if (BEJOKNHEFLC == null)
			{
				BEJOKNHEFLC = new JPKBLHJDOAI();
			}
			NNPMCMMBNHG.MergeFrom(FAGMGGJEEDO.NNPMCMMBNHG);
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		if (FAGMGGJEEDO.LKMCLPFKCEP != 0)
		{
			LKMCLPFKCEP = FAGMGGJEEDO.LKMCLPFKCEP;
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.JKAOKDGPFGH != null)
		{
			if (JKAOKDGPFGH == null)
			{
				JKAOKDGPFGH = new JPKBLHJDOAI();
			}
			PEJFOPDPKOK.MergeFrom(FAGMGGJEEDO.PEJFOPDPKOK);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (PJEKBOPKADI == null)
				{
					PJEKBOPKADI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PJEKBOPKADI);
				break;
			case 34u:
				JEEHHEAGIMJ = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 58u:
				FFAKCOKLPIH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				CIHOBLAFLGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (BEJOKNHEFLC == null)
				{
					BEJOKNHEFLC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BEJOKNHEFLC);
				break;
			case 82u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 88u:
				LKMCLPFKCEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			case 106u:
				if (JKAOKDGPFGH == null)
				{
					JKAOKDGPFGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JKAOKDGPFGH);
				break;
			case 112u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
