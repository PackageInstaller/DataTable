using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KECBLPENNKK : IMessage<KECBLPENNKK>, IMessage, IEquatable<KECBLPENNKK>, IDeepCloneable<KECBLPENNKK>, IBufferMessage
{
	private static readonly MessageParser<KECBLPENNKK> MMNJJHHIGGP = new MessageParser<KECBLPENNKK>(() => new KECBLPENNKK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BGNMBFGHJHI = 1;

	private uint PFLCCEPCJOG;

	public const int EOEDNLPKEPN = 2;

	private uint GDIMJDDPNKK;

	public const int NBEPFLBOMOH = 3;

	private static readonly FieldCodec<uint> OHHJHHIGJKO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EPJCIEGKCEK = new RepeatedField<uint>();

	public const int JAEGOKCKHMG = 4;

	private static readonly FieldCodec<uint> KLBNFLNMCHF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OBLAMLHIAKK = new RepeatedField<uint>();

	public const int JBFLBAJNLCE = 5;

	private uint AKPECJKOCFM;

	public const int PDOMOGNOMGJ = 6;

	private uint EACDIIILGGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KECBLPENNKK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(122);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JMOGEMHLEDB
	{
		get
		{
			return PFLCCEPCJOG;
		}
		set
		{
			PFLCCEPCJOG = value;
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
	public RepeatedField<uint> ODAEEEIJBOJ => EPJCIEGKCEK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KFLLLOPFGOK => OBLAMLHIAKK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CFOFLEGDLCJ
	{
		get
		{
			return AKPECJKOCFM;
		}
		set
		{
			AKPECJKOCFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AEMDKCEOGNN
	{
		get
		{
			return EACDIIILGGL;
		}
		set
		{
			EACDIIILGGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KECBLPENNKK Clone()
	{
		return new KECBLPENNKK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KECBLPENNKK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JMOGEMHLEDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMOGEMHLEDB);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		num += EPJCIEGKCEK.CalculateSize(OHHJHHIGJKO);
		num += OBLAMLHIAKK.CalculateSize(KLBNFLNMCHF);
		if (CFOFLEGDLCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFOFLEGDLCJ);
		}
		if (AEMDKCEOGNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMDKCEOGNN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KECBLPENNKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JMOGEMHLEDB != FAGMGGJEEDO.JMOGEMHLEDB)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (!EPJCIEGKCEK.Equals(FAGMGGJEEDO.EPJCIEGKCEK))
		{
			return false;
		}
		if (!OBLAMLHIAKK.Equals(FAGMGGJEEDO.OBLAMLHIAKK))
		{
			return false;
		}
		if (CFOFLEGDLCJ != FAGMGGJEEDO.CFOFLEGDLCJ)
		{
			return false;
		}
		if (AEMDKCEOGNN != FAGMGGJEEDO.AEMDKCEOGNN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KECBLPENNKK(KECBLPENNKK FAGMGGJEEDO)
		: this()
	{
		PFLCCEPCJOG = FAGMGGJEEDO.PFLCCEPCJOG;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		EPJCIEGKCEK = FAGMGGJEEDO.EPJCIEGKCEK.Clone();
		OBLAMLHIAKK = FAGMGGJEEDO.OBLAMLHIAKK.Clone();
		AKPECJKOCFM = FAGMGGJEEDO.AKPECJKOCFM;
		EACDIIILGGL = FAGMGGJEEDO.EACDIIILGGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JMOGEMHLEDB != 0)
		{
			num ^= JMOGEMHLEDB.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		num ^= EPJCIEGKCEK.GetHashCode();
		num ^= OBLAMLHIAKK.GetHashCode();
		if (CFOFLEGDLCJ != 0)
		{
			num ^= CFOFLEGDLCJ.GetHashCode();
		}
		if (AEMDKCEOGNN != 0)
		{
			num ^= AEMDKCEOGNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(KECBLPENNKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JMOGEMHLEDB != 0)
			{
				JMOGEMHLEDB = FAGMGGJEEDO.JMOGEMHLEDB;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			EPJCIEGKCEK.Add(FAGMGGJEEDO.EPJCIEGKCEK);
			OBLAMLHIAKK.Add(FAGMGGJEEDO.OBLAMLHIAKK);
			if (FAGMGGJEEDO.CFOFLEGDLCJ != 0)
			{
				CFOFLEGDLCJ = FAGMGGJEEDO.CFOFLEGDLCJ;
			}
			if (FAGMGGJEEDO.AEMDKCEOGNN != 0)
			{
				AEMDKCEOGNN = FAGMGGJEEDO.AEMDKCEOGNN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				JMOGEMHLEDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EPJCIEGKCEK.AddEntriesFrom(ref NJLELAOLJLP, OHHJHHIGJKO);
				break;
			case 32u:
			case 34u:
				OBLAMLHIAKK.AddEntriesFrom(ref NJLELAOLJLP, KLBNFLNMCHF);
				break;
			case 40u:
				CFOFLEGDLCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AEMDKCEOGNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JMOGEMHLEDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JMOGEMHLEDB);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		EPJCIEGKCEK.WriteTo(ref PIDKCNDGKEF, OHHJHHIGJKO);
		OBLAMLHIAKK.WriteTo(ref PIDKCNDGKEF, KLBNFLNMCHF);
		if (CFOFLEGDLCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CFOFLEGDLCJ);
		}
		if (AEMDKCEOGNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AEMDKCEOGNN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KECBLPENNKK()
	{
	}
}
