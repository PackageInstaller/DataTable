using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MKMCNLGKGJO : IMessage<MKMCNLGKGJO>, IMessage, IEquatable<MKMCNLGKGJO>, IDeepCloneable<MKMCNLGKGJO>, IBufferMessage
{
	private static readonly MessageParser<MKMCNLGKGJO> MMNJJHHIGGP = new MessageParser<MKMCNLGKGJO>(() => new MKMCNLGKGJO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int ALLFMMKEGPC = 3;

	private long OLGJPOIBPMM;

	public const int PGMKJJLIDKN = 4;

	private long NCMKPEIOGBH;

	public const int KPKNHBOFNKJ = 5;

	private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MKMCNLGKGJO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (ONICPOLHFEP != 0L)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKMCNLGKGJO Clone()
	{
		return new MKMCNLGKGJO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MKMCNLGKGJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKMCNLGKGJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.INGKKACELNO != 0L)
			{
				INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
			}
			if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
			{
				ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
			case 42u:
				ICBMAKDANBF.AddEntriesFrom(ref NJLELAOLJLP, MDGGMFNOPBC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
		}
		ICBMAKDANBF.WriteTo(ref PIDKCNDGKEF, MDGGMFNOPBC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKMCNLGKGJO(MKMCNLGKGJO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKMCNLGKGJO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKMCNLGKGJO()
	{
	}
}
