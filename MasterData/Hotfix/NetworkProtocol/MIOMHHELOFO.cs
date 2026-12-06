using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MIOMHHELOFO : IMessage<MIOMHHELOFO>, IMessage, IEquatable<MIOMHHELOFO>, IDeepCloneable<MIOMHHELOFO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MIOMHHELOFO> MMNJJHHIGGP = new MessageParser<MIOMHHELOFO>(() => new MIOMHHELOFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KMKOAOLMOFG = 1;

	private static readonly MapField<ulong, OOBABDMOAKP>.Codec LKKFPFEOEEP = new MapField<ulong, OOBABDMOAKP>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForEnum<OOBABDMOAKP>(16u, (OOBABDMOAKP x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, (int x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, OOBABDMOAKP.None), 10u);

	private readonly MapField<ulong, OOBABDMOAKP> FMLAFIJHGAJ = new MapField<ulong, OOBABDMOAKP>();

	public const int PDAONJHPNHN = 2;

	private bool KGCNLDLIIPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MIOMHHELOFO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, OOBABDMOAKP> COFNEJPNEJO => FMLAFIJHGAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GMIACNLMPAB
	{
		get
		{
			return KGCNLDLIIPP;
		}
		set
		{
			KGCNLDLIIPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIOMHHELOFO Clone()
	{
		return new MIOMHHELOFO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIOMHHELOFO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= COFNEJPNEJO.GetHashCode();
		if (GMIACNLMPAB)
		{
			num ^= GMIACNLMPAB.GetHashCode();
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

	public uint KGGCAEPMFHB()
	{
		return 10645u;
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
				FMLAFIJHGAJ.AddEntriesFrom(ref NJLELAOLJLP, LKKFPFEOEEP);
				break;
			case 16u:
				GMIACNLMPAB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FMLAFIJHGAJ.WriteTo(ref PIDKCNDGKEF, LKKFPFEOEEP);
		if (GMIACNLMPAB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(GMIACNLMPAB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIOMHHELOFO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FMLAFIJHGAJ.CalculateSize(LKKFPFEOEEP);
		if (GMIACNLMPAB)
		{
			num += 2;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MIOMHHELOFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!COFNEJPNEJO.Equals(FAGMGGJEEDO.COFNEJPNEJO))
		{
			return false;
		}
		if (GMIACNLMPAB != FAGMGGJEEDO.GMIACNLMPAB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIOMHHELOFO(MIOMHHELOFO FAGMGGJEEDO)
		: this()
	{
		FMLAFIJHGAJ = FAGMGGJEEDO.FMLAFIJHGAJ.Clone();
		KGCNLDLIIPP = FAGMGGJEEDO.KGCNLDLIIPP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MIOMHHELOFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FMLAFIJHGAJ.Add(FAGMGGJEEDO.FMLAFIJHGAJ);
			if (FAGMGGJEEDO.GMIACNLMPAB)
			{
				GMIACNLMPAB = FAGMGGJEEDO.GMIACNLMPAB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
