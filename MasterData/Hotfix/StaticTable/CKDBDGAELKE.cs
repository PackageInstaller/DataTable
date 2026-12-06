using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKDBDGAELKE : FNJFJGIKAEC, IMessage<CKDBDGAELKE>, IMessage, IEquatable<CKDBDGAELKE>, IDeepCloneable<CKDBDGAELKE>
{
	private static readonly MessageParser<CKDBDGAELKE> MMNJJHHIGGP = new MessageParser<CKDBDGAELKE>(() => new CKDBDGAELKE());

	public const int NOMLOFEHAPB = 1;

	private uint FHNHJIAGHHC;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int BBPIMHAFOHL = 3;

	private uint EJMCDBPEILL;

	public const int LKLGFFBMGNN = 4;

	private uint BLBHJKJBAKM;

	public const int FIPMOLCEBBC = 5;

	private uint EHIFLJMAMBK;

	public const int GEOIONELIIE = 6;

	private static readonly FieldCodec<uint> PKBDODLIKPA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LPAFELKJIDM = new RepeatedField<uint>();

	public const int ODIKNKMAOHA = 7;

	private uint FPEIJHIFDCA;

	public const int JLFGNMNHCDJ = 8;

	private static readonly FieldCodec<uint> NIKICJKFJMC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> IJNKOJCPIDI = new RepeatedField<uint>();

	public const int FNIPJBECHAD = 9;

	private static readonly FieldCodec<uint> FPBFHODJAMP = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> NPGCAGANDLK = new RepeatedField<uint>();

	public const int BHJIHMONHKI = 10;

	private JPKBLHJDOAI DDOLMCMOJIP;

	[DebuggerNonUserCode]
	public static MessageParser<CKDBDGAELKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExclusiveWeaponReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGGNNAMKGGK
	{
		get
		{
			return EJMCDBPEILL;
		}
		set
		{
			EJMCDBPEILL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPCACJFFBEO
	{
		get
		{
			return EHIFLJMAMBK;
		}
		set
		{
			EHIFLJMAMBK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EFFEMOKMGEH => LPAFELKJIDM;

	[DebuggerNonUserCode]
	public uint HPHLNJKNOOL
	{
		get
		{
			return FPEIJHIFDCA;
		}
		set
		{
			FPEIJHIFDCA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBPAAABFDGM => IJNKOJCPIDI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MHDKLCMDDBA => NPGCAGANDLK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI APHOFLOMCHN
	{
		get
		{
			return DDOLMCMOJIP;
		}
		set
		{
			DDOLMCMOJIP = value;
		}
	}

	public uint CHNGIMPJNKH => HOHEFNPLCLH;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint DCIAPEFGHDL => PGGNNAMKGGK;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint OPPJNJOMFNK => HPCACJFFBEO;

	public RepeatedField<uint> HBCGEAKLGGO => EFFEMOKMGEH;

	public uint GCFKKMGPNHF => HPHLNJKNOOL;

	public RepeatedField<uint> OKJPAAPAOKJ => BBPAAABFDGM;

	public RepeatedField<uint> KJCJOGAHOKK => MHDKLCMDDBA;

	public JPKBLHJDOAI JLMPGBDKIGN => APHOFLOMCHN;

	[DebuggerNonUserCode]
	public void MergeFrom(CKDBDGAELKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.PGGNNAMKGGK != 0)
		{
			PGGNNAMKGGK = FAGMGGJEEDO.PGGNNAMKGGK;
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
		if (FAGMGGJEEDO.HPCACJFFBEO != 0)
		{
			HPCACJFFBEO = FAGMGGJEEDO.HPCACJFFBEO;
		}
		LPAFELKJIDM.Add(FAGMGGJEEDO.LPAFELKJIDM);
		if (FAGMGGJEEDO.HPHLNJKNOOL != 0)
		{
			HPHLNJKNOOL = FAGMGGJEEDO.HPHLNJKNOOL;
		}
		IJNKOJCPIDI.Add(FAGMGGJEEDO.IJNKOJCPIDI);
		NPGCAGANDLK.Add(FAGMGGJEEDO.NPGCAGANDLK);
		if (FAGMGGJEEDO.DDOLMCMOJIP != null)
		{
			if (DDOLMCMOJIP == null)
			{
				DDOLMCMOJIP = new JPKBLHJDOAI();
			}
			APHOFLOMCHN.MergeFrom(FAGMGGJEEDO.APHOFLOMCHN);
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PGGNNAMKGGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HPCACJFFBEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LPAFELKJIDM.AddEntriesFrom(NJLELAOLJLP, PKBDODLIKPA);
				break;
			case 56u:
				HPHLNJKNOOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				IJNKOJCPIDI.AddEntriesFrom(NJLELAOLJLP, NIKICJKFJMC);
				break;
			case 72u:
			case 74u:
				NPGCAGANDLK.AddEntriesFrom(NJLELAOLJLP, FPBFHODJAMP);
				break;
			case 82u:
				if (DDOLMCMOJIP == null)
				{
					DDOLMCMOJIP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DDOLMCMOJIP);
				break;
			}
		}
	}

	public override long GetID()
	{
		return HOHEFNPLCLH;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (PGGNNAMKGGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PGGNNAMKGGK);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (HPCACJFFBEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HPCACJFFBEO);
		}
		LPAFELKJIDM.WriteTo(PIDKCNDGKEF, PKBDODLIKPA);
		if (HPHLNJKNOOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HPHLNJKNOOL);
		}
		IJNKOJCPIDI.WriteTo(PIDKCNDGKEF, NIKICJKFJMC);
		NPGCAGANDLK.WriteTo(PIDKCNDGKEF, FPBFHODJAMP);
		if (DDOLMCMOJIP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(APHOFLOMCHN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CKDBDGAELKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (PGGNNAMKGGK != FAGMGGJEEDO.PGGNNAMKGGK)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (HPCACJFFBEO != FAGMGGJEEDO.HPCACJFFBEO)
		{
			return false;
		}
		if (!LPAFELKJIDM.Equals(FAGMGGJEEDO.LPAFELKJIDM))
		{
			return false;
		}
		if (HPHLNJKNOOL != FAGMGGJEEDO.HPHLNJKNOOL)
		{
			return false;
		}
		if (!IJNKOJCPIDI.Equals(FAGMGGJEEDO.IJNKOJCPIDI))
		{
			return false;
		}
		if (!NPGCAGANDLK.Equals(FAGMGGJEEDO.NPGCAGANDLK))
		{
			return false;
		}
		if (!object.Equals(APHOFLOMCHN, FAGMGGJEEDO.APHOFLOMCHN))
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
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (PGGNNAMKGGK != 0)
		{
			num ^= PGGNNAMKGGK.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (HPCACJFFBEO != 0)
		{
			num ^= HPCACJFFBEO.GetHashCode();
		}
		num ^= LPAFELKJIDM.GetHashCode();
		if (HPHLNJKNOOL != 0)
		{
			num ^= HPHLNJKNOOL.GetHashCode();
		}
		num ^= IJNKOJCPIDI.GetHashCode();
		num ^= NPGCAGANDLK.GetHashCode();
		if (DDOLMCMOJIP != null)
		{
			num ^= APHOFLOMCHN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKDBDGAELKE);
	}

	[DebuggerNonUserCode]
	public CKDBDGAELKE(CKDBDGAELKE FAGMGGJEEDO)
		: this()
	{
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EJMCDBPEILL = FAGMGGJEEDO.EJMCDBPEILL;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		EHIFLJMAMBK = FAGMGGJEEDO.EHIFLJMAMBK;
		LPAFELKJIDM = FAGMGGJEEDO.LPAFELKJIDM.Clone();
		FPEIJHIFDCA = FAGMGGJEEDO.FPEIJHIFDCA;
		IJNKOJCPIDI = FAGMGGJEEDO.IJNKOJCPIDI.Clone();
		NPGCAGANDLK = FAGMGGJEEDO.NPGCAGANDLK.Clone();
		APHOFLOMCHN = ((FAGMGGJEEDO.DDOLMCMOJIP != null) ? FAGMGGJEEDO.APHOFLOMCHN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public CKDBDGAELKE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (PGGNNAMKGGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGGNNAMKGGK);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (HPCACJFFBEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPCACJFFBEO);
		}
		num += LPAFELKJIDM.CalculateSize(PKBDODLIKPA);
		if (HPHLNJKNOOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPHLNJKNOOL);
		}
		num += IJNKOJCPIDI.CalculateSize(NIKICJKFJMC);
		num += NPGCAGANDLK.CalculateSize(FPBFHODJAMP);
		if (DDOLMCMOJIP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APHOFLOMCHN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CKDBDGAELKE Clone()
	{
		return new CKDBDGAELKE(this);
	}
}
