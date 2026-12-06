using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLBEMMDEIPL : IMessage<NLBEMMDEIPL>, IMessage, IEquatable<NLBEMMDEIPL>, IDeepCloneable<NLBEMMDEIPL>, IBufferMessage
{
	private static readonly MessageParser<NLBEMMDEIPL> MMNJJHHIGGP = new MessageParser<NLBEMMDEIPL>(() => new NLBEMMDEIPL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PCNEDOENKHE = 1;

	private uint GCMBJGNLBAE;

	public const int AGKACFFOMEG = 2;

	private uint INNCKILGHPN;

	public const int HNFHKOHJFBG = 3;

	private uint AIKMKNPKJPE;

	public const int EOEDNLPKEPN = 4;

	private uint GDIMJDDPNKK;

	public const int EEGMOAAGOMA = 5;

	private uint EKLHBHHEEEM;

	public const int BCAGMBNHOFL = 6;

	private uint ELBJDDJNDPJ;

	public const int IFDGBIKAIDP = 7;

	private uint ECGNGHNHPJI;

	public const int JNOGGACEHLH = 8;

	private uint GDFOJBPONEJ;

	public const int FKKIPBDLJPH = 9;

	private static readonly FieldCodec<uint> NDHDFGCJBLK = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> DOKPEFNPBOK = new RepeatedField<uint>();

	public const int GBJGMHGIPEF = 10;

	private bool NCMEMHLKJIO;

	public const int KEOIKNKOFNC = 11;

	private long FNPMLEMHJGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NLBEMMDEIPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(161);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GONIKGJDNIG
	{
		get
		{
			return GCMBJGNLBAE;
		}
		set
		{
			GCMBJGNLBAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EAFKCKMGCMH
	{
		get
		{
			return AIKMKNPKJPE;
		}
		set
		{
			AIKMKNPKJPE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMLOCELPAKD
	{
		get
		{
			return ELBJDDJNDPJ;
		}
		set
		{
			ELBJDDJNDPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint OBOANGJFEJP
	{
		get
		{
			return GDFOJBPONEJ;
		}
		set
		{
			GDFOJBPONEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KKMKCKCBHEN => DOKPEFNPBOK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OINKCCEAFCB
	{
		get
		{
			return NCMEMHLKJIO;
		}
		set
		{
			NCMEMHLKJIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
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
				GONIKGJDNIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFKCKMGCMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HMLOCELPAKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OBOANGJFEJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				DOKPEFNPBOK.AddEntriesFrom(ref NJLELAOLJLP, NDHDFGCJBLK);
				break;
			case 80u:
				OINKCCEAFCB = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				IEPCHPLIGJL = NJLELAOLJLP.ReadInt64();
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
	public bool Equals(NLBEMMDEIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GONIKGJDNIG != FAGMGGJEEDO.GONIKGJDNIG)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (EAFKCKMGCMH != FAGMGGJEEDO.EAFKCKMGCMH)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (HMLOCELPAKD != FAGMGGJEEDO.HMLOCELPAKD)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (OBOANGJFEJP != FAGMGGJEEDO.OBOANGJFEJP)
		{
			return false;
		}
		if (!DOKPEFNPBOK.Equals(FAGMGGJEEDO.DOKPEFNPBOK))
		{
			return false;
		}
		if (OINKCCEAFCB != FAGMGGJEEDO.OINKCCEAFCB)
		{
			return false;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLBEMMDEIPL Clone()
	{
		return new NLBEMMDEIPL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GONIKGJDNIG != 0)
		{
			num ^= GONIKGJDNIG.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (EAFKCKMGCMH != 0)
		{
			num ^= EAFKCKMGCMH.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (HMLOCELPAKD != 0)
		{
			num ^= HMLOCELPAKD.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (OBOANGJFEJP != 0)
		{
			num ^= OBOANGJFEJP.GetHashCode();
		}
		num ^= DOKPEFNPBOK.GetHashCode();
		if (OINKCCEAFCB)
		{
			num ^= OINKCCEAFCB.GetHashCode();
		}
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLBEMMDEIPL(NLBEMMDEIPL FAGMGGJEEDO)
		: this()
	{
		GCMBJGNLBAE = FAGMGGJEEDO.GCMBJGNLBAE;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		AIKMKNPKJPE = FAGMGGJEEDO.AIKMKNPKJPE;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		GDFOJBPONEJ = FAGMGGJEEDO.GDFOJBPONEJ;
		DOKPEFNPBOK = FAGMGGJEEDO.DOKPEFNPBOK.Clone();
		NCMEMHLKJIO = FAGMGGJEEDO.NCMEMHLKJIO;
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GONIKGJDNIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GONIKGJDNIG);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (EAFKCKMGCMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFKCKMGCMH);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (HMLOCELPAKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLOCELPAKD);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (OBOANGJFEJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBOANGJFEJP);
		}
		num += DOKPEFNPBOK.CalculateSize(NDHDFGCJBLK);
		if (OINKCCEAFCB)
		{
			num += 2;
		}
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEPCHPLIGJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NLBEMMDEIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GONIKGJDNIG != 0)
			{
				GONIKGJDNIG = FAGMGGJEEDO.GONIKGJDNIG;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			if (FAGMGGJEEDO.EAFKCKMGCMH != 0)
			{
				EAFKCKMGCMH = FAGMGGJEEDO.EAFKCKMGCMH;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.HMLOCELPAKD != 0)
			{
				HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.OBOANGJFEJP != 0)
			{
				OBOANGJFEJP = FAGMGGJEEDO.OBOANGJFEJP;
			}
			DOKPEFNPBOK.Add(FAGMGGJEEDO.DOKPEFNPBOK);
			if (FAGMGGJEEDO.OINKCCEAFCB)
			{
				OINKCCEAFCB = FAGMGGJEEDO.OINKCCEAFCB;
			}
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLBEMMDEIPL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLBEMMDEIPL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GONIKGJDNIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GONIKGJDNIG);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (EAFKCKMGCMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFKCKMGCMH);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (HMLOCELPAKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HMLOCELPAKD);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (OBOANGJFEJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OBOANGJFEJP);
		}
		DOKPEFNPBOK.WriteTo(ref PIDKCNDGKEF, NDHDFGCJBLK);
		if (OINKCCEAFCB)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(OINKCCEAFCB);
		}
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(IEPCHPLIGJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
