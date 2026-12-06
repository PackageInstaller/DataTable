using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILCAFMFFHAN : IMessage<ILCAFMFFHAN>, IMessage, IEquatable<ILCAFMFFHAN>, IDeepCloneable<ILCAFMFFHAN>, IBufferMessage
{
	private static readonly MessageParser<ILCAFMFFHAN> MMNJJHHIGGP = new MessageParser<ILCAFMFFHAN>(() => new ILCAFMFFHAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGOJLECCMPJ = 1;

	private uint INCOHHFLCLH;

	public const int KOCCNJLNPCL = 2;

	private uint NNNIIHCNOPL;

	public const int MNKKLKEJEIL = 3;

	private long DGFMAPKNFKF;

	public const int EOHJPMDIFDG = 4;

	private long CMBOKMPOKGB;

	public const int IBJGKGDCIBN = 5;

	private static readonly FieldCodec<long> NPLLJGACMGL = FieldCodec.ForInt64(42u);

	private readonly RepeatedField<long> FPNPHKPBPBE = new RepeatedField<long>();

	public const int NEDEKFIBKDM = 6;

	private int GCACIIOCNCI;

	public const int DNIBJNIFPLD = 7;

	private uint KKAPLGKNOLN;

	public const int CLMGOGLDOIJ = 8;

	private LOFHGBGKOJO LDJKFJGCFPK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ILCAFMFFHAN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPEMOBGHGEJ
	{
		get
		{
			return INCOHHFLCLH;
		}
		set
		{
			INCOHHFLCLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PIHMBEGGOHB
	{
		get
		{
			return NNNIIHCNOPL;
		}
		set
		{
			NNNIIHCNOPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJJBPFCEBKP
	{
		get
		{
			return DGFMAPKNFKF;
		}
		set
		{
			DGFMAPKNFKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PEHDAJOKEDD
	{
		get
		{
			return CMBOKMPOKGB;
		}
		set
		{
			CMBOKMPOKGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> GLKLEFGAELL => FPNPHKPBPBE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NEOMHGFGIGK
	{
		get
		{
			return GCACIIOCNCI;
		}
		set
		{
			GCACIIOCNCI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BHJFHKNNFHO
	{
		get
		{
			return KKAPLGKNOLN;
		}
		set
		{
			KKAPLGKNOLN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOFHGBGKOJO NLNIOFKGBOH
	{
		get
		{
			return LDJKFJGCFPK;
		}
		set
		{
			LDJKFJGCFPK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILCAFMFFHAN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		if (PIHMBEGGOHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PIHMBEGGOHB);
		}
		if (BJJBPFCEBKP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(BJJBPFCEBKP);
		}
		if (PEHDAJOKEDD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(PEHDAJOKEDD);
		}
		FPNPHKPBPBE.WriteTo(ref PIDKCNDGKEF, NPLLJGACMGL);
		if (NEOMHGFGIGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NEOMHGFGIGK);
		}
		if (BHJFHKNNFHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BHJFHKNNFHO);
		}
		if (LDJKFJGCFPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(NLNIOFKGBOH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ILCAFMFFHAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		if (PIHMBEGGOHB != FAGMGGJEEDO.PIHMBEGGOHB)
		{
			return false;
		}
		if (BJJBPFCEBKP != FAGMGGJEEDO.BJJBPFCEBKP)
		{
			return false;
		}
		if (PEHDAJOKEDD != FAGMGGJEEDO.PEHDAJOKEDD)
		{
			return false;
		}
		if (!FPNPHKPBPBE.Equals(FAGMGGJEEDO.FPNPHKPBPBE))
		{
			return false;
		}
		if (NEOMHGFGIGK != FAGMGGJEEDO.NEOMHGFGIGK)
		{
			return false;
		}
		if (BHJFHKNNFHO != FAGMGGJEEDO.BHJFHKNNFHO)
		{
			return false;
		}
		if (!object.Equals(NLNIOFKGBOH, FAGMGGJEEDO.NLNIOFKGBOH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILCAFMFFHAN Clone()
	{
		return new ILCAFMFFHAN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILCAFMFFHAN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
		}
		if (PIHMBEGGOHB != 0)
		{
			num ^= PIHMBEGGOHB.GetHashCode();
		}
		if (BJJBPFCEBKP != 0L)
		{
			num ^= BJJBPFCEBKP.GetHashCode();
		}
		if (PEHDAJOKEDD != 0L)
		{
			num ^= PEHDAJOKEDD.GetHashCode();
		}
		num ^= FPNPHKPBPBE.GetHashCode();
		if (NEOMHGFGIGK != 0)
		{
			num ^= NEOMHGFGIGK.GetHashCode();
		}
		if (BHJFHKNNFHO != 0)
		{
			num ^= BHJFHKNNFHO.GetHashCode();
		}
		if (LDJKFJGCFPK != null)
		{
			num ^= NLNIOFKGBOH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILCAFMFFHAN(ILCAFMFFHAN FAGMGGJEEDO)
		: this()
	{
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		NNNIIHCNOPL = FAGMGGJEEDO.NNNIIHCNOPL;
		DGFMAPKNFKF = FAGMGGJEEDO.DGFMAPKNFKF;
		CMBOKMPOKGB = FAGMGGJEEDO.CMBOKMPOKGB;
		FPNPHKPBPBE = FAGMGGJEEDO.FPNPHKPBPBE.Clone();
		GCACIIOCNCI = FAGMGGJEEDO.GCACIIOCNCI;
		KKAPLGKNOLN = FAGMGGJEEDO.KKAPLGKNOLN;
		LDJKFJGCFPK = ((FAGMGGJEEDO.LDJKFJGCFPK != null) ? FAGMGGJEEDO.LDJKFJGCFPK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PIHMBEGGOHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJJBPFCEBKP = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				PEHDAJOKEDD = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
			case 42u:
				FPNPHKPBPBE.AddEntriesFrom(ref NJLELAOLJLP, NPLLJGACMGL);
				break;
			case 48u:
				NEOMHGFGIGK = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BHJFHKNNFHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (LDJKFJGCFPK == null)
				{
					NLNIOFKGBOH = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(NLNIOFKGBOH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		if (PIHMBEGGOHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIHMBEGGOHB);
		}
		if (BJJBPFCEBKP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJJBPFCEBKP);
		}
		if (PEHDAJOKEDD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PEHDAJOKEDD);
		}
		num += FPNPHKPBPBE.CalculateSize(NPLLJGACMGL);
		if (NEOMHGFGIGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NEOMHGFGIGK);
		}
		if (BHJFHKNNFHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHJFHKNNFHO);
		}
		if (LDJKFJGCFPK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLNIOFKGBOH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILCAFMFFHAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
		{
			JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
		}
		if (FAGMGGJEEDO.PIHMBEGGOHB != 0)
		{
			PIHMBEGGOHB = FAGMGGJEEDO.PIHMBEGGOHB;
		}
		if (FAGMGGJEEDO.BJJBPFCEBKP != 0L)
		{
			BJJBPFCEBKP = FAGMGGJEEDO.BJJBPFCEBKP;
		}
		if (FAGMGGJEEDO.PEHDAJOKEDD != 0L)
		{
			PEHDAJOKEDD = FAGMGGJEEDO.PEHDAJOKEDD;
		}
		FPNPHKPBPBE.Add(FAGMGGJEEDO.FPNPHKPBPBE);
		if (FAGMGGJEEDO.NEOMHGFGIGK != 0)
		{
			NEOMHGFGIGK = FAGMGGJEEDO.NEOMHGFGIGK;
		}
		if (FAGMGGJEEDO.BHJFHKNNFHO != 0)
		{
			BHJFHKNNFHO = FAGMGGJEEDO.BHJFHKNNFHO;
		}
		if (FAGMGGJEEDO.LDJKFJGCFPK != null)
		{
			if (LDJKFJGCFPK == null)
			{
				NLNIOFKGBOH = new LOFHGBGKOJO();
			}
			NLNIOFKGBOH.MergeFrom(FAGMGGJEEDO.NLNIOFKGBOH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
