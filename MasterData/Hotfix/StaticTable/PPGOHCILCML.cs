using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPGOHCILCML : FNJFJGIKAEC, IMessage<PPGOHCILCML>, IMessage, IEquatable<PPGOHCILCML>, IDeepCloneable<PPGOHCILCML>
{
	private static readonly MessageParser<PPGOHCILCML> MMNJJHHIGGP = new MessageParser<PPGOHCILCML>(() => new PPGOHCILCML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EAJAAJCJIPE = 2;

	private uint JAGCAKOHMGF;

	public const int KENONGHDBAP = 3;

	private uint FNMFCMADMCE;

	public const int GEONDMGMIOK = 4;

	private JHCFGJPMEPJ LCAGEDJBDMO;

	public const int HMEABKCMPAA = 5;

	private JHCFGJPMEPJ GMLCIOKKEDM;

	public const int NCHJHMEAOMJ = 6;

	private JHCFGJPMEPJ IHGAAONEJHJ;

	public const int LKNKDEAMODJ = 7;

	private static readonly MapField<uint, uint>.Codec INDOBNOEPAF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> BNGMEMJJPFH = new MapField<uint, uint>();

	public const int NOMLOFEHAPB = 8;

	private uint FHNHJIAGHHC;

	public const int ADOMIMJPHNE = 9;

	private uint FOAMBMDHMOD;

	public const int KJNEPINBPPL = 10;

	private JPKBLHJDOAI KJIHBGGDAME;

	[DebuggerNonUserCode]
	public static MessageParser<PPGOHCILCML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponStarReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BMEIDPOBFAE
	{
		get
		{
			return JAGCAKOHMGF;
		}
		set
		{
			JAGCAKOHMGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NBGJBKAKGMN
	{
		get
		{
			return LCAGEDJBDMO;
		}
		set
		{
			LCAGEDJBDMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ COJBKELKCPM
	{
		get
		{
			return GMLCIOKKEDM;
		}
		set
		{
			GMLCIOKKEDM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GIFFCNIBMOL
	{
		get
		{
			return IHGAAONEJHJ;
		}
		set
		{
			IHGAAONEJHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NDMPEHIGJPF => BNGMEMJJPFH;

	[DebuggerNonUserCode]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIABAKDFDMN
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
	public JPKBLHJDOAI ENODIEDKGMI
	{
		get
		{
			return KJIHBGGDAME;
		}
		set
		{
			KJIHBGGDAME = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJMOHNKPPKA => BMEIDPOBFAE;

	public uint LAMPLBOGMBP => BAHBPMFMOFJ;

	public JHCFGJPMEPJ CAGJEAGFFID => NBGJBKAKGMN;

	public JHCFGJPMEPJ ADHCFGNDGDI => COJBKELKCPM;

	public JHCFGJPMEPJ NOLABJLAHIL => GIFFCNIBMOL;

	public MapField<uint, uint> AIGDKNKGNBC => NDMPEHIGJPF;

	public uint CHNGIMPJNKH => HOHEFNPLCLH;

	public uint HFEHAIICHFN => CIABAKDFDMN;

	public JPKBLHJDOAI MGOHEOJGGOO => ENODIEDKGMI;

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
				BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (LCAGEDJBDMO == null)
				{
					LCAGEDJBDMO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(LCAGEDJBDMO);
				break;
			case 42u:
				if (GMLCIOKKEDM == null)
				{
					GMLCIOKKEDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GMLCIOKKEDM);
				break;
			case 50u:
				if (IHGAAONEJHJ == null)
				{
					IHGAAONEJHJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(IHGAAONEJHJ);
				break;
			case 58u:
				BNGMEMJJPFH.AddEntriesFrom(NJLELAOLJLP, INDOBNOEPAF);
				break;
			case 64u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CIABAKDFDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (KJIHBGGDAME == null)
				{
					KJIHBGGDAME = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KJIHBGGDAME);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BMEIDPOBFAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (LCAGEDJBDMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(COJBKELKCPM);
		}
		if (IHGAAONEJHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GIFFCNIBMOL);
		}
		BNGMEMJJPFH.WriteTo(PIDKCNDGKEF, INDOBNOEPAF);
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CIABAKDFDMN);
		}
		if (KJIHBGGDAME != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(ENODIEDKGMI);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PPGOHCILCML FAGMGGJEEDO)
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
		if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
		{
			return false;
		}
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (!object.Equals(NBGJBKAKGMN, FAGMGGJEEDO.NBGJBKAKGMN))
		{
			return false;
		}
		if (!object.Equals(COJBKELKCPM, FAGMGGJEEDO.COJBKELKCPM))
		{
			return false;
		}
		if (!object.Equals(GIFFCNIBMOL, FAGMGGJEEDO.GIFFCNIBMOL))
		{
			return false;
		}
		if (!NDMPEHIGJPF.Equals(FAGMGGJEEDO.NDMPEHIGJPF))
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
		{
			return false;
		}
		if (!object.Equals(ENODIEDKGMI, FAGMGGJEEDO.ENODIEDKGMI))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPGOHCILCML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
		{
			BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
		}
		if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
		{
			BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
		}
		if (FAGMGGJEEDO.LCAGEDJBDMO != null)
		{
			if (LCAGEDJBDMO == null)
			{
				LCAGEDJBDMO = new JHCFGJPMEPJ();
			}
			NBGJBKAKGMN.MergeFrom(FAGMGGJEEDO.NBGJBKAKGMN);
		}
		if (FAGMGGJEEDO.GMLCIOKKEDM != null)
		{
			if (GMLCIOKKEDM == null)
			{
				GMLCIOKKEDM = new JHCFGJPMEPJ();
			}
			COJBKELKCPM.MergeFrom(FAGMGGJEEDO.COJBKELKCPM);
		}
		if (FAGMGGJEEDO.IHGAAONEJHJ != null)
		{
			if (IHGAAONEJHJ == null)
			{
				IHGAAONEJHJ = new JHCFGJPMEPJ();
			}
			GIFFCNIBMOL.MergeFrom(FAGMGGJEEDO.GIFFCNIBMOL);
		}
		BNGMEMJJPFH.Add(FAGMGGJEEDO.BNGMEMJJPFH);
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		if (FAGMGGJEEDO.CIABAKDFDMN != 0)
		{
			CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
		}
		if (FAGMGGJEEDO.KJIHBGGDAME != null)
		{
			if (KJIHBGGDAME == null)
			{
				KJIHBGGDAME = new JPKBLHJDOAI();
			}
			ENODIEDKGMI.MergeFrom(FAGMGGJEEDO.ENODIEDKGMI);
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
		if (BMEIDPOBFAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
		}
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (LCAGEDJBDMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COJBKELKCPM);
		}
		if (IHGAAONEJHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIFFCNIBMOL);
		}
		num += BNGMEMJJPFH.CalculateSize(INDOBNOEPAF);
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIABAKDFDMN);
		}
		if (KJIHBGGDAME != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ENODIEDKGMI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PPGOHCILCML()
	{
	}

	[DebuggerNonUserCode]
	public PPGOHCILCML Clone()
	{
		return new PPGOHCILCML(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPGOHCILCML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BMEIDPOBFAE != 0)
		{
			num ^= BMEIDPOBFAE.GetHashCode();
		}
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (LCAGEDJBDMO != null)
		{
			num ^= NBGJBKAKGMN.GetHashCode();
		}
		if (GMLCIOKKEDM != null)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		if (IHGAAONEJHJ != null)
		{
			num ^= GIFFCNIBMOL.GetHashCode();
		}
		num ^= NDMPEHIGJPF.GetHashCode();
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		if (KJIHBGGDAME != null)
		{
			num ^= ENODIEDKGMI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PPGOHCILCML(PPGOHCILCML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		NBGJBKAKGMN = ((FAGMGGJEEDO.LCAGEDJBDMO != null) ? FAGMGGJEEDO.NBGJBKAKGMN.Clone() : null);
		COJBKELKCPM = ((FAGMGGJEEDO.GMLCIOKKEDM != null) ? FAGMGGJEEDO.COJBKELKCPM.Clone() : null);
		GIFFCNIBMOL = ((FAGMGGJEEDO.IHGAAONEJHJ != null) ? FAGMGGJEEDO.GIFFCNIBMOL.Clone() : null);
		BNGMEMJJPFH = FAGMGGJEEDO.BNGMEMJJPFH.Clone();
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		ENODIEDKGMI = ((FAGMGGJEEDO.KJIHBGGDAME != null) ? FAGMGGJEEDO.ENODIEDKGMI.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
