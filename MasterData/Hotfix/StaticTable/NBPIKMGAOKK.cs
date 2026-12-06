using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NBPIKMGAOKK : FNJFJGIKAEC, IMessage<NBPIKMGAOKK>, IMessage, IEquatable<NBPIKMGAOKK>, IDeepCloneable<NBPIKMGAOKK>
{
	private static readonly MessageParser<NBPIKMGAOKK> MMNJJHHIGGP = new MessageParser<NBPIKMGAOKK>(() => new NBPIKMGAOKK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LNPNPDOFDAN = 2;

	private uint ABMDFOFMHMA;

	public const int EOKENGMAFOC = 3;

	private uint HFAMEIBMKMO;

	public const int KBHIGILGFKB = 4;

	private string EGOJFCJMDJC = "";

	public const int EOHEDGBLBHD = 5;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int DDDIBKOKHKK = 6;

	private JPKBLHJDOAI CBEDEOEGADN;

	[DebuggerNonUserCode]
	public static MessageParser<NBPIKMGAOKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialPptReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HIJKKAEFEIB
	{
		get
		{
			return ABMDFOFMHMA;
		}
		set
		{
			ABMDFOFMHMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LEFFCBEKPHF
	{
		get
		{
			return HFAMEIBMKMO;
		}
		set
		{
			HFAMEIBMKMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string EDILFLBBNEL
	{
		get
		{
			return EGOJFCJMDJC;
		}
		set
		{
			EGOJFCJMDJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KJBDFBNCGHO => HIJKKAEFEIB;

	public uint MGHHEKDDALP => LEFFCBEKPHF;

	public string BIDMAGOEJOH => EDILFLBBNEL;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBPIKMGAOKK);
	}

	[DebuggerNonUserCode]
	public NBPIKMGAOKK()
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
			case 16u:
				HIJKKAEFEIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LEFFCBEKPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				EDILFLBBNEL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 50u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBPIKMGAOKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HIJKKAEFEIB != 0)
		{
			HIJKKAEFEIB = FAGMGGJEEDO.HIJKKAEFEIB;
		}
		if (FAGMGGJEEDO.LEFFCBEKPHF != 0)
		{
			LEFFCBEKPHF = FAGMGGJEEDO.LEFFCBEKPHF;
		}
		if (FAGMGGJEEDO.EDILFLBBNEL.Length != 0)
		{
			EDILFLBBNEL = FAGMGGJEEDO.EDILFLBBNEL;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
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
		if (HIJKKAEFEIB != 0)
		{
			num ^= HIJKKAEFEIB.GetHashCode();
		}
		if (LEFFCBEKPHF != 0)
		{
			num ^= LEFFCBEKPHF.GetHashCode();
		}
		if (EDILFLBBNEL.Length != 0)
		{
			num ^= EDILFLBBNEL.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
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
		if (HIJKKAEFEIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJKKAEFEIB);
		}
		if (LEFFCBEKPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEFFCBEKPHF);
		}
		if (EDILFLBBNEL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EDILFLBBNEL);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NBPIKMGAOKK Clone()
	{
		return new NBPIKMGAOKK(this);
	}

	[DebuggerNonUserCode]
	public NBPIKMGAOKK(NBPIKMGAOKK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABMDFOFMHMA = FAGMGGJEEDO.ABMDFOFMHMA;
		HFAMEIBMKMO = FAGMGGJEEDO.HFAMEIBMKMO;
		EGOJFCJMDJC = FAGMGGJEEDO.EGOJFCJMDJC;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(NBPIKMGAOKK FAGMGGJEEDO)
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
		if (HIJKKAEFEIB != FAGMGGJEEDO.HIJKKAEFEIB)
		{
			return false;
		}
		if (LEFFCBEKPHF != FAGMGGJEEDO.LEFFCBEKPHF)
		{
			return false;
		}
		if (EDILFLBBNEL != FAGMGGJEEDO.EDILFLBBNEL)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HIJKKAEFEIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HIJKKAEFEIB);
		}
		if (LEFFCBEKPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LEFFCBEKPHF);
		}
		if (EDILFLBBNEL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EDILFLBBNEL);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
