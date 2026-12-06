using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HMJDMBBAPKB : IMessage<HMJDMBBAPKB>, IMessage, IEquatable<HMJDMBBAPKB>, IDeepCloneable<HMJDMBBAPKB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMJDMBBAPKB> MMNJJHHIGGP = new MessageParser<HMJDMBBAPKB>(() => new HMJDMBBAPKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int LEGBMKCKPOM = 2;

	private JOINEEFKECC JMIGPKACKIE;

	public const int BHMMBCOJGIL = 3;

	private HAMDIOKCGCD ECCMJOBEMOD;

	public const int LKPBJFDBGIJ = 4;

	private static readonly FieldCodec<FBGCLIOMHED> CDJAKNNAJPL = FieldCodec.ForMessage(34u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> BBNALJPIKLN = new RepeatedField<FBGCLIOMHED>();

	public const int INCCOPAHCBH = 5;

	private bool DONHOMCPKAP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMJDMBBAPKB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(39);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC AKKEADBBHJL
	{
		get
		{
			return JMIGPKACKIE;
		}
		set
		{
			JMIGPKACKIE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAMDIOKCGCD KDNBEFPKNJH
	{
		get
		{
			return ECCMJOBEMOD;
		}
		set
		{
			ECCMJOBEMOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBGCLIOMHED> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AFJEICGJCPI
	{
		get
		{
			return DONHOMCPKAP;
		}
		set
		{
			DONHOMCPKAP = value;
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
	public HMJDMBBAPKB()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 24107u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (JMIGPKACKIE != null)
		{
			num ^= AKKEADBBHJL.GetHashCode();
		}
		if (ECCMJOBEMOD != null)
		{
			num ^= KDNBEFPKNJH.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (AFJEICGJCPI)
		{
			num ^= AFJEICGJCPI.GetHashCode();
		}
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
		return Equals(FAGMGGJEEDO as HMJDMBBAPKB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMJDMBBAPKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.JMIGPKACKIE != null)
		{
			if (JMIGPKACKIE == null)
			{
				AKKEADBBHJL = new JOINEEFKECC();
			}
			AKKEADBBHJL.MergeFrom(FAGMGGJEEDO.AKKEADBBHJL);
		}
		if (FAGMGGJEEDO.ECCMJOBEMOD != null)
		{
			if (ECCMJOBEMOD == null)
			{
				KDNBEFPKNJH = new HAMDIOKCGCD();
			}
			KDNBEFPKNJH.MergeFrom(FAGMGGJEEDO.KDNBEFPKNJH);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.AFJEICGJCPI)
		{
			AFJEICGJCPI = FAGMGGJEEDO.AFJEICGJCPI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (JMIGPKACKIE == null)
				{
					AKKEADBBHJL = new JOINEEFKECC();
				}
				NJLELAOLJLP.ReadMessage(AKKEADBBHJL);
				break;
			case 26u:
				if (ECCMJOBEMOD == null)
				{
					KDNBEFPKNJH = new HAMDIOKCGCD();
				}
				NJLELAOLJLP.ReadMessage(KDNBEFPKNJH);
				break;
			case 34u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 40u:
				AFJEICGJCPI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMJDMBBAPKB(HMJDMBBAPKB FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		JMIGPKACKIE = ((FAGMGGJEEDO.JMIGPKACKIE != null) ? FAGMGGJEEDO.JMIGPKACKIE.Clone() : null);
		ECCMJOBEMOD = ((FAGMGGJEEDO.ECCMJOBEMOD != null) ? FAGMGGJEEDO.ECCMJOBEMOD.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		DONHOMCPKAP = FAGMGGJEEDO.DONHOMCPKAP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMJDMBBAPKB Clone()
	{
		return new HMJDMBBAPKB(this);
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
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (JMIGPKACKIE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AKKEADBBHJL);
		}
		if (ECCMJOBEMOD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KDNBEFPKNJH);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (AFJEICGJCPI)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(AFJEICGJCPI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HMJDMBBAPKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(AKKEADBBHJL, FAGMGGJEEDO.AKKEADBBHJL))
		{
			return false;
		}
		if (!object.Equals(KDNBEFPKNJH, FAGMGGJEEDO.KDNBEFPKNJH))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (AFJEICGJCPI != FAGMGGJEEDO.AFJEICGJCPI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (JMIGPKACKIE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKKEADBBHJL);
		}
		if (ECCMJOBEMOD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDNBEFPKNJH);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (AFJEICGJCPI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
