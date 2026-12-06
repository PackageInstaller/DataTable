using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPMLLGHPACL : IMessage<CPMLLGHPACL>, IMessage, IEquatable<CPMLLGHPACL>, IDeepCloneable<CPMLLGHPACL>, IBufferMessage
{
	private static readonly MessageParser<CPMLLGHPACL> MMNJJHHIGGP = new MessageParser<CPMLLGHPACL>(() => new CPMLLGHPACL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IONGMIOIBCI = 1;

	private int ANMLIJDEEOL;

	public const int EONNNKJOAIF = 2;

	private static readonly FieldCodec<int> FCPFGCEMJKI = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> GEJHFJFEFHJ = new RepeatedField<int>();

	public const int HBFCONPDCNI = 3;

	private int JDBPEFKODDK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CPMLLGHPACL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BMNBPLFGEPD
	{
		get
		{
			return ANMLIJDEEOL;
		}
		set
		{
			ANMLIJDEEOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> JBFPCFEOAPB => GEJHFJFEFHJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PHGBEILDNCE
	{
		get
		{
			return JDBPEFKODDK;
		}
		set
		{
			JDBPEFKODDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPMLLGHPACL Clone()
	{
		return new CPMLLGHPACL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPMLLGHPACL(CPMLLGHPACL FAGMGGJEEDO)
		: this()
	{
		ANMLIJDEEOL = FAGMGGJEEDO.ANMLIJDEEOL;
		GEJHFJFEFHJ = FAGMGGJEEDO.GEJHFJFEFHJ.Clone();
		JDBPEFKODDK = FAGMGGJEEDO.JDBPEFKODDK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CPMLLGHPACL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMNBPLFGEPD != FAGMGGJEEDO.BMNBPLFGEPD)
		{
			return false;
		}
		if (!GEJHFJFEFHJ.Equals(FAGMGGJEEDO.GEJHFJFEFHJ))
		{
			return false;
		}
		if (PHGBEILDNCE != FAGMGGJEEDO.PHGBEILDNCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPMLLGHPACL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMNBPLFGEPD != 0)
		{
			num ^= BMNBPLFGEPD.GetHashCode();
		}
		num ^= GEJHFJFEFHJ.GetHashCode();
		if (PHGBEILDNCE != 0)
		{
			num ^= PHGBEILDNCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				BMNBPLFGEPD = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				GEJHFJFEFHJ.AddEntriesFrom(ref NJLELAOLJLP, FCPFGCEMJKI);
				break;
			case 24u:
				PHGBEILDNCE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CPMLLGHPACL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMNBPLFGEPD != 0)
			{
				BMNBPLFGEPD = FAGMGGJEEDO.BMNBPLFGEPD;
			}
			GEJHFJFEFHJ.Add(FAGMGGJEEDO.GEJHFJFEFHJ);
			if (FAGMGGJEEDO.PHGBEILDNCE != 0)
			{
				PHGBEILDNCE = FAGMGGJEEDO.PHGBEILDNCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BMNBPLFGEPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BMNBPLFGEPD);
		}
		GEJHFJFEFHJ.WriteTo(ref PIDKCNDGKEF, FCPFGCEMJKI);
		if (PHGBEILDNCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PHGBEILDNCE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BMNBPLFGEPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BMNBPLFGEPD);
		}
		num += GEJHFJFEFHJ.CalculateSize(FCPFGCEMJKI);
		if (PHGBEILDNCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHGBEILDNCE);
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
	public CPMLLGHPACL()
	{
	}
}
