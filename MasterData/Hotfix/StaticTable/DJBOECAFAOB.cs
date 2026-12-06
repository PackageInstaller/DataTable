using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DJBOECAFAOB : FNJFJGIKAEC, IMessage<DJBOECAFAOB>, IMessage, IEquatable<DJBOECAFAOB>, IDeepCloneable<DJBOECAFAOB>
{
	private static readonly MessageParser<DJBOECAFAOB> MMNJJHHIGGP = new MessageParser<DJBOECAFAOB>(() => new DJBOECAFAOB());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ADOMIMJPHNE = 2;

	private int FOAMBMDHMOD;

	public const int MFMLEILNDAL = 3;

	private string KNCFMGALKCA = "";

	public const int JJLMDDNPIKG = 4;

	private int IGPBMCCLFOI;

	public const int CKJKPHMKENL = 5;

	private string FINPCMKMKLL = "";

	public const int MGFOHFNNCHJ = 6;

	private int MCHLNJOEJBH;

	public const int OHGEFIOLGHJ = 7;

	private int NKPOIAMHLGD;

	public const int KCOCOAOBFPP = 8;

	private JPKBLHJDOAI NMLEFNLJPPO;

	[DebuggerNonUserCode]
	public static MessageParser<DJBOECAFAOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspVoiceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public int CIABAKDFDMN
	{
		get
		{
			return FOAMBMDHMOD;
		}
		set
		{
			FOAMBMDHMOD = value;
		}
	}

	[DebuggerNonUserCode]
	public string ECKIOIOPFIB
	{
		get
		{
			return KNCFMGALKCA;
		}
		set
		{
			KNCFMGALKCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string DGCFBCBINGI
	{
		get
		{
			return FINPCMKMKLL;
		}
		set
		{
			FINPCMKMKLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AFJABENEOGG
	{
		get
		{
			return MCHLNJOEJBH;
		}
		set
		{
			MCHLNJOEJBH = value;
		}
	}

	[DebuggerNonUserCode]
	public int EMGFEMFJGCG
	{
		get
		{
			return NKPOIAMHLGD;
		}
		set
		{
			NKPOIAMHLGD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ECFPCNOKJIK
	{
		get
		{
			return NMLEFNLJPPO;
		}
		set
		{
			NMLEFNLJPPO = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public int HFEHAIICHFN => CIABAKDFDMN;

	public string DHBLNNFONFM => ECKIOIOPFIB;

	public int MGECHKNIMJO => BHJJHABHLIL;

	public string KIDPEMJHJCE => DGCFBCBINGI;

	public int MGONHBDAHDD => AFJABENEOGG;

	public int ONIPPDBLMNN => EMGFEMFJGCG;

	public JPKBLHJDOAI JMLJDKMIOCP => ECFPCNOKJIK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CIABAKDFDMN);
		}
		if (ECKIOIOPFIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ECKIOIOPFIB);
		}
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BHJJHABHLIL);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DGCFBCBINGI);
		}
		if (AFJABENEOGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(AFJABENEOGG);
		}
		if (EMGFEMFJGCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(EMGFEMFJGCG);
		}
		if (NMLEFNLJPPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ECFPCNOKJIK);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CIABAKDFDMN = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				ECKIOIOPFIB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				BHJJHABHLIL = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				DGCFBCBINGI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				AFJABENEOGG = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				EMGFEMFJGCG = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				if (NMLEFNLJPPO == null)
				{
					NMLEFNLJPPO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NMLEFNLJPPO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DJBOECAFAOB FAGMGGJEEDO)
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
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
		{
			return false;
		}
		if (ECKIOIOPFIB != FAGMGGJEEDO.ECKIOIOPFIB)
		{
			return false;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (DGCFBCBINGI != FAGMGGJEEDO.DGCFBCBINGI)
		{
			return false;
		}
		if (AFJABENEOGG != FAGMGGJEEDO.AFJABENEOGG)
		{
			return false;
		}
		if (EMGFEMFJGCG != FAGMGGJEEDO.EMGFEMFJGCG)
		{
			return false;
		}
		if (!object.Equals(ECFPCNOKJIK, FAGMGGJEEDO.ECFPCNOKJIK))
		{
			return false;
		}
		return true;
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
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		if (ECKIOIOPFIB.Length != 0)
		{
			num ^= ECKIOIOPFIB.GetHashCode();
		}
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (DGCFBCBINGI.Length != 0)
		{
			num ^= DGCFBCBINGI.GetHashCode();
		}
		if (AFJABENEOGG != 0)
		{
			num ^= AFJABENEOGG.GetHashCode();
		}
		if (EMGFEMFJGCG != 0)
		{
			num ^= EMGFEMFJGCG.GetHashCode();
		}
		if (NMLEFNLJPPO != null)
		{
			num ^= ECFPCNOKJIK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DJBOECAFAOB()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIABAKDFDMN);
		}
		if (ECKIOIOPFIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECKIOIOPFIB);
		}
		if (BHJJHABHLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BHJJHABHLIL);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGCFBCBINGI);
		}
		if (AFJABENEOGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AFJABENEOGG);
		}
		if (EMGFEMFJGCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EMGFEMFJGCG);
		}
		if (NMLEFNLJPPO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECFPCNOKJIK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DJBOECAFAOB Clone()
	{
		return new DJBOECAFAOB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJBOECAFAOB);
	}

	[DebuggerNonUserCode]
	public DJBOECAFAOB(DJBOECAFAOB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		KNCFMGALKCA = FAGMGGJEEDO.KNCFMGALKCA;
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		FINPCMKMKLL = FAGMGGJEEDO.FINPCMKMKLL;
		MCHLNJOEJBH = FAGMGGJEEDO.MCHLNJOEJBH;
		NKPOIAMHLGD = FAGMGGJEEDO.NKPOIAMHLGD;
		ECFPCNOKJIK = ((FAGMGGJEEDO.NMLEFNLJPPO != null) ? FAGMGGJEEDO.ECFPCNOKJIK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJBOECAFAOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CIABAKDFDMN != 0)
		{
			CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
		}
		if (FAGMGGJEEDO.ECKIOIOPFIB.Length != 0)
		{
			ECKIOIOPFIB = FAGMGGJEEDO.ECKIOIOPFIB;
		}
		if (FAGMGGJEEDO.BHJJHABHLIL != 0)
		{
			BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
		}
		if (FAGMGGJEEDO.DGCFBCBINGI.Length != 0)
		{
			DGCFBCBINGI = FAGMGGJEEDO.DGCFBCBINGI;
		}
		if (FAGMGGJEEDO.AFJABENEOGG != 0)
		{
			AFJABENEOGG = FAGMGGJEEDO.AFJABENEOGG;
		}
		if (FAGMGGJEEDO.EMGFEMFJGCG != 0)
		{
			EMGFEMFJGCG = FAGMGGJEEDO.EMGFEMFJGCG;
		}
		if (FAGMGGJEEDO.NMLEFNLJPPO != null)
		{
			if (NMLEFNLJPPO == null)
			{
				NMLEFNLJPPO = new JPKBLHJDOAI();
			}
			ECFPCNOKJIK.MergeFrom(FAGMGGJEEDO.ECFPCNOKJIK);
		}
	}
}
