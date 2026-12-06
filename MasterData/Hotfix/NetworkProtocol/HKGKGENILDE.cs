using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKGKGENILDE : IMessage<HKGKGENILDE>, IMessage, IEquatable<HKGKGENILDE>, IDeepCloneable<HKGKGENILDE>, IBufferMessage
{
	private static readonly MessageParser<HKGKGENILDE> MMNJJHHIGGP = new MessageParser<HKGKGENILDE>(() => new HKGKGENILDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NODHOABCGJB = 1;

	private static readonly MapField<uint, uint>.Codec FBFGILGNNFC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> CJJPPCHKFNI = new MapField<uint, uint>();

	public const int HFAODOKLFNG = 2;

	private static readonly MapField<uint, ulong>.Codec CEGMLOLMFOF = new MapField<uint, ulong>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt64(16u, 0uL), 18u);

	private readonly MapField<uint, ulong> KCKBHDMGJIJ = new MapField<uint, ulong>();

	public const int FPKJGMFJIID = 3;

	private int PJKNLKLMBEO;

	public const int DHGODDFOJIE = 4;

	private uint ECAPNJKHABB;

	public const int CNHHIOAHPOG = 5;

	private static readonly MapField<uint, int>.Codec LOMNMOEFFJC = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<uint, int> JBMHPDNADPI = new MapField<uint, int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HKGKGENILDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PHLMOMKOHOP => CJJPPCHKFNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ulong> JFDOOOPJLKG => KCKBHDMGJIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DKGJDCBIODM
	{
		get
		{
			return ECAPNJKHABB;
		}
		set
		{
			ECAPNJKHABB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> MDDGIDBMAKI => JBMHPDNADPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJJPPCHKFNI.WriteTo(ref PIDKCNDGKEF, FBFGILGNNFC);
		KCKBHDMGJIJ.WriteTo(ref PIDKCNDGKEF, CEGMLOLMFOF);
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(JIPCCPADALL);
		}
		if (DKGJDCBIODM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DKGJDCBIODM);
		}
		JBMHPDNADPI.WriteTo(ref PIDKCNDGKEF, LOMNMOEFFJC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGKGENILDE Clone()
	{
		return new HKGKGENILDE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGKGENILDE(HKGKGENILDE FAGMGGJEEDO)
		: this()
	{
		CJJPPCHKFNI = FAGMGGJEEDO.CJJPPCHKFNI.Clone();
		KCKBHDMGJIJ = FAGMGGJEEDO.KCKBHDMGJIJ.Clone();
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		ECAPNJKHABB = FAGMGGJEEDO.ECAPNJKHABB;
		JBMHPDNADPI = FAGMGGJEEDO.JBMHPDNADPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGKGENILDE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CJJPPCHKFNI.CalculateSize(FBFGILGNNFC);
		num += KCKBHDMGJIJ.CalculateSize(CEGMLOLMFOF);
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JIPCCPADALL);
		}
		if (DKGJDCBIODM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKGJDCBIODM);
		}
		num += JBMHPDNADPI.CalculateSize(LOMNMOEFFJC);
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
		return Equals(FAGMGGJEEDO as HKGKGENILDE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HKGKGENILDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJJPPCHKFNI.Add(FAGMGGJEEDO.CJJPPCHKFNI);
			KCKBHDMGJIJ.Add(FAGMGGJEEDO.KCKBHDMGJIJ);
			if (FAGMGGJEEDO.JIPCCPADALL != 0)
			{
				JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
			}
			if (FAGMGGJEEDO.DKGJDCBIODM != 0)
			{
				DKGJDCBIODM = FAGMGGJEEDO.DKGJDCBIODM;
			}
			JBMHPDNADPI.Add(FAGMGGJEEDO.JBMHPDNADPI);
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
	public bool Equals(HKGKGENILDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PHLMOMKOHOP.Equals(FAGMGGJEEDO.PHLMOMKOHOP))
		{
			return false;
		}
		if (!JFDOOOPJLKG.Equals(FAGMGGJEEDO.JFDOOOPJLKG))
		{
			return false;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (DKGJDCBIODM != FAGMGGJEEDO.DKGJDCBIODM)
		{
			return false;
		}
		if (!MDDGIDBMAKI.Equals(FAGMGGJEEDO.MDDGIDBMAKI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				CJJPPCHKFNI.AddEntriesFrom(ref NJLELAOLJLP, FBFGILGNNFC);
				break;
			case 18u:
				KCKBHDMGJIJ.AddEntriesFrom(ref NJLELAOLJLP, CEGMLOLMFOF);
				break;
			case 24u:
				JIPCCPADALL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				DKGJDCBIODM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JBMHPDNADPI.AddEntriesFrom(ref NJLELAOLJLP, LOMNMOEFFJC);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHLMOMKOHOP.GetHashCode();
		num ^= JFDOOOPJLKG.GetHashCode();
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		if (DKGJDCBIODM != 0)
		{
			num ^= DKGJDCBIODM.GetHashCode();
		}
		num ^= MDDGIDBMAKI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
