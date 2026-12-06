using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HPPHKKKPFKF : IMessage<HPPHKKKPFKF>, IMessage, IEquatable<HPPHKKKPFKF>, IDeepCloneable<HPPHKKKPFKF>, IBufferMessage
{
	private static readonly MessageParser<HPPHKKKPFKF> MMNJJHHIGGP = new MessageParser<HPPHKKKPFKF>(() => new HPPHKKKPFKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CEIJPCGFPBO = 1;

	private static readonly MapField<uint, CIPEMAKOPIG>.Codec MLELIBKJFKI = new MapField<uint, CIPEMAKOPIG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CIPEMAKOPIG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CIPEMAKOPIG> GEEAKFFFOHN = new MapField<uint, CIPEMAKOPIG>();

	public const int NKNMHLACOHC = 2;

	private uint AACEGJBIMID;

	public const int LLLJPIKJAPN = 4;

	private static readonly FieldCodec<NNCBAFBAFMB> OEPKDLBPCKM = FieldCodec.ForMessage(34u, NNCBAFBAFMB.IDHIIDONIOL);

	private readonly RepeatedField<NNCBAFBAFMB> PGNJGJFNECM = new RepeatedField<NNCBAFBAFMB>();

	public const int LJGFIGJMHHC = 5;

	private uint LGHDJDPLNAF;

	public const int EAMLNBMKEIF = 6;

	private GOPLFEMBHDL KCNJJLBFHGN;

	public const int JAGMDPAAAHK = 12;

	private bool JNILDJEIDDH;

	public const int PNOFBLHLOIM = 14;

	private LBMCDLFGLAE ENGLNJNNAOJ;

	public const int PACPDJECJAL = 10;

	private uint EDIDEDGJCGF;

	public const int FHMCKMIIDHH = 11;

	private uint LECAPOAIGFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HPPHKKKPFKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CIPEMAKOPIG> CFCEIKDBGKL => GEEAKFFFOHN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NNCBAFBAFMB> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KBOKOCEAPNN
	{
		get
		{
			return LGHDJDPLNAF;
		}
		set
		{
			LGHDJDPLNAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GOPLFEMBHDL HMCFPAEPMLD
	{
		get
		{
			return KCNJJLBFHGN;
		}
		set
		{
			KCNJJLBFHGN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DJFFAHINFII
	{
		get
		{
			return JNILDJEIDDH;
		}
		set
		{
			JNILDJEIDDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBMCDLFGLAE OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBPJKPPNHCF
	{
		get
		{
			return EDIDEDGJCGF;
		}
		set
		{
			EDIDEDGJCGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HFIBKNHBNNB
	{
		get
		{
			return LECAPOAIGFA;
		}
		set
		{
			LECAPOAIGFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPPHKKKPFKF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPPHKKKPFKF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GEEAKFFFOHN.CalculateSize(MLELIBKJFKI);
		if (JNMBCMFDCOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMBCMFDCOD);
		}
		num += PGNJGJFNECM.CalculateSize(OEPKDLBPCKM);
		if (KBOKOCEAPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBOKOCEAPNN);
		}
		if (KCNJJLBFHGN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMCFPAEPMLD);
		}
		if (DJFFAHINFII)
		{
			num += 2;
		}
		if (OFCHBADIANN != LBMCDLFGLAE.Win)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (LBPJKPPNHCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBPJKPPNHCF);
		}
		if (HFIBKNHBNNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFIBKNHBNNB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPPHKKKPFKF(HPPHKKKPFKF FAGMGGJEEDO)
		: this()
	{
		GEEAKFFFOHN = FAGMGGJEEDO.GEEAKFFFOHN.Clone();
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		LGHDJDPLNAF = FAGMGGJEEDO.LGHDJDPLNAF;
		KCNJJLBFHGN = ((FAGMGGJEEDO.KCNJJLBFHGN != null) ? FAGMGGJEEDO.KCNJJLBFHGN.Clone() : null);
		JNILDJEIDDH = FAGMGGJEEDO.JNILDJEIDDH;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		EDIDEDGJCGF = FAGMGGJEEDO.EDIDEDGJCGF;
		LECAPOAIGFA = FAGMGGJEEDO.LECAPOAIGFA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GEEAKFFFOHN.WriteTo(ref PIDKCNDGKEF, MLELIBKJFKI);
		if (JNMBCMFDCOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JNMBCMFDCOD);
		}
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, OEPKDLBPCKM);
		if (KBOKOCEAPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KBOKOCEAPNN);
		}
		if (KCNJJLBFHGN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HMCFPAEPMLD);
		}
		if (LBPJKPPNHCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LBPJKPPNHCF);
		}
		if (HFIBKNHBNNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HFIBKNHBNNB);
		}
		if (DJFFAHINFII)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(DJFFAHINFII);
		}
		if (OFCHBADIANN != LBMCDLFGLAE.Win)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 10u:
				GEEAKFFFOHN.AddEntriesFrom(ref NJLELAOLJLP, MLELIBKJFKI);
				break;
			case 16u:
				JNMBCMFDCOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, OEPKDLBPCKM);
				break;
			case 40u:
				KBOKOCEAPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (KCNJJLBFHGN == null)
				{
					HMCFPAEPMLD = new GOPLFEMBHDL();
				}
				NJLELAOLJLP.ReadMessage(HMCFPAEPMLD);
				break;
			case 80u:
				LBPJKPPNHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HFIBKNHBNNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DJFFAHINFII = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				OFCHBADIANN = (LBMCDLFGLAE)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPPHKKKPFKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		GEEAKFFFOHN.Add(FAGMGGJEEDO.GEEAKFFFOHN);
		if (FAGMGGJEEDO.JNMBCMFDCOD != 0)
		{
			JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
		}
		PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
		if (FAGMGGJEEDO.KBOKOCEAPNN != 0)
		{
			KBOKOCEAPNN = FAGMGGJEEDO.KBOKOCEAPNN;
		}
		if (FAGMGGJEEDO.KCNJJLBFHGN != null)
		{
			if (KCNJJLBFHGN == null)
			{
				HMCFPAEPMLD = new GOPLFEMBHDL();
			}
			HMCFPAEPMLD.MergeFrom(FAGMGGJEEDO.HMCFPAEPMLD);
		}
		if (FAGMGGJEEDO.DJFFAHINFII)
		{
			DJFFAHINFII = FAGMGGJEEDO.DJFFAHINFII;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != LBMCDLFGLAE.Win)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.LBPJKPPNHCF != 0)
		{
			LBPJKPPNHCF = FAGMGGJEEDO.LBPJKPPNHCF;
		}
		if (FAGMGGJEEDO.HFIBKNHBNNB != 0)
		{
			HFIBKNHBNNB = FAGMGGJEEDO.HFIBKNHBNNB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CFCEIKDBGKL.GetHashCode();
		if (JNMBCMFDCOD != 0)
		{
			num ^= JNMBCMFDCOD.GetHashCode();
		}
		num ^= PGNJGJFNECM.GetHashCode();
		if (KBOKOCEAPNN != 0)
		{
			num ^= KBOKOCEAPNN.GetHashCode();
		}
		if (KCNJJLBFHGN != null)
		{
			num ^= HMCFPAEPMLD.GetHashCode();
		}
		if (DJFFAHINFII)
		{
			num ^= DJFFAHINFII.GetHashCode();
		}
		if (OFCHBADIANN != LBMCDLFGLAE.Win)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (LBPJKPPNHCF != 0)
		{
			num ^= LBPJKPPNHCF.GetHashCode();
		}
		if (HFIBKNHBNNB != 0)
		{
			num ^= HFIBKNHBNNB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPPHKKKPFKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CFCEIKDBGKL.Equals(FAGMGGJEEDO.CFCEIKDBGKL))
		{
			return false;
		}
		if (JNMBCMFDCOD != FAGMGGJEEDO.JNMBCMFDCOD)
		{
			return false;
		}
		if (!PGNJGJFNECM.Equals(FAGMGGJEEDO.PGNJGJFNECM))
		{
			return false;
		}
		if (KBOKOCEAPNN != FAGMGGJEEDO.KBOKOCEAPNN)
		{
			return false;
		}
		if (!object.Equals(HMCFPAEPMLD, FAGMGGJEEDO.HMCFPAEPMLD))
		{
			return false;
		}
		if (DJFFAHINFII != FAGMGGJEEDO.DJFFAHINFII)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (LBPJKPPNHCF != FAGMGGJEEDO.LBPJKPPNHCF)
		{
			return false;
		}
		if (HFIBKNHBNNB != FAGMGGJEEDO.HFIBKNHBNNB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPPHKKKPFKF Clone()
	{
		return new HPPHKKKPFKF(this);
	}
}
