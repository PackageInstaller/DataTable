using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNNOPMJGDFF : IMessage<JNNOPMJGDFF>, IMessage, IEquatable<JNNOPMJGDFF>, IDeepCloneable<JNNOPMJGDFF>, IBufferMessage
{
	private static readonly MessageParser<JNNOPMJGDFF> MMNJJHHIGGP = new MessageParser<JNNOPMJGDFF>(() => new JNNOPMJGDFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJNNHNPLHLA = 1;

	private long ANKGGAPGFMG;

	public const int BEGBLHENJHM = 2;

	private long LOFIGDBOIND;

	public const int KOCCNJLNPCL = 3;

	private uint NNNIIHCNOPL;

	public const int LGOJLECCMPJ = 4;

	private uint INCOHHFLCLH;

	public const int CLMGOGLDOIJ = 5;

	private LOFHGBGKOJO LDJKFJGCFPK;

	public const int GLAPCABMEHF = 6;

	private int CFONCAKMGDD;

	public const int IBJGKGDCIBN = 7;

	private static readonly FieldCodec<long> NPLLJGACMGL = FieldCodec.ForInt64(58u);

	private readonly RepeatedField<long> FPNPHKPBPBE = new RepeatedField<long>();

	public const int NEDEKFIBKDM = 8;

	private int GCACIIOCNCI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JNNOPMJGDFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CAMPJNBKMBB
	{
		get
		{
			return CFONCAKMGDD;
		}
		set
		{
			CFONCAKMGDD = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNNOPMJGDFF()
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
	public void MergeFrom(JNNOPMJGDFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
		{
			OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
		}
		if (FAGMGGJEEDO.AEBGIGLHENM != 0L)
		{
			AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
		}
		if (FAGMGGJEEDO.PIHMBEGGOHB != 0)
		{
			PIHMBEGGOHB = FAGMGGJEEDO.PIHMBEGGOHB;
		}
		if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
		{
			JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
		}
		if (FAGMGGJEEDO.LDJKFJGCFPK != null)
		{
			if (LDJKFJGCFPK == null)
			{
				NLNIOFKGBOH = new LOFHGBGKOJO();
			}
			NLNIOFKGBOH.MergeFrom(FAGMGGJEEDO.NLNIOFKGBOH);
		}
		if (FAGMGGJEEDO.CAMPJNBKMBB != 0)
		{
			CAMPJNBKMBB = FAGMGGJEEDO.CAMPJNBKMBB;
		}
		FPNPHKPBPBE.Add(FAGMGGJEEDO.FPNPHKPBPBE);
		if (FAGMGGJEEDO.NEOMHGFGIGK != 0)
		{
			NEOMHGFGIGK = FAGMGGJEEDO.NEOMHGFGIGK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (AEBGIGLHENM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(AEBGIGLHENM);
		}
		if (PIHMBEGGOHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PIHMBEGGOHB);
		}
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		if (LDJKFJGCFPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NLNIOFKGBOH);
		}
		if (CAMPJNBKMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(CAMPJNBKMBB);
		}
		FPNPHKPBPBE.WriteTo(ref PIDKCNDGKEF, NPLLJGACMGL);
		if (NEOMHGFGIGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(NEOMHGFGIGK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (AEBGIGLHENM != 0L)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (PIHMBEGGOHB != 0)
		{
			num ^= PIHMBEGGOHB.GetHashCode();
		}
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
		}
		if (LDJKFJGCFPK != null)
		{
			num ^= NLNIOFKGBOH.GetHashCode();
		}
		if (CAMPJNBKMBB != 0)
		{
			num ^= CAMPJNBKMBB.GetHashCode();
		}
		num ^= FPNPHKPBPBE.GetHashCode();
		if (NEOMHGFGIGK != 0)
		{
			num ^= NEOMHGFGIGK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNNOPMJGDFF Clone()
	{
		return new JNNOPMJGDFF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (AEBGIGLHENM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEBGIGLHENM);
		}
		if (PIHMBEGGOHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIHMBEGGOHB);
		}
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		if (LDJKFJGCFPK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLNIOFKGBOH);
		}
		if (CAMPJNBKMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CAMPJNBKMBB);
		}
		num += FPNPHKPBPBE.CalculateSize(NPLLJGACMGL);
		if (NEOMHGFGIGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NEOMHGFGIGK);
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
		return Equals(FAGMGGJEEDO as JNNOPMJGDFF);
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
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AEBGIGLHENM = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				PIHMBEGGOHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LDJKFJGCFPK == null)
				{
					NLNIOFKGBOH = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(NLNIOFKGBOH);
				break;
			case 48u:
				CAMPJNBKMBB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
			case 58u:
				FPNPHKPBPBE.AddEntriesFrom(ref NJLELAOLJLP, NPLLJGACMGL);
				break;
			case 64u:
				NEOMHGFGIGK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JNNOPMJGDFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (PIHMBEGGOHB != FAGMGGJEEDO.PIHMBEGGOHB)
		{
			return false;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		if (!object.Equals(NLNIOFKGBOH, FAGMGGJEEDO.NLNIOFKGBOH))
		{
			return false;
		}
		if (CAMPJNBKMBB != FAGMGGJEEDO.CAMPJNBKMBB)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNNOPMJGDFF(JNNOPMJGDFF FAGMGGJEEDO)
		: this()
	{
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		NNNIIHCNOPL = FAGMGGJEEDO.NNNIIHCNOPL;
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		LDJKFJGCFPK = ((FAGMGGJEEDO.LDJKFJGCFPK != null) ? FAGMGGJEEDO.LDJKFJGCFPK.Clone() : null);
		CFONCAKMGDD = FAGMGGJEEDO.CFONCAKMGDD;
		FPNPHKPBPBE = FAGMGGJEEDO.FPNPHKPBPBE.Clone();
		GCACIIOCNCI = FAGMGGJEEDO.GCACIIOCNCI;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
