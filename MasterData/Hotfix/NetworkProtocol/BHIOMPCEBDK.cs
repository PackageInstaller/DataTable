using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BHIOMPCEBDK : IMessage<BHIOMPCEBDK>, IMessage, IEquatable<BHIOMPCEBDK>, IDeepCloneable<BHIOMPCEBDK>, IBufferMessage
{
	private static readonly MessageParser<BHIOMPCEBDK> MMNJJHHIGGP = new MessageParser<BHIOMPCEBDK>(() => new BHIOMPCEBDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJCMNFHNIKP = 1;

	private CEAEFDODDFO MAAOHANENIJ;

	public const int KNAAPMHBHDA = 2;

	private GHAIJHLMINJ LDBCLKEICOM;

	public const int LHGFICFKKLG = 3;

	private LFDNCDBCDAB GJJHHMAPPLN;

	public const int GNMNBFNMNBA = 4;

	private LFDNCDBCDAB DMMAKCABIPK;

	public const int FMOIIJMABOJ = 5;

	private LFDNCDBCDAB FFDPNEMJJPJ;

	public const int IHMMMIEBNCH = 6;

	private uint GFKDJGKEPLO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHIOMPCEBDK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAEFDODDFO AFALBEJNOGK
	{
		get
		{
			return MAAOHANENIJ;
		}
		set
		{
			MAAOHANENIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ GOKKPHDNOII
	{
		get
		{
			return LDBCLKEICOM;
		}
		set
		{
			LDBCLKEICOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB PONHBJHPIAP
	{
		get
		{
			return GJJHHMAPPLN;
		}
		set
		{
			GJJHHMAPPLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB BKHPHPEPNJJ
	{
		get
		{
			return DMMAKCABIPK;
		}
		set
		{
			DMMAKCABIPK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB OCCGECDCILC
	{
		get
		{
			return FFDPNEMJJPJ;
		}
		set
		{
			FFDPNEMJJPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDLGPGPGPIA
	{
		get
		{
			return GFKDJGKEPLO;
		}
		set
		{
			GFKDJGKEPLO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MAAOHANENIJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
		}
		if (LDBCLKEICOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOKKPHDNOII);
		}
		if (GJJHHMAPPLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PONHBJHPIAP);
		}
		if (DMMAKCABIPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BKHPHPEPNJJ);
		}
		if (FFDPNEMJJPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OCCGECDCILC);
		}
		if (GDLGPGPGPIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GDLGPGPGPIA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				if (MAAOHANENIJ == null)
				{
					AFALBEJNOGK = new CEAEFDODDFO();
				}
				NJLELAOLJLP.ReadMessage(AFALBEJNOGK);
				break;
			case 18u:
				if (LDBCLKEICOM == null)
				{
					GOKKPHDNOII = new GHAIJHLMINJ();
				}
				NJLELAOLJLP.ReadMessage(GOKKPHDNOII);
				break;
			case 26u:
				if (GJJHHMAPPLN == null)
				{
					PONHBJHPIAP = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(PONHBJHPIAP);
				break;
			case 34u:
				if (DMMAKCABIPK == null)
				{
					BKHPHPEPNJJ = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(BKHPHPEPNJJ);
				break;
			case 42u:
				if (FFDPNEMJJPJ == null)
				{
					OCCGECDCILC = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(OCCGECDCILC);
				break;
			case 48u:
				GDLGPGPGPIA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MAAOHANENIJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
		}
		if (LDBCLKEICOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOKKPHDNOII);
		}
		if (GJJHHMAPPLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PONHBJHPIAP);
		}
		if (DMMAKCABIPK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKHPHPEPNJJ);
		}
		if (FFDPNEMJJPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCCGECDCILC);
		}
		if (GDLGPGPGPIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDLGPGPGPIA);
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
	public BHIOMPCEBDK Clone()
	{
		return new BHIOMPCEBDK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BHIOMPCEBDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MAAOHANENIJ != null)
		{
			if (MAAOHANENIJ == null)
			{
				AFALBEJNOGK = new CEAEFDODDFO();
			}
			AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
		}
		if (FAGMGGJEEDO.LDBCLKEICOM != null)
		{
			if (LDBCLKEICOM == null)
			{
				GOKKPHDNOII = new GHAIJHLMINJ();
			}
			GOKKPHDNOII.MergeFrom(FAGMGGJEEDO.GOKKPHDNOII);
		}
		if (FAGMGGJEEDO.GJJHHMAPPLN != null)
		{
			if (GJJHHMAPPLN == null)
			{
				PONHBJHPIAP = new LFDNCDBCDAB();
			}
			PONHBJHPIAP.MergeFrom(FAGMGGJEEDO.PONHBJHPIAP);
		}
		if (FAGMGGJEEDO.DMMAKCABIPK != null)
		{
			if (DMMAKCABIPK == null)
			{
				BKHPHPEPNJJ = new LFDNCDBCDAB();
			}
			BKHPHPEPNJJ.MergeFrom(FAGMGGJEEDO.BKHPHPEPNJJ);
		}
		if (FAGMGGJEEDO.FFDPNEMJJPJ != null)
		{
			if (FFDPNEMJJPJ == null)
			{
				OCCGECDCILC = new LFDNCDBCDAB();
			}
			OCCGECDCILC.MergeFrom(FAGMGGJEEDO.OCCGECDCILC);
		}
		if (FAGMGGJEEDO.GDLGPGPGPIA != 0)
		{
			GDLGPGPGPIA = FAGMGGJEEDO.GDLGPGPGPIA;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHIOMPCEBDK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BHIOMPCEBDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
		{
			return false;
		}
		if (!object.Equals(GOKKPHDNOII, FAGMGGJEEDO.GOKKPHDNOII))
		{
			return false;
		}
		if (!object.Equals(PONHBJHPIAP, FAGMGGJEEDO.PONHBJHPIAP))
		{
			return false;
		}
		if (!object.Equals(BKHPHPEPNJJ, FAGMGGJEEDO.BKHPHPEPNJJ))
		{
			return false;
		}
		if (!object.Equals(OCCGECDCILC, FAGMGGJEEDO.OCCGECDCILC))
		{
			return false;
		}
		if (GDLGPGPGPIA != FAGMGGJEEDO.GDLGPGPGPIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHIOMPCEBDK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHIOMPCEBDK(BHIOMPCEBDK FAGMGGJEEDO)
		: this()
	{
		MAAOHANENIJ = ((FAGMGGJEEDO.MAAOHANENIJ != null) ? FAGMGGJEEDO.MAAOHANENIJ.Clone() : null);
		LDBCLKEICOM = ((FAGMGGJEEDO.LDBCLKEICOM != null) ? FAGMGGJEEDO.LDBCLKEICOM.Clone() : null);
		GJJHHMAPPLN = ((FAGMGGJEEDO.GJJHHMAPPLN != null) ? FAGMGGJEEDO.GJJHHMAPPLN.Clone() : null);
		DMMAKCABIPK = ((FAGMGGJEEDO.DMMAKCABIPK != null) ? FAGMGGJEEDO.DMMAKCABIPK.Clone() : null);
		FFDPNEMJJPJ = ((FAGMGGJEEDO.FFDPNEMJJPJ != null) ? FAGMGGJEEDO.FFDPNEMJJPJ.Clone() : null);
		GFKDJGKEPLO = FAGMGGJEEDO.GFKDJGKEPLO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MAAOHANENIJ != null)
		{
			num ^= AFALBEJNOGK.GetHashCode();
		}
		if (LDBCLKEICOM != null)
		{
			num ^= GOKKPHDNOII.GetHashCode();
		}
		if (GJJHHMAPPLN != null)
		{
			num ^= PONHBJHPIAP.GetHashCode();
		}
		if (DMMAKCABIPK != null)
		{
			num ^= BKHPHPEPNJJ.GetHashCode();
		}
		if (FFDPNEMJJPJ != null)
		{
			num ^= OCCGECDCILC.GetHashCode();
		}
		if (GDLGPGPGPIA != 0)
		{
			num ^= GDLGPGPGPIA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
