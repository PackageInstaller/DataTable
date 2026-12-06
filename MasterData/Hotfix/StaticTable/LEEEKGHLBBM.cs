using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEEEKGHLBBM : FNJFJGIKAEC, IMessage<LEEEKGHLBBM>, IMessage, IEquatable<LEEEKGHLBBM>, IDeepCloneable<LEEEKGHLBBM>
{
	private static readonly MessageParser<LEEEKGHLBBM> MMNJJHHIGGP = new MessageParser<LEEEKGHLBBM>(() => new LEEEKGHLBBM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NOMLOFEHAPB = 2;

	private uint FHNHJIAGHHC;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int OOEKMPHKCKI = 4;

	private uint DDHBJACEJGI;

	public const int MKIPDDJJGGD = 5;

	private JHCFGJPMEPJ ADIHOLEOKPE;

	public const int BIIJHNFHMJL = 6;

	private static readonly MapField<uint, uint>.Codec DCDEBBCLMMD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LIEKLEEKFMK = new MapField<uint, uint>();

	public const int GEONDMGMIOK = 7;

	private JHCFGJPMEPJ LCAGEDJBDMO;

	public const int HMEABKCMPAA = 8;

	private JHCFGJPMEPJ GMLCIOKKEDM;

	[DebuggerNonUserCode]
	public static MessageParser<LEEEKGHLBBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHPNCBBHFGL
	{
		get
		{
			return DDHBJACEJGI;
		}
		set
		{
			DDHBJACEJGI = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ MDOOFDPHPAE
	{
		get
		{
			return ADIHOLEOKPE;
		}
		set
		{
			ADIHOLEOKPE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EALFJGAKNBJ => LIEKLEEKFMK;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CHNGIMPJNKH => HOHEFNPLCLH;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint HOMLMGFBEIC => LHPNCBBHFGL;

	public JHCFGJPMEPJ AGOLBFBAIEN => MDOOFDPHPAE;

	public MapField<uint, uint> POBPCNJCEME => EALFJGAKNBJ;

	public JHCFGJPMEPJ CAGJEAGFFID => NBGJBKAKGMN;

	public JHCFGJPMEPJ ADHCFGNDGDI => COJBKELKCPM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEEEKGHLBBM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LHPNCBBHFGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHPNCBBHFGL);
		}
		if (ADIHOLEOKPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MDOOFDPHPAE);
		}
		num += LIEKLEEKFMK.CalculateSize(DCDEBBCLMMD);
		if (LCAGEDJBDMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COJBKELKCPM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LHPNCBBHFGL != 0)
		{
			num ^= LHPNCBBHFGL.GetHashCode();
		}
		if (ADIHOLEOKPE != null)
		{
			num ^= MDOOFDPHPAE.GetHashCode();
		}
		num ^= EALFJGAKNBJ.GetHashCode();
		if (LCAGEDJBDMO != null)
		{
			num ^= NBGJBKAKGMN.GetHashCode();
		}
		if (GMLCIOKKEDM != null)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEEEKGHLBBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LHPNCBBHFGL != 0)
		{
			LHPNCBBHFGL = FAGMGGJEEDO.LHPNCBBHFGL;
		}
		if (FAGMGGJEEDO.ADIHOLEOKPE != null)
		{
			if (ADIHOLEOKPE == null)
			{
				ADIHOLEOKPE = new JHCFGJPMEPJ();
			}
			MDOOFDPHPAE.MergeFrom(FAGMGGJEEDO.MDOOFDPHPAE);
		}
		LIEKLEEKFMK.Add(FAGMGGJEEDO.LIEKLEEKFMK);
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
	}

	[DebuggerNonUserCode]
	public LEEEKGHLBBM Clone()
	{
		return new LEEEKGHLBBM(this);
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
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LHPNCBBHFGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LHPNCBBHFGL);
		}
		if (ADIHOLEOKPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MDOOFDPHPAE);
		}
		LIEKLEEKFMK.WriteTo(PIDKCNDGKEF, DCDEBBCLMMD);
		if (LCAGEDJBDMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(COJBKELKCPM);
		}
	}

	[DebuggerNonUserCode]
	public LEEEKGHLBBM(LEEEKGHLBBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		DDHBJACEJGI = FAGMGGJEEDO.DDHBJACEJGI;
		MDOOFDPHPAE = ((FAGMGGJEEDO.ADIHOLEOKPE != null) ? FAGMGGJEEDO.MDOOFDPHPAE.Clone() : null);
		LIEKLEEKFMK = FAGMGGJEEDO.LIEKLEEKFMK.Clone();
		NBGJBKAKGMN = ((FAGMGGJEEDO.LCAGEDJBDMO != null) ? FAGMGGJEEDO.NBGJBKAKGMN.Clone() : null);
		COJBKELKCPM = ((FAGMGGJEEDO.GMLCIOKKEDM != null) ? FAGMGGJEEDO.COJBKELKCPM.Clone() : null);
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LHPNCBBHFGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (ADIHOLEOKPE == null)
				{
					ADIHOLEOKPE = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(ADIHOLEOKPE);
				break;
			case 50u:
				LIEKLEEKFMK.AddEntriesFrom(NJLELAOLJLP, DCDEBBCLMMD);
				break;
			case 58u:
				if (LCAGEDJBDMO == null)
				{
					LCAGEDJBDMO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(LCAGEDJBDMO);
				break;
			case 66u:
				if (GMLCIOKKEDM == null)
				{
					GMLCIOKKEDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GMLCIOKKEDM);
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
	public LEEEKGHLBBM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LEEEKGHLBBM FAGMGGJEEDO)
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
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LHPNCBBHFGL != FAGMGGJEEDO.LHPNCBBHFGL)
		{
			return false;
		}
		if (!object.Equals(MDOOFDPHPAE, FAGMGGJEEDO.MDOOFDPHPAE))
		{
			return false;
		}
		if (!EALFJGAKNBJ.Equals(FAGMGGJEEDO.EALFJGAKNBJ))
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
		return true;
	}
}
