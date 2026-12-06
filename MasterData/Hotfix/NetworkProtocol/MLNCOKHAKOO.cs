using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MLNCOKHAKOO : IMessage<MLNCOKHAKOO>, IMessage, IEquatable<MLNCOKHAKOO>, IDeepCloneable<MLNCOKHAKOO>, IBufferMessage
{
	private static readonly MessageParser<MLNCOKHAKOO> MMNJJHHIGGP = new MessageParser<MLNCOKHAKOO>(() => new MLNCOKHAKOO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIIALLLHBPN = 1;

	private static readonly FieldCodec<uint> PLBPODMEJED = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LLHOACJFHMD = new RepeatedField<uint>();

	public const int PCOHKLDAGIG = 2;

	private uint MNJKIFFDCGF;

	public const int NCMMOLILELE = 3;

	private uint GKHJBLLEDOD;

	public const int GKHEPGDFGGF = 4;

	private long JBMKKNICKAL;

	public const int LNFKEDEIPCE = 5;

	private uint ICGLBLBPPFJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MLNCOKHAKOO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DFBPJPNNKNF => LLHOACJFHMD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MDCDDELBKCD
	{
		get
		{
			return GKHJBLLEDOD;
		}
		set
		{
			GKHJBLLEDOD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long HKNFNJFENIB
	{
		get
		{
			return JBMKKNICKAL;
		}
		set
		{
			JBMKKNICKAL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMKGBDILAFM
	{
		get
		{
			return ICGLBLBPPFJ;
		}
		set
		{
			ICGLBLBPPFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLNCOKHAKOO(MLNCOKHAKOO FAGMGGJEEDO)
		: this()
	{
		LLHOACJFHMD = FAGMGGJEEDO.LLHOACJFHMD.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		GKHJBLLEDOD = FAGMGGJEEDO.GKHJBLLEDOD;
		JBMKKNICKAL = FAGMGGJEEDO.JBMKKNICKAL;
		ICGLBLBPPFJ = FAGMGGJEEDO.ICGLBLBPPFJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				LLHOACJFHMD.AddEntriesFrom(ref NJLELAOLJLP, PLBPODMEJED);
				break;
			case 16u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MDCDDELBKCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HKNFNJFENIB = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				BMKGBDILAFM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LLHOACJFHMD.WriteTo(ref PIDKCNDGKEF, PLBPODMEJED);
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
		if (MDCDDELBKCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MDCDDELBKCD);
		}
		if (HKNFNJFENIB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(HKNFNJFENIB);
		}
		if (BMKGBDILAFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BMKGBDILAFM);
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
		return Equals(FAGMGGJEEDO as MLNCOKHAKOO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MLNCOKHAKOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LLHOACJFHMD.Add(FAGMGGJEEDO.LLHOACJFHMD);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			if (FAGMGGJEEDO.MDCDDELBKCD != 0)
			{
				MDCDDELBKCD = FAGMGGJEEDO.MDCDDELBKCD;
			}
			if (FAGMGGJEEDO.HKNFNJFENIB != 0L)
			{
				HKNFNJFENIB = FAGMGGJEEDO.HKNFNJFENIB;
			}
			if (FAGMGGJEEDO.BMKGBDILAFM != 0)
			{
				BMKGBDILAFM = FAGMGGJEEDO.BMKGBDILAFM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLNCOKHAKOO Clone()
	{
		return new MLNCOKHAKOO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLNCOKHAKOO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LLHOACJFHMD.GetHashCode();
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		if (MDCDDELBKCD != 0)
		{
			num ^= MDCDDELBKCD.GetHashCode();
		}
		if (HKNFNJFENIB != 0L)
		{
			num ^= HKNFNJFENIB.GetHashCode();
		}
		if (BMKGBDILAFM != 0)
		{
			num ^= BMKGBDILAFM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MLNCOKHAKOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LLHOACJFHMD.Equals(FAGMGGJEEDO.LLHOACJFHMD))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (MDCDDELBKCD != FAGMGGJEEDO.MDCDDELBKCD)
		{
			return false;
		}
		if (HKNFNJFENIB != FAGMGGJEEDO.HKNFNJFENIB)
		{
			return false;
		}
		if (BMKGBDILAFM != FAGMGGJEEDO.BMKGBDILAFM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += LLHOACJFHMD.CalculateSize(PLBPODMEJED);
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		if (MDCDDELBKCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDCDDELBKCD);
		}
		if (HKNFNJFENIB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HKNFNJFENIB);
		}
		if (BMKGBDILAFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMKGBDILAFM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
