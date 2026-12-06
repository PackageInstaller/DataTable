using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DDEHPPENKLP : IMessage<DDEHPPENKLP>, IMessage, IEquatable<DDEHPPENKLP>, IDeepCloneable<DDEHPPENKLP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DDEHPPENKLP> MMNJJHHIGGP = new MessageParser<DDEHPPENKLP>(() => new DDEHPPENKLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private static readonly FieldCodec<CAEGLBFAMDG> PJAAOMFFJAN = FieldCodec.ForMessage(10u, CAEGLBFAMDG.IDHIIDONIOL);

	private readonly RepeatedField<CAEGLBFAMDG> CEKLNLFLDNM = new RepeatedField<CAEGLBFAMDG>();

	public const int HKDGDFGDDNP = 2;

	private KLEEELOBOAA NOGOFIHBMNO;

	public const int OOHHPNGMAJH = 3;

	private EKHCLENGFCL EKCPKCLHPOP;

	public const int HNBACMEKJNK = 4;

	private PGAKLIGGILP HEFJJNCLMCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DDEHPPENKLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CAEGLBFAMDG> ELNACDAMPEL => CEKLNLFLDNM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLEEELOBOAA ACDBIDFPPPC
	{
		get
		{
			return NOGOFIHBMNO;
		}
		set
		{
			NOGOFIHBMNO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKHCLENGFCL OCNCJAOJOKJ
	{
		get
		{
			return EKCPKCLHPOP;
		}
		set
		{
			EKCPKCLHPOP = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DDEHPPENKLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CEKLNLFLDNM.Equals(FAGMGGJEEDO.CEKLNLFLDNM))
		{
			return false;
		}
		if (!object.Equals(ACDBIDFPPPC, FAGMGGJEEDO.ACDBIDFPPPC))
		{
			return false;
		}
		if (!object.Equals(OCNCJAOJOKJ, FAGMGGJEEDO.OCNCJAOJOKJ))
		{
			return false;
		}
		if (!object.Equals(LKFDNAABKHC, FAGMGGJEEDO.LKFDNAABKHC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 20001u;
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
		num += CEKLNLFLDNM.CalculateSize(PJAAOMFFJAN);
		if (NOGOFIHBMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDBIDFPPPC);
		}
		if (EKCPKCLHPOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCNCJAOJOKJ);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDEHPPENKLP Clone()
	{
		return new DDEHPPENKLP(this);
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
				CEKLNLFLDNM.AddEntriesFrom(ref NJLELAOLJLP, PJAAOMFFJAN);
				break;
			case 18u:
				if (NOGOFIHBMNO == null)
				{
					ACDBIDFPPPC = new KLEEELOBOAA();
				}
				NJLELAOLJLP.ReadMessage(ACDBIDFPPPC);
				break;
			case 26u:
				if (EKCPKCLHPOP == null)
				{
					OCNCJAOJOKJ = new EKHCLENGFCL();
				}
				NJLELAOLJLP.ReadMessage(OCNCJAOJOKJ);
				break;
			case 34u:
				if (HEFJJNCLMCC == null)
				{
					LKFDNAABKHC = new PGAKLIGGILP();
				}
				NJLELAOLJLP.ReadMessage(LKFDNAABKHC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDEHPPENKLP(DDEHPPENKLP FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = FAGMGGJEEDO.CEKLNLFLDNM.Clone();
		NOGOFIHBMNO = ((FAGMGGJEEDO.NOGOFIHBMNO != null) ? FAGMGGJEEDO.NOGOFIHBMNO.Clone() : null);
		EKCPKCLHPOP = ((FAGMGGJEEDO.EKCPKCLHPOP != null) ? FAGMGGJEEDO.EKCPKCLHPOP.Clone() : null);
		HEFJJNCLMCC = ((FAGMGGJEEDO.HEFJJNCLMCC != null) ? FAGMGGJEEDO.HEFJJNCLMCC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CEKLNLFLDNM.GetHashCode();
		if (NOGOFIHBMNO != null)
		{
			num ^= ACDBIDFPPPC.GetHashCode();
		}
		if (EKCPKCLHPOP != null)
		{
			num ^= OCNCJAOJOKJ.GetHashCode();
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CEKLNLFLDNM.WriteTo(ref PIDKCNDGKEF, PJAAOMFFJAN);
		if (NOGOFIHBMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACDBIDFPPPC);
		}
		if (EKCPKCLHPOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OCNCJAOJOKJ);
		}
		if (HEFJJNCLMCC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LKFDNAABKHC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DDEHPPENKLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CEKLNLFLDNM.Add(FAGMGGJEEDO.CEKLNLFLDNM);
		if (FAGMGGJEEDO.NOGOFIHBMNO != null)
		{
			if (NOGOFIHBMNO == null)
			{
				ACDBIDFPPPC = new KLEEELOBOAA();
			}
			ACDBIDFPPPC.MergeFrom(FAGMGGJEEDO.ACDBIDFPPPC);
		}
		if (FAGMGGJEEDO.EKCPKCLHPOP != null)
		{
			if (EKCPKCLHPOP == null)
			{
				OCNCJAOJOKJ = new EKHCLENGFCL();
			}
			OCNCJAOJOKJ.MergeFrom(FAGMGGJEEDO.OCNCJAOJOKJ);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDEHPPENKLP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDEHPPENKLP()
	{
	}
}
