using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BJNLPKGGEOM : IMessage<BJNLPKGGEOM>, IMessage, IEquatable<BJNLPKGGEOM>, IDeepCloneable<BJNLPKGGEOM>, IBufferMessage
{
	private static readonly MessageParser<BJNLPKGGEOM> MMNJJHHIGGP = new MessageParser<BJNLPKGGEOM>(() => new BJNLPKGGEOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDELAJOIECE = 1;

	private MJEBCMLAACJ BFPNPOCNICF;

	public const int NOFOOCMELHL = 2;

	private static readonly FieldCodec<GDLKHMMGMAF> GEKGLGKHGBI = FieldCodec.ForMessage(18u, GDLKHMMGMAF.IDHIIDONIOL);

	private readonly RepeatedField<GDLKHMMGMAF> GBGPLEHNEID = new RepeatedField<GDLKHMMGMAF>();

	public const int JKDIFLCEFCE = 3;

	private JJELOGJDPAI AJCAOLCPKLJ;

	public const int FICDMFOMPHF = 4;

	private static readonly FieldCodec<IDNLGCBHJKI> GLDBOELFAOH = FieldCodec.ForMessage(34u, IDNLGCBHJKI.IDHIIDONIOL);

	private readonly RepeatedField<IDNLGCBHJKI> FJMLFEMHABN = new RepeatedField<IDNLGCBHJKI>();

	public const int BIEOJOFPEEH = 5;

	private static readonly FieldCodec<NCPCFPEHFOC> MHMDCOCEGBC = FieldCodec.ForMessage(42u, NCPCFPEHFOC.IDHIIDONIOL);

	private readonly RepeatedField<NCPCFPEHFOC> MJOHDLJGANJ = new RepeatedField<NCPCFPEHFOC>();

	public const int GHIFMDKICNB = 6;

	private uint NEBEOEIEGAI;

	public const int ECBIMOJHMNE = 7;

	private static readonly FieldCodec<EOABJIMPKEG> KDCJOPMOKNL = FieldCodec.ForMessage(58u, EOABJIMPKEG.IDHIIDONIOL);

	private readonly RepeatedField<EOABJIMPKEG> DFHMFJJMENH = new RepeatedField<EOABJIMPKEG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJNLPKGGEOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJEBCMLAACJ FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GDLKHMMGMAF> NEPGIDBICHN => GBGPLEHNEID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJELOGJDPAI BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IDNLGCBHJKI> BMFAOGJCOKA => FJMLFEMHABN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NCPCFPEHFOC> DIKIAIPKKEG => MJOHDLJGANJ;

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
	public RepeatedField<EOABJIMPKEG> MOFKHPNFFMO => DFHMFJJMENH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJNLPKGGEOM(BJNLPKGGEOM FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		GBGPLEHNEID = FAGMGGJEEDO.GBGPLEHNEID.Clone();
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		DFHMFJJMENH = FAGMGGJEEDO.DFHMFJJMENH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJNLPKGGEOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		GBGPLEHNEID.WriteTo(ref PIDKCNDGKEF, GEKGLGKHGBI);
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
		}
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, GLDBOELFAOH);
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		DFHMFJJMENH.WriteTo(ref PIDKCNDGKEF, KDCJOPMOKNL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNLPKGGEOM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BJNLPKGGEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new MJEBCMLAACJ();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		GBGPLEHNEID.Add(FAGMGGJEEDO.GBGPLEHNEID);
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new JJELOGJDPAI();
			}
			BDFOCHGIHLA.MergeFrom(FAGMGGJEEDO.BDFOCHGIHLA);
		}
		FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
		MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		DFHMFJJMENH.Add(FAGMGGJEEDO.DFHMFJJMENH);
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
			case 10u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new MJEBCMLAACJ();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 18u:
				GBGPLEHNEID.AddEntriesFrom(ref NJLELAOLJLP, GEKGLGKHGBI);
				break;
			case 26u:
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new JJELOGJDPAI();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
				break;
			case 34u:
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, GLDBOELFAOH);
				break;
			case 42u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 48u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				DFHMFJJMENH.AddEntriesFrom(ref NJLELAOLJLP, KDCJOPMOKNL);
				break;
			}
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
	public int CalculateSize()
	{
		int num = 0;
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		num += GBGPLEHNEID.CalculateSize(GEKGLGKHGBI);
		if (AJCAOLCPKLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDFOCHGIHLA);
		}
		num += FJMLFEMHABN.CalculateSize(GLDBOELFAOH);
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += DFHMFJJMENH.CalculateSize(KDCJOPMOKNL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNLPKGGEOM Clone()
	{
		return new BJNLPKGGEOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BJNLPKGGEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!GBGPLEHNEID.Equals(FAGMGGJEEDO.GBGPLEHNEID))
		{
			return false;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		if (!FJMLFEMHABN.Equals(FAGMGGJEEDO.FJMLFEMHABN))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!DFHMFJJMENH.Equals(FAGMGGJEEDO.DFHMFJJMENH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		num ^= GBGPLEHNEID.GetHashCode();
		if (AJCAOLCPKLJ != null)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		num ^= FJMLFEMHABN.GetHashCode();
		num ^= MJOHDLJGANJ.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= DFHMFJJMENH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
