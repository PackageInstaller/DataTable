using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BDIKOFFJEEJ : IMessage<BDIKOFFJEEJ>, IMessage, IEquatable<BDIKOFFJEEJ>, IDeepCloneable<BDIKOFFJEEJ>, IBufferMessage
{
	private static readonly MessageParser<BDIKOFFJEEJ> MMNJJHHIGGP = new MessageParser<BDIKOFFJEEJ>(() => new BDIKOFFJEEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int NBEDJHGLICA = 2;

	private CAEGLBFAMDG AKMCAOAKOPC;

	public const int AHPCCAMPION = 3;

	private int FGKHLDKKLJL;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int LAJALFJENKH = 5;

	private uint PIHDDFKBLJN;

	public const int IEBIMCJGOGB = 6;

	private static readonly FieldCodec<NKBDAEFCAIL> ANALKPICNFN = FieldCodec.ForMessage(50u, NKBDAEFCAIL.IDHIIDONIOL);

	private readonly RepeatedField<NKBDAEFCAIL> LPMGHNMKHEN = new RepeatedField<NKBDAEFCAIL>();

	public const int HHCEJBMCGII = 7;

	private EBEFEFHDHAB CNENAJGKAFI;

	public const int OHDLDDKACKN = 8;

	private PHFFIEFANME OHEKKFEFIIN;

	public const int LGGHMEGCALN = 9;

	private uint MJLALMLBKDN;

	public const int FHMLJOBLGLG = 10;

	private uint IFAKNLKPCGM;

	public const int DFHDLBIEHPN = 11;

	private static readonly MapField<uint, uint>.Codec PGDIENBEGAP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 90u);

	private readonly MapField<uint, uint> MJBPKAMGFGB = new MapField<uint, uint>();

	public const int ODOOEMKBGLE = 12;

	private uint NKOELBDJGAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BDIKOFFJEEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NKBDAEFCAIL> BMIPDBFEGDB => LPMGHNMKHEN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBEFEFHDHAB FCHJBJPJHMK
	{
		get
		{
			return CNENAJGKAFI;
		}
		set
		{
			CNENAJGKAFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHFFIEFANME KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKHGGMNLBII
	{
		get
		{
			return IFAKNLKPCGM;
		}
		set
		{
			IFAKNLKPCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GAAAMMNIKKL => MJBPKAMGFGB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCGNBCBJBIM
	{
		get
		{
			return NKOELBDJGAJ;
		}
		set
		{
			NKOELBDJGAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		num += LPMGHNMKHEN.CalculateSize(ANALKPICNFN);
		if (CNENAJGKAFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
		}
		if (KMJFHKHIHJC != PHFFIEFANME.PvpNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (IKHGGMNLBII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKHGGMNLBII);
		}
		num += MJBPKAMGFGB.CalculateSize(PGDIENBEGAP);
		if (MCGNBCBJBIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGNBCBJBIM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		LPMGHNMKHEN.WriteTo(ref PIDKCNDGKEF, ANALKPICNFN);
		if (CNENAJGKAFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
		}
		if (KMJFHKHIHJC != PHFFIEFANME.PvpNone)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (IKHGGMNLBII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IKHGGMNLBII);
		}
		MJBPKAMGFGB.WriteTo(ref PIDKCNDGKEF, PGDIENBEGAP);
		if (MCGNBCBJBIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MCGNBCBJBIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDIKOFFJEEJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BDIKOFFJEEJ FAGMGGJEEDO)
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
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!LPMGHNMKHEN.Equals(FAGMGGJEEDO.LPMGHNMKHEN))
		{
			return false;
		}
		if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (IKHGGMNLBII != FAGMGGJEEDO.IKHGGMNLBII)
		{
			return false;
		}
		if (!GAAAMMNIKKL.Equals(FAGMGGJEEDO.GAAAMMNIKKL))
		{
			return false;
		}
		if (MCGNBCBJBIM != FAGMGGJEEDO.MCGNBCBJBIM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDIKOFFJEEJ Clone()
	{
		return new BDIKOFFJEEJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDIKOFFJEEJ(BDIKOFFJEEJ FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		LPMGHNMKHEN = FAGMGGJEEDO.LPMGHNMKHEN.Clone();
		CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		IFAKNLKPCGM = FAGMGGJEEDO.IFAKNLKPCGM;
		MJBPKAMGFGB = FAGMGGJEEDO.MJBPKAMGFGB.Clone();
		NKOELBDJGAJ = FAGMGGJEEDO.NKOELBDJGAJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		num ^= LPMGHNMKHEN.GetHashCode();
		if (CNENAJGKAFI != null)
		{
			num ^= FCHJBJPJHMK.GetHashCode();
		}
		if (KMJFHKHIHJC != PHFFIEFANME.PvpNone)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (IKHGGMNLBII != 0)
		{
			num ^= IKHGGMNLBII.GetHashCode();
		}
		num ^= GAAAMMNIKKL.GetHashCode();
		if (MCGNBCBJBIM != 0)
		{
			num ^= MCGNBCBJBIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDIKOFFJEEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new CAEGLBFAMDG();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		LPMGHNMKHEN.Add(FAGMGGJEEDO.LPMGHNMKHEN);
		if (FAGMGGJEEDO.CNENAJGKAFI != null)
		{
			if (CNENAJGKAFI == null)
			{
				FCHJBJPJHMK = new EBEFEFHDHAB();
			}
			FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != PHFFIEFANME.PvpNone)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.IKHGGMNLBII != 0)
		{
			IKHGGMNLBII = FAGMGGJEEDO.IKHGGMNLBII;
		}
		MJBPKAMGFGB.Add(FAGMGGJEEDO.MJBPKAMGFGB);
		if (FAGMGGJEEDO.MCGNBCBJBIM != 0)
		{
			MCGNBCBJBIM = FAGMGGJEEDO.MCGNBCBJBIM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 24u:
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				LPMGHNMKHEN.AddEntriesFrom(ref NJLELAOLJLP, ANALKPICNFN);
				break;
			case 58u:
				if (CNENAJGKAFI == null)
				{
					FCHJBJPJHMK = new EBEFEFHDHAB();
				}
				NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
				break;
			case 64u:
				KMJFHKHIHJC = (PHFFIEFANME)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IKHGGMNLBII = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				MJBPKAMGFGB.AddEntriesFrom(ref NJLELAOLJLP, PGDIENBEGAP);
				break;
			case 96u:
				MCGNBCBJBIM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDIKOFFJEEJ);
	}
}
