using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FDJDLPLGJKP : IMessage<FDJDLPLGJKP>, IMessage, IEquatable<FDJDLPLGJKP>, IDeepCloneable<FDJDLPLGJKP>, IBufferMessage
{
	private static readonly MessageParser<FDJDLPLGJKP> MMNJJHHIGGP = new MessageParser<FDJDLPLGJKP>(() => new FDJDLPLGJKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int LBFGLHDLFJN = 2;

	private uint KPAODFBNDGJ;

	public const int AFGMHBGNJGJ = 3;

	private static readonly FieldCodec<BNDOBNBJFBP> DBKPEEBAODP = FieldCodec.ForMessage(26u, BNDOBNBJFBP.IDHIIDONIOL);

	private readonly RepeatedField<BNDOBNBJFBP> PFKMENHJJGC = new RepeatedField<BNDOBNBJFBP>();

	public const int DGOCCNLBPGP = 4;

	private uint DBOINIHFMBO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FDJDLPLGJKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LLBBONIKJLL
	{
		get
		{
			return KPAODFBNDGJ;
		}
		set
		{
			KPAODFBNDGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BNDOBNBJFBP> GPHDCFACILF => PFKMENHJJGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ADJDPDAMJCP
	{
		get
		{
			return DBOINIHFMBO;
		}
		set
		{
			DBOINIHFMBO = value;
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
	public FDJDLPLGJKP(FDJDLPLGJKP FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		KPAODFBNDGJ = FAGMGGJEEDO.KPAODFBNDGJ;
		PFKMENHJJGC = FAGMGGJEEDO.PFKMENHJJGC.Clone();
		DBOINIHFMBO = FAGMGGJEEDO.DBOINIHFMBO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FDJDLPLGJKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (LLBBONIKJLL != FAGMGGJEEDO.LLBBONIKJLL)
		{
			return false;
		}
		if (!PFKMENHJJGC.Equals(FAGMGGJEEDO.PFKMENHJJGC))
		{
			return false;
		}
		if (ADJDPDAMJCP != FAGMGGJEEDO.ADJDPDAMJCP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (LLBBONIKJLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLBBONIKJLL);
		}
		num += PFKMENHJJGC.CalculateSize(DBKPEEBAODP);
		if (ADJDPDAMJCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADJDPDAMJCP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LLBBONIKJLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PFKMENHJJGC.AddEntriesFrom(ref NJLELAOLJLP, DBKPEEBAODP);
				break;
			case 32u:
				ADJDPDAMJCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDJDLPLGJKP Clone()
	{
		return new FDJDLPLGJKP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDJDLPLGJKP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (LLBBONIKJLL != 0)
		{
			num ^= LLBBONIKJLL.GetHashCode();
		}
		num ^= PFKMENHJJGC.GetHashCode();
		if (ADJDPDAMJCP != 0)
		{
			num ^= ADJDPDAMJCP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (LLBBONIKJLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LLBBONIKJLL);
		}
		PFKMENHJJGC.WriteTo(ref PIDKCNDGKEF, DBKPEEBAODP);
		if (ADJDPDAMJCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ADJDPDAMJCP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FDJDLPLGJKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.LLBBONIKJLL != 0)
			{
				LLBBONIKJLL = FAGMGGJEEDO.LLBBONIKJLL;
			}
			PFKMENHJJGC.Add(FAGMGGJEEDO.PFKMENHJJGC);
			if (FAGMGGJEEDO.ADJDPDAMJCP != 0)
			{
				ADJDPDAMJCP = FAGMGGJEEDO.ADJDPDAMJCP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDJDLPLGJKP);
	}
}
