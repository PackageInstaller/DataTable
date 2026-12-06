using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILJOGCPFMGO : FNJFJGIKAEC, IMessage<ILJOGCPFMGO>, IMessage, IEquatable<ILJOGCPFMGO>, IDeepCloneable<ILJOGCPFMGO>
{
	private static readonly MessageParser<ILJOGCPFMGO> MMNJJHHIGGP = new MessageParser<ILJOGCPFMGO>(() => new ILJOGCPFMGO());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int NJNLDFKDDDL = 2;

	private static readonly FieldCodec<uint> CNEBMKGOFKK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CCBAMMMBLCP = new RepeatedField<uint>();

	public const int LECEJLHBCHD = 3;

	private static readonly FieldCodec<uint> EBHODFCOIHD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OCNACFMCCIF = new RepeatedField<uint>();

	public const int GHJELFPJBPP = 4;

	private static readonly FieldCodec<uint> JEKENMCEJHI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BOMFDFJOLKD = new RepeatedField<uint>();

	public const int NOMHJDNGEHE = 5;

	private static readonly FieldCodec<uint> BLPCPDDOMBI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NFPMFGAHDHB = new RepeatedField<uint>();

	public const int FNJADAHKPMH = 6;

	private static readonly FieldCodec<uint> NMLOAIMFJGA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ICCNJADPCNC = new RepeatedField<uint>();

	public const int MAPKMMIKJBB = 7;

	private bool EGIKDHJPDMN;

	[DebuggerNonUserCode]
	public static MessageParser<ILJOGCPFMGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemySpawnGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public RepeatedField<uint> MGOPCNGBLJH => DCJNHFPHEPH;

	public RepeatedField<uint> FEJEPKJNFLG => CFOHFBMFMGN;

	public RepeatedField<uint> HPBOEDEIHDJ => GLGDAOBNAEJ;

	public RepeatedField<uint> LHGLOCKKCOD => KDFIGLCFGOP;

	public RepeatedField<uint> KOKKGIJKELM => JFAOICPDNLG;

	public bool GBBGJIHLGHK => FABFCJJJIHG;

	[DebuggerNonUserCode]
	public bool Equals(ILJOGCPFMGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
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
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILJOGCPFMGO);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CCBAMMMBLCP.AddEntriesFrom(NJLELAOLJLP, CNEBMKGOFKK);
				break;
			case 24u:
			case 26u:
				OCNACFMCCIF.AddEntriesFrom(NJLELAOLJLP, EBHODFCOIHD);
				break;
			case 32u:
			case 34u:
				BOMFDFJOLKD.AddEntriesFrom(NJLELAOLJLP, JEKENMCEJHI);
				break;
			case 40u:
			case 42u:
				NFPMFGAHDHB.AddEntriesFrom(NJLELAOLJLP, BLPCPDDOMBI);
				break;
			case 48u:
			case 50u:
				ICCNJADPCNC.AddEntriesFrom(NJLELAOLJLP, NMLOAIMFJGA);
				break;
			case 56u:
				FABFCJJJIHG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ILJOGCPFMGO(ILJOGCPFMGO FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		CCBAMMMBLCP = FAGMGGJEEDO.CCBAMMMBLCP.Clone();
		OCNACFMCCIF = FAGMGGJEEDO.OCNACFMCCIF.Clone();
		BOMFDFJOLKD = FAGMGGJEEDO.BOMFDFJOLKD.Clone();
		NFPMFGAHDHB = FAGMGGJEEDO.NFPMFGAHDHB.Clone();
		ICCNJADPCNC = FAGMGGJEEDO.ICCNJADPCNC.Clone();
		EGIKDHJPDMN = FAGMGGJEEDO.EGIKDHJPDMN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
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
		return num;
	}

	[DebuggerNonUserCode]
	public ILJOGCPFMGO()
	{
	}

	[DebuggerNonUserCode]
	public ILJOGCPFMGO Clone()
	{
		return new ILJOGCPFMGO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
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
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		CCBAMMMBLCP.WriteTo(PIDKCNDGKEF, CNEBMKGOFKK);
		OCNACFMCCIF.WriteTo(PIDKCNDGKEF, EBHODFCOIHD);
		BOMFDFJOLKD.WriteTo(PIDKCNDGKEF, JEKENMCEJHI);
		NFPMFGAHDHB.WriteTo(PIDKCNDGKEF, BLPCPDDOMBI);
		ICCNJADPCNC.WriteTo(PIDKCNDGKEF, NMLOAIMFJGA);
		if (FABFCJJJIHG)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(FABFCJJJIHG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILJOGCPFMGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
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
		}
	}
}
