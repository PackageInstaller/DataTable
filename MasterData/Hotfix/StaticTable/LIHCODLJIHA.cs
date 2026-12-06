using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIHCODLJIHA : FNJFJGIKAEC, IMessage<LIHCODLJIHA>, IMessage, IEquatable<LIHCODLJIHA>, IDeepCloneable<LIHCODLJIHA>
{
	private static readonly MessageParser<LIHCODLJIHA> MMNJJHHIGGP = new MessageParser<LIHCODLJIHA>(() => new LIHCODLJIHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int PMJOFAPPEOB = 3;

	private uint NDIGMJLCMKB;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int HFOEIADPFPG = 5;

	private string DBNFABEGFGN = "";

	public const int OICLHIDIKFN = 6;

	private string FICLKIMKOML = "";

	public const int EOHEDGBLBHD = 7;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int LOIKNKPJAOG = 8;

	private string ABHPEBNHPBM = "";

	public const int MJKOOOBKBDP = 9;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<LIHCODLJIHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossDpsScoreRewardsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGPHPDPKBGL
	{
		get
		{
			return NDIGMJLCMKB;
		}
		set
		{
			NDIGMJLCMKB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HPEPFDFBGLK
	{
		get
		{
			return FICLKIMKOML;
		}
		set
		{
			FICLKIMKOML = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string DLAFENEMMBH
	{
		get
		{
			return ABHPEBNHPBM;
		}
		set
		{
			ABHPEBNHPBM = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint ELFHGHBOKBE => EGPHPDPKBGL;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public string CFIICNKCDFJ => HPEPFDFBGLK;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public string OLINKMKKBIH => DLAFENEMMBH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public LIHCODLJIHA(LIHCODLJIHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NDIGMJLCMKB = FAGMGGJEEDO.NDIGMJLCMKB;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		FICLKIMKOML = FAGMGGJEEDO.FICLKIMKOML;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		ABHPEBNHPBM = FAGMGGJEEDO.ABHPEBNHPBM;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public LIHCODLJIHA Clone()
	{
		return new LIHCODLJIHA(this);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EGPHPDPKBGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 42u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				HPEPFDFBGLK = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 66u:
				DLAFENEMMBH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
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
	public bool Equals(LIHCODLJIHA FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (EGPHPDPKBGL != FAGMGGJEEDO.EGPHPDPKBGL)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (HPEPFDFBGLK != FAGMGGJEEDO.HPEPFDFBGLK)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (DLAFENEMMBH != FAGMGGJEEDO.DLAFENEMMBH)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIHCODLJIHA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LIHCODLJIHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.EGPHPDPKBGL != 0)
		{
			EGPHPDPKBGL = FAGMGGJEEDO.EGPHPDPKBGL;
		}
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		if (FAGMGGJEEDO.HPEPFDFBGLK.Length != 0)
		{
			HPEPFDFBGLK = FAGMGGJEEDO.HPEPFDFBGLK;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.DLAFENEMMBH.Length != 0)
		{
			DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (EGPHPDPKBGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGPHPDPKBGL);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (HPEPFDFBGLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HPEPFDFBGLK);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (DLAFENEMMBH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLAFENEMMBH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LIHCODLJIHA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (EGPHPDPKBGL != 0)
		{
			num ^= EGPHPDPKBGL.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (HPEPFDFBGLK.Length != 0)
		{
			num ^= HPEPFDFBGLK.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (DLAFENEMMBH.Length != 0)
		{
			num ^= DLAFENEMMBH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (EGPHPDPKBGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EGPHPDPKBGL);
		}
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (HPEPFDFBGLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HPEPFDFBGLK);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (DLAFENEMMBH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DLAFENEMMBH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
	}
}
