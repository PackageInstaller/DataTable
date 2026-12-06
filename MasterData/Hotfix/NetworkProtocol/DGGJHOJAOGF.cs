using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class DGGJHOJAOGF : IMessage<DGGJHOJAOGF>, IMessage, IEquatable<DGGJHOJAOGF>, IDeepCloneable<DGGJHOJAOGF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DGGJHOJAOGF> MMNJJHHIGGP = new MessageParser<DGGJHOJAOGF>(() => new DGGJHOJAOGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int PNOFBLHLOIM = 3;

	private DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB ENGLNJNNAOJ;

	public const int OICEIGKKBMG = 4;

	private static readonly MapField<uint, bool>.Codec LPCNBOGGMGO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> BJLINMDIDNF = new MapField<uint, bool>();

	public const int GNHDJFKFFBF = 5;

	private FKAPKKPOBDI OGPECADBACO;

	public const int MBHHEGEGBEM = 6;

	private uint EHMDHCMFLGC;

	public const int AFDLJKJACPF = 7;

	private KDIKNDHONGM ENKHHFMNEDH;

	public const int GNCCBHEOBBO = 8;

	private static readonly MapField<uint, uint>.Codec PLANLBGCMOG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> KDGJFMJGOEK = new MapField<uint, uint>();

	public const int KAPFLDAODCJ = 9;

	private bool CFPGMINJHLJ;

	public const int LHHENFMLNFK = 10;

	private GDLIIIJNPAE EICNPDILBPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DGGJHOJAOGF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB OFCHBADIANN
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
	public MapField<uint, bool> BFGPDHILPPH => BJLINMDIDNF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKAPKKPOBDI NJBFHPBJMMG
	{
		get
		{
			return OGPECADBACO;
		}
		set
		{
			OGPECADBACO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CMBHKMFNOKG
	{
		get
		{
			return EHMDHCMFLGC;
		}
		set
		{
			EHMDHCMFLGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDIKNDHONGM JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HGAPOCFNHON => KDGJFMJGOEK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDLIIIJNPAE BEPPOLHHGGE
	{
		get
		{
			return EICNPDILBPM;
		}
		set
		{
			EICNPDILBPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DGGJHOJAOGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		BJLINMDIDNF.Add(FAGMGGJEEDO.BJLINMDIDNF);
		if (FAGMGGJEEDO.OGPECADBACO != null)
		{
			if (OGPECADBACO == null)
			{
				NJBFHPBJMMG = new FKAPKKPOBDI();
			}
			NJBFHPBJMMG.MergeFrom(FAGMGGJEEDO.NJBFHPBJMMG);
		}
		if (FAGMGGJEEDO.CMBHKMFNOKG != 0)
		{
			CMBHKMFNOKG = FAGMGGJEEDO.CMBHKMFNOKG;
		}
		if (FAGMGGJEEDO.ENKHHFMNEDH != null)
		{
			if (ENKHHFMNEDH == null)
			{
				JECALPKCGAH = new KDIKNDHONGM();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
		}
		KDGJFMJGOEK.Add(FAGMGGJEEDO.KDGJFMJGOEK);
		if (FAGMGGJEEDO.AMIMBJODCHH)
		{
			AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
		}
		if (FAGMGGJEEDO.EICNPDILBPM != null)
		{
			if (EICNPDILBPM == null)
			{
				BEPPOLHHGGE = new GDLIIIJNPAE();
			}
			BEPPOLHHGGE.MergeFrom(FAGMGGJEEDO.BEPPOLHHGGE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGGJHOJAOGF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGGJHOJAOGF(DGGJHOJAOGF FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		BJLINMDIDNF = FAGMGGJEEDO.BJLINMDIDNF.Clone();
		OGPECADBACO = ((FAGMGGJEEDO.OGPECADBACO != null) ? FAGMGGJEEDO.OGPECADBACO.Clone() : null);
		EHMDHCMFLGC = FAGMGGJEEDO.EHMDHCMFLGC;
		ENKHHFMNEDH = ((FAGMGGJEEDO.ENKHHFMNEDH != null) ? FAGMGGJEEDO.ENKHHFMNEDH.Clone() : null);
		KDGJFMJGOEK = FAGMGGJEEDO.KDGJFMJGOEK.Clone();
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		EICNPDILBPM = ((FAGMGGJEEDO.EICNPDILBPM != null) ? FAGMGGJEEDO.EICNPDILBPM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= BFGPDHILPPH.GetHashCode();
		if (OGPECADBACO != null)
		{
			num ^= NJBFHPBJMMG.GetHashCode();
		}
		if (CMBHKMFNOKG != 0)
		{
			num ^= CMBHKMFNOKG.GetHashCode();
		}
		if (ENKHHFMNEDH != null)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		num ^= HGAPOCFNHON.GetHashCode();
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (EICNPDILBPM != null)
		{
			num ^= BEPPOLHHGGE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGGJHOJAOGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!BFGPDHILPPH.Equals(FAGMGGJEEDO.BFGPDHILPPH))
		{
			return false;
		}
		if (!object.Equals(NJBFHPBJMMG, FAGMGGJEEDO.NJBFHPBJMMG))
		{
			return false;
		}
		if (CMBHKMFNOKG != FAGMGGJEEDO.CMBHKMFNOKG)
		{
			return false;
		}
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (!HGAPOCFNHON.Equals(FAGMGGJEEDO.HGAPOCFNHON))
		{
			return false;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (!object.Equals(BEPPOLHHGGE, FAGMGGJEEDO.BEPPOLHHGGE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGGJHOJAOGF()
	{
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OFCHBADIANN = (DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				BJLINMDIDNF.AddEntriesFrom(ref NJLELAOLJLP, LPCNBOGGMGO);
				break;
			case 42u:
				if (OGPECADBACO == null)
				{
					NJBFHPBJMMG = new FKAPKKPOBDI();
				}
				NJLELAOLJLP.ReadMessage(NJBFHPBJMMG);
				break;
			case 48u:
				CMBHKMFNOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (ENKHHFMNEDH == null)
				{
					JECALPKCGAH = new KDIKNDHONGM();
				}
				NJLELAOLJLP.ReadMessage(JECALPKCGAH);
				break;
			case 66u:
				KDGJFMJGOEK.AddEntriesFrom(ref NJLELAOLJLP, PLANLBGCMOG);
				break;
			case 72u:
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				if (EICNPDILBPM == null)
				{
					BEPPOLHHGGE = new GDLIIIJNPAE();
				}
				NJLELAOLJLP.ReadMessage(BEPPOLHHGGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		BJLINMDIDNF.WriteTo(ref PIDKCNDGKEF, LPCNBOGGMGO);
		if (OGPECADBACO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NJBFHPBJMMG);
		}
		if (CMBHKMFNOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CMBHKMFNOKG);
		}
		if (ENKHHFMNEDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		KDGJFMJGOEK.WriteTo(ref PIDKCNDGKEF, PLANLBGCMOG);
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (EICNPDILBPM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(BEPPOLHHGGE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGGJHOJAOGF Clone()
	{
		return new DGGJHOJAOGF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += BJLINMDIDNF.CalculateSize(LPCNBOGGMGO);
		if (OGPECADBACO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJBFHPBJMMG);
		}
		if (CMBHKMFNOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMBHKMFNOKG);
		}
		if (ENKHHFMNEDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		num += KDGJFMJGOEK.CalculateSize(PLANLBGCMOG);
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (EICNPDILBPM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEPPOLHHGGE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12430u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
