using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PGCEMCDNEJI : IMessage<PGCEMCDNEJI>, IMessage, IEquatable<PGCEMCDNEJI>, IDeepCloneable<PGCEMCDNEJI>, IBufferMessage
{
	public enum FKKEDJAHCGL
	{
		None = 0,
		WeaponModDisplay = 11
	}

	private static readonly MessageParser<PGCEMCDNEJI> MMNJJHHIGGP = new MessageParser<PGCEMCDNEJI>(() => new PGCEMCDNEJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int DMBLANODMLL = 2;

	private uint AKOBLLEIPPI;

	public const int KAPGENNIIPO = 6;

	private ulong MCNGHOBBCJC;

	public const int LIFGJHJNJCE = 7;

	private uint CMKNLFAEBFL;

	public const int DBLAPMDKIKK = 4;

	private static readonly MapField<uint, uint>.Codec JIBGPFIBAPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> JGLOIAOLKIN = new MapField<uint, uint>();

	public const int NFGDFGKACEH = 8;

	private static readonly MapField<uint, uint>.Codec KNKEHJJFDFI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> OFGCJPFHKHK = new MapField<uint, uint>();

	public const int PNAEEEENILM = 9;

	private bool JKFJDHGCFOE;

	public const int GEGNOOAIBOG = 10;

	private CKDAPIHINHK KHEBCFPNJKE;

	public const int JKPDBBIOPFH = 11;

	private object HOCKDKFFJPD;

	private FKKEDJAHCGL PDEJOLNNIOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PGCEMCDNEJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DADPFNOEOJC
	{
		get
		{
			return MCNGHOBBCJC;
		}
		set
		{
			MCNGHOBBCJC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MDDFBDBEDLO
	{
		get
		{
			return CMKNLFAEBFL;
		}
		set
		{
			CMKNLFAEBFL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MHKEFAALEGD => JGLOIAOLKIN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> EMFJIGCCBJK => OFGCJPFHKHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LIEJIFELFGJ
	{
		get
		{
			return JKFJDHGCFOE;
		}
		set
		{
			JKFJDHGCFOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKDAPIHINHK HAJIHOIOLEO
	{
		get
		{
			return KHEBCFPNJKE;
		}
		set
		{
			KHEBCFPNJKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFNALMNFLFF INGCEHCDNBL
	{
		get
		{
			if (PDEJOLNNIOF != FKKEDJAHCGL.WeaponModDisplay)
			{
				return null;
			}
			return (FFNALMNFLFF)HOCKDKFFJPD;
		}
		set
		{
			HOCKDKFFJPD = value;
			PDEJOLNNIOF = ((value != null) ? FKKEDJAHCGL.WeaponModDisplay : FKKEDJAHCGL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKKEDJAHCGL NPIHHIAPBAI => PDEJOLNNIOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGCEMCDNEJI FAGMGGJEEDO)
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
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (DADPFNOEOJC != FAGMGGJEEDO.DADPFNOEOJC)
		{
			return false;
		}
		if (MDDFBDBEDLO != FAGMGGJEEDO.MDDFBDBEDLO)
		{
			return false;
		}
		if (!MHKEFAALEGD.Equals(FAGMGGJEEDO.MHKEFAALEGD))
		{
			return false;
		}
		if (!EMFJIGCCBJK.Equals(FAGMGGJEEDO.EMFJIGCCBJK))
		{
			return false;
		}
		if (LIEJIFELFGJ != FAGMGGJEEDO.LIEJIFELFGJ)
		{
			return false;
		}
		if (HAJIHOIOLEO != FAGMGGJEEDO.HAJIHOIOLEO)
		{
			return false;
		}
		if (!object.Equals(INGCEHCDNBL, FAGMGGJEEDO.INGCEHCDNBL))
		{
			return false;
		}
		if (NPIHHIAPBAI != FAGMGGJEEDO.NPIHHIAPBAI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void GEBNONLPMDC()
	{
		PDEJOLNNIOF = FKKEDJAHCGL.None;
		HOCKDKFFJPD = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGCEMCDNEJI Clone()
	{
		return new PGCEMCDNEJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PGCEMCDNEJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.MBDABOECGJH != 0)
		{
			MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
		}
		if (FAGMGGJEEDO.DADPFNOEOJC != 0L)
		{
			DADPFNOEOJC = FAGMGGJEEDO.DADPFNOEOJC;
		}
		if (FAGMGGJEEDO.MDDFBDBEDLO != 0)
		{
			MDDFBDBEDLO = FAGMGGJEEDO.MDDFBDBEDLO;
		}
		JGLOIAOLKIN.Add(FAGMGGJEEDO.JGLOIAOLKIN);
		OFGCJPFHKHK.Add(FAGMGGJEEDO.OFGCJPFHKHK);
		if (FAGMGGJEEDO.LIEJIFELFGJ)
		{
			LIEJIFELFGJ = FAGMGGJEEDO.LIEJIFELFGJ;
		}
		if (FAGMGGJEEDO.HAJIHOIOLEO != CKDAPIHINHK.NoneNull)
		{
			HAJIHOIOLEO = FAGMGGJEEDO.HAJIHOIOLEO;
		}
		FKKEDJAHCGL fKKEDJAHCGL = FAGMGGJEEDO.NPIHHIAPBAI;
		if (fKKEDJAHCGL == FKKEDJAHCGL.WeaponModDisplay)
		{
			if (INGCEHCDNBL == null)
			{
				INGCEHCDNBL = new FFNALMNFLFF();
			}
			INGCEHCDNBL.MergeFrom(FAGMGGJEEDO.INGCEHCDNBL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JGLOIAOLKIN.AddEntriesFrom(ref NJLELAOLJLP, JIBGPFIBAPI);
				break;
			case 48u:
				DADPFNOEOJC = NJLELAOLJLP.ReadUInt64();
				break;
			case 56u:
				MDDFBDBEDLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				OFGCJPFHKHK.AddEntriesFrom(ref NJLELAOLJLP, KNKEHJJFDFI);
				break;
			case 72u:
				LIEJIFELFGJ = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				HAJIHOIOLEO = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 90u:
			{
				FFNALMNFLFF fFNALMNFLFF = new FFNALMNFLFF();
				if (PDEJOLNNIOF == FKKEDJAHCGL.WeaponModDisplay)
				{
					fFNALMNFLFF.MergeFrom(INGCEHCDNBL);
				}
				NJLELAOLJLP.ReadMessage(fFNALMNFLFF);
				INGCEHCDNBL = fFNALMNFLFF;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGCEMCDNEJI(PGCEMCDNEJI FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		MCNGHOBBCJC = FAGMGGJEEDO.MCNGHOBBCJC;
		CMKNLFAEBFL = FAGMGGJEEDO.CMKNLFAEBFL;
		JGLOIAOLKIN = FAGMGGJEEDO.JGLOIAOLKIN.Clone();
		OFGCJPFHKHK = FAGMGGJEEDO.OFGCJPFHKHK.Clone();
		JKFJDHGCFOE = FAGMGGJEEDO.JKFJDHGCFOE;
		KHEBCFPNJKE = FAGMGGJEEDO.KHEBCFPNJKE;
		FKKEDJAHCGL fKKEDJAHCGL = FAGMGGJEEDO.NPIHHIAPBAI;
		if (fKKEDJAHCGL == FKKEDJAHCGL.WeaponModDisplay)
		{
			INGCEHCDNBL = FAGMGGJEEDO.INGCEHCDNBL.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGCEMCDNEJI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		JGLOIAOLKIN.WriteTo(ref PIDKCNDGKEF, JIBGPFIBAPI);
		if (DADPFNOEOJC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(DADPFNOEOJC);
		}
		if (MDDFBDBEDLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MDDFBDBEDLO);
		}
		OFGCJPFHKHK.WriteTo(ref PIDKCNDGKEF, KNKEHJJFDFI);
		if (LIEJIFELFGJ)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(LIEJIFELFGJ);
		}
		if (HAJIHOIOLEO != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteEnum((int)HAJIHOIOLEO);
		}
		if (PDEJOLNNIOF == FKKEDJAHCGL.WeaponModDisplay)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(INGCEHCDNBL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (DADPFNOEOJC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DADPFNOEOJC);
		}
		if (MDDFBDBEDLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDDFBDBEDLO);
		}
		num += JGLOIAOLKIN.CalculateSize(JIBGPFIBAPI);
		num += OFGCJPFHKHK.CalculateSize(KNKEHJJFDFI);
		if (LIEJIFELFGJ)
		{
			num += 2;
		}
		if (HAJIHOIOLEO != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HAJIHOIOLEO);
		}
		if (PDEJOLNNIOF == FKKEDJAHCGL.WeaponModDisplay)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(INGCEHCDNBL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (DADPFNOEOJC != 0L)
		{
			num ^= DADPFNOEOJC.GetHashCode();
		}
		if (MDDFBDBEDLO != 0)
		{
			num ^= MDDFBDBEDLO.GetHashCode();
		}
		num ^= MHKEFAALEGD.GetHashCode();
		num ^= EMFJIGCCBJK.GetHashCode();
		if (LIEJIFELFGJ)
		{
			num ^= LIEJIFELFGJ.GetHashCode();
		}
		if (HAJIHOIOLEO != CKDAPIHINHK.NoneNull)
		{
			num ^= HAJIHOIOLEO.GetHashCode();
		}
		if (PDEJOLNNIOF == FKKEDJAHCGL.WeaponModDisplay)
		{
			num ^= INGCEHCDNBL.GetHashCode();
		}
		num ^= (int)PDEJOLNNIOF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGCEMCDNEJI);
	}
}
