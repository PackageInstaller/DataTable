using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJDNIJAAIKG : IMessage<BJDNIJAAIKG>, IMessage, IEquatable<BJDNIJAAIKG>, IDeepCloneable<BJDNIJAAIKG>, IBufferMessage
{
	private static readonly MessageParser<BJDNIJAAIKG> MMNJJHHIGGP = new MessageParser<BJDNIJAAIKG>(() => new BJDNIJAAIKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIDMBNOIMHC = 1;

	private long IINDFOOCILK;

	public const int KNGCLPOEHOE = 2;

	private uint KKPJKJLPABA;

	public const int JPGLLBOHKLL = 3;

	private static readonly FieldCodec<CPLDBCPDIDO> IEDMFOLOLBN = FieldCodec.ForMessage(26u, CPLDBCPDIDO.IDHIIDONIOL);

	private readonly RepeatedField<CPLDBCPDIDO> CGMEBDNGHBD = new RepeatedField<CPLDBCPDIDO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJDNIJAAIKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FCKBHMEHCKK
	{
		get
		{
			return KKPJKJLPABA;
		}
		set
		{
			KKPJKJLPABA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CPLDBCPDIDO> FDAHKFEJPBI => CGMEBDNGHBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJDNIJAAIKG Clone()
	{
		return new BJDNIJAAIKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BJDNIJAAIKG FAGMGGJEEDO)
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
		if (FCKBHMEHCKK != FAGMGGJEEDO.FCKBHMEHCKK)
		{
			return false;
		}
		if (!CGMEBDNGHBD.Equals(FAGMGGJEEDO.CGMEBDNGHBD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		if (FCKBHMEHCKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCKBHMEHCKK);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		if (FCKBHMEHCKK != 0)
		{
			num ^= FCKBHMEHCKK.GetHashCode();
		}
		num ^= CGMEBDNGHBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJDNIJAAIKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDNIJAAIKG(BJDNIJAAIKG FAGMGGJEEDO)
		: this()
	{
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		KKPJKJLPABA = FAGMGGJEEDO.KKPJKJLPABA;
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		if (FCKBHMEHCKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FCKBHMEHCKK);
		}
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, IEDMFOLOLBN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				FCKBHMEHCKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, IEDMFOLOLBN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJDNIJAAIKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
			{
				LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
			}
			if (FAGMGGJEEDO.FCKBHMEHCKK != 0)
			{
				FCKBHMEHCKK = FAGMGGJEEDO.FCKBHMEHCKK;
			}
			CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDNIJAAIKG()
	{
	}
}
