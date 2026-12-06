using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GBFJCKGNEJP : IMessage<GBFJCKGNEJP>, IMessage, IEquatable<GBFJCKGNEJP>, IDeepCloneable<GBFJCKGNEJP>, IBufferMessage
{
	private static readonly MessageParser<GBFJCKGNEJP> MMNJJHHIGGP = new MessageParser<GBFJCKGNEJP>(() => new GBFJCKGNEJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEKCJAGHJOM = 2;

	private static readonly MapField<uint, HJBICEPFOKJ>.Codec NDBPIFGKNCG = new MapField<uint, HJBICEPFOKJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HJBICEPFOKJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HJBICEPFOKJ> IHMGMFFGMCP = new MapField<uint, HJBICEPFOKJ>();

	public const int IJIFFMJJFNN = 3;

	private HJBICEPFOKJ IMKPIAOJHJE;

	public const int KJLKGBMNFKJ = 4;

	private bool AEKPFNBCJFN;

	public const int JMLKEGHHDFE = 5;

	private DIAACFJOICC NFIEPFHEDEK;

	public const int FLIFBGGFLLF = 7;

	private GGEAPCAFHAK KIHBDDJDDFK;

	public const int PMAAPNJJNGE = 8;

	private long OBDNOOOCDFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBFJCKGNEJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(49);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public MapField<uint, HJBICEPFOKJ> IKBMFFOAHMC => IHMGMFFGMCP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJBICEPFOKJ JLJPHCCJFEG
	{
		get
		{
			return IMKPIAOJHJE;
		}
		set
		{
			IMKPIAOJHJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JEJAFEFODEK
	{
		get
		{
			return AEKPFNBCJFN;
		}
		set
		{
			AEKPFNBCJFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DIAACFJOICC PINONLILILJ
	{
		get
		{
			return NFIEPFHEDEK;
		}
		set
		{
			NFIEPFHEDEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGEAPCAFHAK MIMMCHNFEFH
	{
		get
		{
			return KIHBDDJDDFK;
		}
		set
		{
			KIHBDDJDDFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GBFJCKGNEJP FAGMGGJEEDO)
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
		if (!IKBMFFOAHMC.Equals(FAGMGGJEEDO.IKBMFFOAHMC))
		{
			return false;
		}
		if (!object.Equals(JLJPHCCJFEG, FAGMGGJEEDO.JLJPHCCJFEG))
		{
			return false;
		}
		if (JEJAFEFODEK != FAGMGGJEEDO.JEJAFEFODEK)
		{
			return false;
		}
		if (!object.Equals(PINONLILILJ, FAGMGGJEEDO.PINONLILILJ))
		{
			return false;
		}
		if (!object.Equals(MIMMCHNFEFH, FAGMGGJEEDO.MIMMCHNFEFH))
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GBFJCKGNEJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		IHMGMFFGMCP.Add(FAGMGGJEEDO.IHMGMFFGMCP);
		if (FAGMGGJEEDO.IMKPIAOJHJE != null)
		{
			if (IMKPIAOJHJE == null)
			{
				JLJPHCCJFEG = new HJBICEPFOKJ();
			}
			JLJPHCCJFEG.MergeFrom(FAGMGGJEEDO.JLJPHCCJFEG);
		}
		if (FAGMGGJEEDO.JEJAFEFODEK)
		{
			JEJAFEFODEK = FAGMGGJEEDO.JEJAFEFODEK;
		}
		if (FAGMGGJEEDO.NFIEPFHEDEK != null)
		{
			if (NFIEPFHEDEK == null)
			{
				PINONLILILJ = new DIAACFJOICC();
			}
			PINONLILILJ.MergeFrom(FAGMGGJEEDO.PINONLILILJ);
		}
		if (FAGMGGJEEDO.KIHBDDJDDFK != null)
		{
			if (KIHBDDJDDFK == null)
			{
				MIMMCHNFEFH = new GGEAPCAFHAK();
			}
			MIMMCHNFEFH.MergeFrom(FAGMGGJEEDO.MIMMCHNFEFH);
		}
		if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
		{
			JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBFJCKGNEJP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		IHMGMFFGMCP.WriteTo(ref PIDKCNDGKEF, NDBPIFGKNCG);
		if (IMKPIAOJHJE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JLJPHCCJFEG);
		}
		if (JEJAFEFODEK)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JEJAFEFODEK);
		}
		if (NFIEPFHEDEK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PINONLILILJ);
		}
		if (KIHBDDJDDFK != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MIMMCHNFEFH);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFJCKGNEJP(GBFJCKGNEJP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHMGMFFGMCP = FAGMGGJEEDO.IHMGMFFGMCP.Clone();
		IMKPIAOJHJE = ((FAGMGGJEEDO.IMKPIAOJHJE != null) ? FAGMGGJEEDO.IMKPIAOJHJE.Clone() : null);
		AEKPFNBCJFN = FAGMGGJEEDO.AEKPFNBCJFN;
		NFIEPFHEDEK = ((FAGMGGJEEDO.NFIEPFHEDEK != null) ? FAGMGGJEEDO.NFIEPFHEDEK.Clone() : null);
		KIHBDDJDDFK = ((FAGMGGJEEDO.KIHBDDJDDFK != null) ? FAGMGGJEEDO.KIHBDDJDDFK.Clone() : null);
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= IKBMFFOAHMC.GetHashCode();
		if (IMKPIAOJHJE != null)
		{
			num ^= JLJPHCCJFEG.GetHashCode();
		}
		if (JEJAFEFODEK)
		{
			num ^= JEJAFEFODEK.GetHashCode();
		}
		if (NFIEPFHEDEK != null)
		{
			num ^= PINONLILILJ.GetHashCode();
		}
		if (KIHBDDJDDFK != null)
		{
			num ^= MIMMCHNFEFH.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBFJCKGNEJP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IHMGMFFGMCP.AddEntriesFrom(ref NJLELAOLJLP, NDBPIFGKNCG);
				break;
			case 26u:
				if (IMKPIAOJHJE == null)
				{
					JLJPHCCJFEG = new HJBICEPFOKJ();
				}
				NJLELAOLJLP.ReadMessage(JLJPHCCJFEG);
				break;
			case 32u:
				JEJAFEFODEK = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				if (NFIEPFHEDEK == null)
				{
					PINONLILILJ = new DIAACFJOICC();
				}
				NJLELAOLJLP.ReadMessage(PINONLILILJ);
				break;
			case 58u:
				if (KIHBDDJDDFK == null)
				{
					MIMMCHNFEFH = new GGEAPCAFHAK();
				}
				NJLELAOLJLP.ReadMessage(MIMMCHNFEFH);
				break;
			case 64u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFJCKGNEJP Clone()
	{
		return new GBFJCKGNEJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += IHMGMFFGMCP.CalculateSize(NDBPIFGKNCG);
		if (IMKPIAOJHJE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JLJPHCCJFEG);
		}
		if (JEJAFEFODEK)
		{
			num += 2;
		}
		if (NFIEPFHEDEK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PINONLILILJ);
		}
		if (KIHBDDJDDFK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIMMCHNFEFH);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
