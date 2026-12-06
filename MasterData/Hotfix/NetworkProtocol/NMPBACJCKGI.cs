using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NMPBACJCKGI : IMessage<NMPBACJCKGI>, IMessage, IEquatable<NMPBACJCKGI>, IDeepCloneable<NMPBACJCKGI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NMPBACJCKGI> MMNJJHHIGGP = new MessageParser<NMPBACJCKGI>(() => new NMPBACJCKGI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOFOOCMELHL = 1;

	private GBDDENNDLIH GBGPLEHNEID;

	public const int LDELACJEAHH = 2;

	private static readonly FieldCodec<GBDDENNDLIH> FGLHNFMDNBO = FieldCodec.ForMessage(18u, GBDDENNDLIH.IDHIIDONIOL);

	private readonly RepeatedField<GBDDENNDLIH> HCHMGIIPJAG = new RepeatedField<GBDDENNDLIH>();

	public const int HNBACMEKJNK = 3;

	private PGAKLIGGILP HEFJJNCLMCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NMPBACJCKGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GBDDENNDLIH> AINLKIFCIBG => HCHMGIIPJAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGAKLIGGILP LKFDNAABKHC
	{
		get
		{
			return HEFJJNCLMCC;
		}
		set
		{
			HEFJJNCLMCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMPBACJCKGI(NMPBACJCKGI FAGMGGJEEDO)
		: this()
	{
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		HCHMGIIPJAG = FAGMGGJEEDO.HCHMGIIPJAG.Clone();
		HEFJJNCLMCC = ((FAGMGGJEEDO.HEFJJNCLMCC != null) ? FAGMGGJEEDO.HEFJJNCLMCC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		HCHMGIIPJAG.WriteTo(ref PIDKCNDGKEF, FGLHNFMDNBO);
		if (HEFJJNCLMCC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LKFDNAABKHC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20006u;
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
				if (GBGPLEHNEID == null)
				{
					NEPGIDBICHN = new GBDDENNDLIH();
				}
				NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
				break;
			case 18u:
				HCHMGIIPJAG.AddEntriesFrom(ref NJLELAOLJLP, FGLHNFMDNBO);
				break;
			case 26u:
				if (HEFJJNCLMCC == null)
				{
					LKFDNAABKHC = new PGAKLIGGILP();
				}
				NJLELAOLJLP.ReadMessage(LKFDNAABKHC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		num ^= HCHMGIIPJAG.GetHashCode();
		if (HEFJJNCLMCC != null)
		{
			num ^= LKFDNAABKHC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		num += HCHMGIIPJAG.CalculateSize(FGLHNFMDNBO);
		if (HEFJJNCLMCC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKFDNAABKHC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMPBACJCKGI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMPBACJCKGI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMPBACJCKGI Clone()
	{
		return new NMPBACJCKGI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMPBACJCKGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new GBDDENNDLIH();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		HCHMGIIPJAG.Add(FAGMGGJEEDO.HCHMGIIPJAG);
		if (FAGMGGJEEDO.HEFJJNCLMCC != null)
		{
			if (HEFJJNCLMCC == null)
			{
				LKFDNAABKHC = new PGAKLIGGILP();
			}
			LKFDNAABKHC.MergeFrom(FAGMGGJEEDO.LKFDNAABKHC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMPBACJCKGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!HCHMGIIPJAG.Equals(FAGMGGJEEDO.HCHMGIIPJAG))
		{
			return false;
		}
		if (!object.Equals(LKFDNAABKHC, FAGMGGJEEDO.LKFDNAABKHC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
