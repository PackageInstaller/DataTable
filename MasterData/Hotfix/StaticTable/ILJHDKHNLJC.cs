using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILJHDKHNLJC : FNJFJGIKAEC, IMessage<ILJHDKHNLJC>, IMessage, IEquatable<ILJHDKHNLJC>, IDeepCloneable<ILJHDKHNLJC>
{
	private static readonly MessageParser<ILJHDKHNLJC> MMNJJHHIGGP = new MessageParser<ILJHDKHNLJC>(() => new ILJHDKHNLJC());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int NJNLDFKDDDL = 4;

	private static readonly FieldCodec<uint> CNEBMKGOFKK = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CCBAMMMBLCP = new RepeatedField<uint>();

	public const int LECEJLHBCHD = 5;

	private static readonly FieldCodec<uint> EBHODFCOIHD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OCNACFMCCIF = new RepeatedField<uint>();

	public const int GHJELFPJBPP = 6;

	private static readonly FieldCodec<uint> JEKENMCEJHI = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BOMFDFJOLKD = new RepeatedField<uint>();

	public const int NOMHJDNGEHE = 7;

	private static readonly FieldCodec<uint> BLPCPDDOMBI = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> NFPMFGAHDHB = new RepeatedField<uint>();

	public const int FNJADAHKPMH = 8;

	private static readonly FieldCodec<uint> NMLOAIMFJGA = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ICCNJADPCNC = new RepeatedField<uint>();

	public const int MAPKMMIKJBB = 9;

	private bool EGIKDHJPDMN;

	public const int JFIAOICHEHN = 10;

	private uint CDHABBCDONO;

	[DebuggerNonUserCode]
	public static MessageParser<ILJHDKHNLJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemySpawnGroupV1Reflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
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
	public int MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DCJNHFPHEPH => CCBAMMMBLCP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFOHFBMFMGN => OCNACFMCCIF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GLGDAOBNAEJ => BOMFDFJOLKD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KDFIGLCFGOP => NFPMFGAHDHB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFAOICPDNLG => ICCNJADPCNC;

	[DebuggerNonUserCode]
	public bool FABFCJJJIHG
	{
		get
		{
			return EGIKDHJPDMN;
		}
		set
		{
			EGIKDHJPDMN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDKCACCEFJK
	{
		get
		{
			return CDHABBCDONO;
		}
		set
		{
			CDHABBCDONO = value;
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public RepeatedField<uint> MGOPCNGBLJH => DCJNHFPHEPH;

	public RepeatedField<uint> FEJEPKJNFLG => CFOHFBMFMGN;

	public RepeatedField<uint> HPBOEDEIHDJ => GLGDAOBNAEJ;

	public RepeatedField<uint> LHGLOCKKCOD => KDFIGLCFGOP;

	public RepeatedField<uint> KOKKGIJKELM => JFAOICPDNLG;

	public bool GBBGJIHLGHK => FABFCJJJIHG;

	public uint KABACHAEJPC => NDKCACCEFJK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public ILJHDKHNLJC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILJHDKHNLJC);
	}

	[DebuggerNonUserCode]
	public ILJHDKHNLJC Clone()
	{
		return new ILJHDKHNLJC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILJHDKHNLJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			CCBAMMMBLCP.Add(FAGMGGJEEDO.CCBAMMMBLCP);
			OCNACFMCCIF.Add(FAGMGGJEEDO.OCNACFMCCIF);
			BOMFDFJOLKD.Add(FAGMGGJEEDO.BOMFDFJOLKD);
			NFPMFGAHDHB.Add(FAGMGGJEEDO.NFPMFGAHDHB);
			ICCNJADPCNC.Add(FAGMGGJEEDO.ICCNJADPCNC);
			if (FAGMGGJEEDO.FABFCJJJIHG)
			{
				FABFCJJJIHG = FAGMGGJEEDO.FABFCJJJIHG;
			}
			if (FAGMGGJEEDO.NDKCACCEFJK != 0)
			{
				NDKCACCEFJK = FAGMGGJEEDO.NDKCACCEFJK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= CCBAMMMBLCP.GetHashCode();
		num ^= OCNACFMCCIF.GetHashCode();
		num ^= BOMFDFJOLKD.GetHashCode();
		num ^= NFPMFGAHDHB.GetHashCode();
		num ^= ICCNJADPCNC.GetHashCode();
		if (FABFCJJJIHG)
		{
			num ^= FABFCJJJIHG.GetHashCode();
		}
		if (NDKCACCEFJK != 0)
		{
			num ^= NDKCACCEFJK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		CCBAMMMBLCP.WriteTo(PIDKCNDGKEF, CNEBMKGOFKK);
		OCNACFMCCIF.WriteTo(PIDKCNDGKEF, EBHODFCOIHD);
		BOMFDFJOLKD.WriteTo(PIDKCNDGKEF, JEKENMCEJHI);
		NFPMFGAHDHB.WriteTo(PIDKCNDGKEF, BLPCPDDOMBI);
		ICCNJADPCNC.WriteTo(PIDKCNDGKEF, NMLOAIMFJGA);
		if (FABFCJJJIHG)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(FABFCJJJIHG);
		}
		if (NDKCACCEFJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(NDKCACCEFJK);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				CCBAMMMBLCP.AddEntriesFrom(NJLELAOLJLP, CNEBMKGOFKK);
				break;
			case 40u:
			case 42u:
				OCNACFMCCIF.AddEntriesFrom(NJLELAOLJLP, EBHODFCOIHD);
				break;
			case 48u:
			case 50u:
				BOMFDFJOLKD.AddEntriesFrom(NJLELAOLJLP, JEKENMCEJHI);
				break;
			case 56u:
			case 58u:
				NFPMFGAHDHB.AddEntriesFrom(NJLELAOLJLP, BLPCPDDOMBI);
				break;
			case 64u:
			case 66u:
				ICCNJADPCNC.AddEntriesFrom(NJLELAOLJLP, NMLOAIMFJGA);
				break;
			case 72u:
				FABFCJJJIHG = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				NDKCACCEFJK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ILJHDKHNLJC(ILJHDKHNLJC FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		CCBAMMMBLCP = FAGMGGJEEDO.CCBAMMMBLCP.Clone();
		OCNACFMCCIF = FAGMGGJEEDO.OCNACFMCCIF.Clone();
		BOMFDFJOLKD = FAGMGGJEEDO.BOMFDFJOLKD.Clone();
		NFPMFGAHDHB = FAGMGGJEEDO.NFPMFGAHDHB.Clone();
		ICCNJADPCNC = FAGMGGJEEDO.ICCNJADPCNC.Clone();
		EGIKDHJPDMN = FAGMGGJEEDO.EGIKDHJPDMN;
		CDHABBCDONO = FAGMGGJEEDO.CDHABBCDONO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		num += CCBAMMMBLCP.CalculateSize(CNEBMKGOFKK);
		num += OCNACFMCCIF.CalculateSize(EBHODFCOIHD);
		num += BOMFDFJOLKD.CalculateSize(JEKENMCEJHI);
		num += NFPMFGAHDHB.CalculateSize(BLPCPDDOMBI);
		num += ICCNJADPCNC.CalculateSize(NMLOAIMFJGA);
		if (FABFCJJJIHG)
		{
			num += 2;
		}
		if (NDKCACCEFJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDKCACCEFJK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(ILJHDKHNLJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!CCBAMMMBLCP.Equals(FAGMGGJEEDO.CCBAMMMBLCP))
		{
			return false;
		}
		if (!OCNACFMCCIF.Equals(FAGMGGJEEDO.OCNACFMCCIF))
		{
			return false;
		}
		if (!BOMFDFJOLKD.Equals(FAGMGGJEEDO.BOMFDFJOLKD))
		{
			return false;
		}
		if (!NFPMFGAHDHB.Equals(FAGMGGJEEDO.NFPMFGAHDHB))
		{
			return false;
		}
		if (!ICCNJADPCNC.Equals(FAGMGGJEEDO.ICCNJADPCNC))
		{
			return false;
		}
		if (FABFCJJJIHG != FAGMGGJEEDO.FABFCJJJIHG)
		{
			return false;
		}
		if (NDKCACCEFJK != FAGMGGJEEDO.NDKCACCEFJK)
		{
			return false;
		}
		return true;
	}
}
