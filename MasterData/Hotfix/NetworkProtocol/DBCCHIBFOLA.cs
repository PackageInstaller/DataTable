using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DBCCHIBFOLA : IMessage<DBCCHIBFOLA>, IMessage, IEquatable<DBCCHIBFOLA>, IDeepCloneable<DBCCHIBFOLA>, IBufferMessage
{
	private static readonly MessageParser<DBCCHIBFOLA> MMNJJHHIGGP = new MessageParser<DBCCHIBFOLA>(() => new DBCCHIBFOLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int OHDLDDKACKN = 2;

	private uint OHEKKFEFIIN;

	public const int JHNFLJGMLJN = 3;

	private ulong OCCELBOOKHD;

	public const int CDEHDEOMHNM = 4;

	private uint CDLKLCJEHHH;

	public const int CMCCFDCPPBE = 5;

	private uint JMGIEHICMJF;

	public const int LGJGEALGIBK = 6;

	private uint JCGGNJMJEHE;

	public const int PIKJOAILDHG = 7;

	private string EHDNDPIMJFL = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DBCCHIBFOLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(74);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MNOHFKKNAJA
	{
		get
		{
			return CDLKLCJEHHH;
		}
		set
		{
			CDLKLCJEHHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCOMDIFMKLO
	{
		get
		{
			return JMGIEHICMJF;
		}
		set
		{
			JMGIEHICMJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string AHMKIAGEKKO
	{
		get
		{
			return EHDNDPIMJFL;
		}
		set
		{
			EHDNDPIMJFL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DBCCHIBFOLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (MNOHFKKNAJA != FAGMGGJEEDO.MNOHFKKNAJA)
		{
			return false;
		}
		if (NCOMDIFMKLO != FAGMGGJEEDO.NCOMDIFMKLO)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (AHMKIAGEKKO != FAGMGGJEEDO.AHMKIAGEKKO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBCCHIBFOLA Clone()
	{
		return new DBCCHIBFOLA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(FHGFCABIMMN);
		}
		if (MNOHFKKNAJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MNOHFKKNAJA);
		}
		if (NCOMDIFMKLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NCOMDIFMKLO);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (AHMKIAGEKKO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AHMKIAGEKKO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHGFCABIMMN != 0L)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (MNOHFKKNAJA != 0)
		{
			num ^= MNOHFKKNAJA.GetHashCode();
		}
		if (NCOMDIFMKLO != 0)
		{
			num ^= NCOMDIFMKLO.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (AHMKIAGEKKO.Length != 0)
		{
			num ^= AHMKIAGEKKO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FHGFCABIMMN);
		}
		if (MNOHFKKNAJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNOHFKKNAJA);
		}
		if (NCOMDIFMKLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOMDIFMKLO);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (AHMKIAGEKKO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHMKIAGEKKO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBCCHIBFOLA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DBCCHIBFOLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0L)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.MNOHFKKNAJA != 0)
			{
				MNOHFKKNAJA = FAGMGGJEEDO.MNOHFKKNAJA;
			}
			if (FAGMGGJEEDO.NCOMDIFMKLO != 0)
			{
				NCOMDIFMKLO = FAGMGGJEEDO.NCOMDIFMKLO;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.AHMKIAGEKKO.Length != 0)
			{
				AHMKIAGEKKO = FAGMGGJEEDO.AHMKIAGEKKO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBCCHIBFOLA(DBCCHIBFOLA FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		CDLKLCJEHHH = FAGMGGJEEDO.CDLKLCJEHHH;
		JMGIEHICMJF = FAGMGGJEEDO.JMGIEHICMJF;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		EHDNDPIMJFL = FAGMGGJEEDO.EHDNDPIMJFL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBCCHIBFOLA()
	{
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				MNOHFKKNAJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NCOMDIFMKLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AHMKIAGEKKO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
