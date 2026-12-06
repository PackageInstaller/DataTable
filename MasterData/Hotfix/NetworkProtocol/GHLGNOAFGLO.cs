using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHLGNOAFGLO : IMessage<GHLGNOAFGLO>, IMessage, IEquatable<GHLGNOAFGLO>, IDeepCloneable<GHLGNOAFGLO>, IBufferMessage
{
	private static readonly MessageParser<GHLGNOAFGLO> MMNJJHHIGGP = new MessageParser<GHLGNOAFGLO>(() => new GHLGNOAFGLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKOGKOHIKOL = 1;

	private static readonly MapField<uint, uint>.Codec BJGOJHJDEDJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> AAMBJCCDHAK = new MapField<uint, uint>();

	public const int BBNEFFIGHID = 2;

	private uint BEHLCBFKKAP;

	public const int COGAJPJKOAG = 3;

	private long PBFHCHMOKFJ;

	public const int LOPNLILJPMM = 4;

	private long CBABNPBIJBO;

	public const int HPGEMLICBKA = 5;

	private ulong PHFOHHDLABG;

	public const int KDEIJNKCNKO = 6;

	private static readonly MapField<uint, uint>.Codec EDJDOLPHEBL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> OOIDMPACKCM = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHLGNOAFGLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AHAJGMLIJFK => AAMBJCCDHAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FLJIBJPOFDB
	{
		get
		{
			return BEHLCBFKKAP;
		}
		set
		{
			BEHLCBFKKAP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long NFNDEIHEOBD
	{
		get
		{
			return PBFHCHMOKFJ;
		}
		set
		{
			PBFHCHMOKFJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PDAOBNLELPN
	{
		get
		{
			return CBABNPBIJBO;
		}
		set
		{
			CBABNPBIJBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IAPGEFJKMMO
	{
		get
		{
			return PHFOHHDLABG;
		}
		set
		{
			PHFOHHDLABG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GFHJEIOIFIH => OOIDMPACKCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHLGNOAFGLO Clone()
	{
		return new GHLGNOAFGLO(this);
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
			case 10u:
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
				break;
			case 16u:
				FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFNDEIHEOBD = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				PDAOBNLELPN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				IAPGEFJKMMO = NJLELAOLJLP.ReadUInt64();
				break;
			case 50u:
				OOIDMPACKCM.AddEntriesFrom(ref NJLELAOLJLP, EDJDOLPHEBL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHLGNOAFGLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
			{
				FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
			}
			if (FAGMGGJEEDO.NFNDEIHEOBD != 0L)
			{
				NFNDEIHEOBD = FAGMGGJEEDO.NFNDEIHEOBD;
			}
			if (FAGMGGJEEDO.PDAOBNLELPN != 0L)
			{
				PDAOBNLELPN = FAGMGGJEEDO.PDAOBNLELPN;
			}
			if (FAGMGGJEEDO.IAPGEFJKMMO != 0L)
			{
				IAPGEFJKMMO = FAGMGGJEEDO.IAPGEFJKMMO;
			}
			OOIDMPACKCM.Add(FAGMGGJEEDO.OOIDMPACKCM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		if (FLJIBJPOFDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
		}
		if (NFNDEIHEOBD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NFNDEIHEOBD);
		}
		if (PDAOBNLELPN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PDAOBNLELPN);
		}
		if (IAPGEFJKMMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAPGEFJKMMO);
		}
		num += OOIDMPACKCM.CalculateSize(EDJDOLPHEBL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHLGNOAFGLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
		{
			return false;
		}
		if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
		{
			return false;
		}
		if (NFNDEIHEOBD != FAGMGGJEEDO.NFNDEIHEOBD)
		{
			return false;
		}
		if (PDAOBNLELPN != FAGMGGJEEDO.PDAOBNLELPN)
		{
			return false;
		}
		if (IAPGEFJKMMO != FAGMGGJEEDO.IAPGEFJKMMO)
		{
			return false;
		}
		if (!GFHJEIOIFIH.Equals(FAGMGGJEEDO.GFHJEIOIFIH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHLGNOAFGLO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHLGNOAFGLO(GHLGNOAFGLO FAGMGGJEEDO)
		: this()
	{
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
		PBFHCHMOKFJ = FAGMGGJEEDO.PBFHCHMOKFJ;
		CBABNPBIJBO = FAGMGGJEEDO.CBABNPBIJBO;
		PHFOHHDLABG = FAGMGGJEEDO.PHFOHHDLABG;
		OOIDMPACKCM = FAGMGGJEEDO.OOIDMPACKCM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AHAJGMLIJFK.GetHashCode();
		if (FLJIBJPOFDB != 0)
		{
			num ^= FLJIBJPOFDB.GetHashCode();
		}
		if (NFNDEIHEOBD != 0L)
		{
			num ^= NFNDEIHEOBD.GetHashCode();
		}
		if (PDAOBNLELPN != 0L)
		{
			num ^= PDAOBNLELPN.GetHashCode();
		}
		if (IAPGEFJKMMO != 0L)
		{
			num ^= IAPGEFJKMMO.GetHashCode();
		}
		num ^= GFHJEIOIFIH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		if (FLJIBJPOFDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
		}
		if (NFNDEIHEOBD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(NFNDEIHEOBD);
		}
		if (PDAOBNLELPN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(PDAOBNLELPN);
		}
		if (IAPGEFJKMMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(IAPGEFJKMMO);
		}
		OOIDMPACKCM.WriteTo(ref PIDKCNDGKEF, EDJDOLPHEBL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHLGNOAFGLO);
	}
}
