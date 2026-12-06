using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHEMHMFMPJF : IMessage<IHEMHMFMPJF>, IMessage, IEquatable<IHEMHMFMPJF>, IDeepCloneable<IHEMHMFMPJF>, IBufferMessage
{
	private static readonly MessageParser<IHEMHMFMPJF> MMNJJHHIGGP = new MessageParser<IHEMHMFMPJF>(() => new IHEMHMFMPJF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIDMBNOIMHC = 1;

	private long IINDFOOCILK;

	public const int JPGLLBOHKLL = 2;

	private static readonly FieldCodec<CPLDBCPDIDO> IEDMFOLOLBN = FieldCodec.ForMessage(18u, CPLDBCPDIDO.IDHIIDONIOL);

	private readonly RepeatedField<CPLDBCPDIDO> CGMEBDNGHBD = new RepeatedField<CPLDBCPDIDO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IHEMHMFMPJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LMFLKLGDPKG
	{
		get
		{
			return IINDFOOCILK;
		}
		set
		{
			IINDFOOCILK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CPLDBCPDIDO> FDAHKFEJPBI => CGMEBDNGHBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHEMHMFMPJF(IHEMHMFMPJF FAGMGGJEEDO)
		: this()
	{
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		num += CGMEBDNGHBD.CalculateSize(IEDMFOLOLBN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, IEDMFOLOLBN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHEMHMFMPJF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, IEDMFOLOLBN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHEMHMFMPJF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IHEMHMFMPJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
			{
				LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
			}
			CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		num ^= CGMEBDNGHBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHEMHMFMPJF Clone()
	{
		return new IHEMHMFMPJF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IHEMHMFMPJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMFLKLGDPKG != FAGMGGJEEDO.LMFLKLGDPKG)
		{
			return false;
		}
		if (!CGMEBDNGHBD.Equals(FAGMGGJEEDO.CGMEBDNGHBD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
