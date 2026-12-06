using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHBJPMNBCGM : FNJFJGIKAEC, IMessage<GHBJPMNBCGM>, IMessage, IEquatable<GHBJPMNBCGM>, IDeepCloneable<GHBJPMNBCGM>
{
	private static readonly MessageParser<GHBJPMNBCGM> MMNJJHHIGGP = new MessageParser<GHBJPMNBCGM>(() => new GHBJPMNBCGM());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int KAOJLJHAKDJ = 2;

	private string DOFGEANHGFL = "";

	public const int LCPIICECIMP = 3;

	private string LJJGMIICJKO = "";

	public const int PAPMCBIEGPC = 4;

	private static readonly MapField<uint, string>.Codec DDHLAMMMPMD = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 34u);

	private readonly MapField<uint, string> BKLGABKLJCB = new MapField<uint, string>();

	public const int HJHNNMAPGPH = 5;

	private static readonly MapField<uint, uint>.Codec BDMLIIJPDIA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LIAFALJDJIG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GHBJPMNBCGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookInstanceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string OOOJGFCPEII
	{
		get
		{
			return DOFGEANHGFL;
		}
		set
		{
			DOFGEANHGFL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LGOOKBPJMFF
	{
		get
		{
			return LJJGMIICJKO;
		}
		set
		{
			LJJGMIICJKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> MJAHEGKOEOA => BKLGABKLJCB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FBDGEOAOOLJ => LIAFALJDJIG;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string LCNPMFILNFG => OOOJGFCPEII;

	public string HJIIDJENFBK => LGOOKBPJMFF;

	public MapField<uint, string> FLEGGKIPABO => MJAHEGKOEOA;

	public MapField<uint, uint> HIBCFGCOBEH => FBDGEOAOOLJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHBJPMNBCGM);
	}

	[DebuggerNonUserCode]
	public GHBJPMNBCGM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (OOOJGFCPEII.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OOOJGFCPEII);
		}
		if (LGOOKBPJMFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LGOOKBPJMFF);
		}
		BKLGABKLJCB.WriteTo(PIDKCNDGKEF, DDHLAMMMPMD);
		LIAFALJDJIG.WriteTo(PIDKCNDGKEF, BDMLIIJPDIA);
	}

	[DebuggerNonUserCode]
	public GHBJPMNBCGM Clone()
	{
		return new GHBJPMNBCGM(this);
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OOOJGFCPEII = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LGOOKBPJMFF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BKLGABKLJCB.AddEntriesFrom(NJLELAOLJLP, DDHLAMMMPMD);
				break;
			case 42u:
				LIAFALJDJIG.AddEntriesFrom(NJLELAOLJLP, BDMLIIJPDIA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GHBJPMNBCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (OOOJGFCPEII != FAGMGGJEEDO.OOOJGFCPEII)
		{
			return false;
		}
		if (LGOOKBPJMFF != FAGMGGJEEDO.LGOOKBPJMFF)
		{
			return false;
		}
		if (!MJAHEGKOEOA.Equals(FAGMGGJEEDO.MJAHEGKOEOA))
		{
			return false;
		}
		if (!FBDGEOAOOLJ.Equals(FAGMGGJEEDO.FBDGEOAOOLJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHBJPMNBCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.OOOJGFCPEII.Length != 0)
			{
				OOOJGFCPEII = FAGMGGJEEDO.OOOJGFCPEII;
			}
			if (FAGMGGJEEDO.LGOOKBPJMFF.Length != 0)
			{
				LGOOKBPJMFF = FAGMGGJEEDO.LGOOKBPJMFF;
			}
			BKLGABKLJCB.Add(FAGMGGJEEDO.BKLGABKLJCB);
			LIAFALJDJIG.Add(FAGMGGJEEDO.LIAFALJDJIG);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (OOOJGFCPEII.Length != 0)
		{
			num ^= OOOJGFCPEII.GetHashCode();
		}
		if (LGOOKBPJMFF.Length != 0)
		{
			num ^= LGOOKBPJMFF.GetHashCode();
		}
		num ^= MJAHEGKOEOA.GetHashCode();
		return num ^ FBDGEOAOOLJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (OOOJGFCPEII.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOOJGFCPEII);
		}
		if (LGOOKBPJMFF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGOOKBPJMFF);
		}
		num += BKLGABKLJCB.CalculateSize(DDHLAMMMPMD);
		return num + LIAFALJDJIG.CalculateSize(BDMLIIJPDIA);
	}

	[DebuggerNonUserCode]
	public GHBJPMNBCGM(GHBJPMNBCGM FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DOFGEANHGFL = FAGMGGJEEDO.DOFGEANHGFL;
		LJJGMIICJKO = FAGMGGJEEDO.LJJGMIICJKO;
		BKLGABKLJCB = FAGMGGJEEDO.BKLGABKLJCB.Clone();
		LIAFALJDJIG = FAGMGGJEEDO.LIAFALJDJIG.Clone();
	}
}
