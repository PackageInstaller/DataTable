using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AFMCFBKAKGL : IMessage<AFMCFBKAKGL>, IMessage, IEquatable<AFMCFBKAKGL>, IDeepCloneable<AFMCFBKAKGL>, IBufferMessage
{
	private static readonly MessageParser<AFMCFBKAKGL> MMNJJHHIGGP = new MessageParser<AFMCFBKAKGL>(() => new AFMCFBKAKGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JDEFMLFDAGM = 1;

	private static readonly FieldCodec<KFBHDPPAPPF> AGBGHGLBHPN = FieldCodec.ForMessage(10u, KFBHDPPAPPF.IDHIIDONIOL);

	private readonly RepeatedField<KFBHDPPAPPF> CJCLPKMBJBD = new RepeatedField<KFBHDPPAPPF>();

	public const int KCKIFOLKPNP = 2;

	private static readonly FieldCodec<OHKNLEMCBDI> OGLANONNDKG = FieldCodec.ForMessage(18u, OHKNLEMCBDI.IDHIIDONIOL);

	private readonly RepeatedField<OHKNLEMCBDI> NMKLNBIAPCC = new RepeatedField<OHKNLEMCBDI>();

	public const int DAEIACBPMPI = 3;

	private long AIDDLENPCKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AFMCFBKAKGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KFBHDPPAPPF> EGKJMDMJCGL => CJCLPKMBJBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OHKNLEMCBDI> MINHIOFOBFF => NMKLNBIAPCC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BGKEMNEKCNF
	{
		get
		{
			return AIDDLENPCKG;
		}
		set
		{
			AIDDLENPCKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AFMCFBKAKGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJCLPKMBJBD.Equals(FAGMGGJEEDO.CJCLPKMBJBD))
		{
			return false;
		}
		if (!NMKLNBIAPCC.Equals(FAGMGGJEEDO.NMKLNBIAPCC))
		{
			return false;
		}
		if (BGKEMNEKCNF != FAGMGGJEEDO.BGKEMNEKCNF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				CJCLPKMBJBD.AddEntriesFrom(ref NJLELAOLJLP, AGBGHGLBHPN);
				break;
			case 18u:
				NMKLNBIAPCC.AddEntriesFrom(ref NJLELAOLJLP, OGLANONNDKG);
				break;
			case 24u:
				BGKEMNEKCNF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJCLPKMBJBD.WriteTo(ref PIDKCNDGKEF, AGBGHGLBHPN);
		NMKLNBIAPCC.WriteTo(ref PIDKCNDGKEF, OGLANONNDKG);
		if (BGKEMNEKCNF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(BGKEMNEKCNF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFMCFBKAKGL Clone()
	{
		return new AFMCFBKAKGL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFMCFBKAKGL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AFMCFBKAKGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJCLPKMBJBD.Add(FAGMGGJEEDO.CJCLPKMBJBD);
			NMKLNBIAPCC.Add(FAGMGGJEEDO.NMKLNBIAPCC);
			if (FAGMGGJEEDO.BGKEMNEKCNF != 0L)
			{
				BGKEMNEKCNF = FAGMGGJEEDO.BGKEMNEKCNF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJCLPKMBJBD.CalculateSize(AGBGHGLBHPN);
		num += NMKLNBIAPCC.CalculateSize(OGLANONNDKG);
		if (BGKEMNEKCNF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BGKEMNEKCNF);
		}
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
		num ^= CJCLPKMBJBD.GetHashCode();
		num ^= NMKLNBIAPCC.GetHashCode();
		if (BGKEMNEKCNF != 0L)
		{
			num ^= BGKEMNEKCNF.GetHashCode();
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
		return Equals(FAGMGGJEEDO as AFMCFBKAKGL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFMCFBKAKGL(AFMCFBKAKGL FAGMGGJEEDO)
		: this()
	{
		CJCLPKMBJBD = FAGMGGJEEDO.CJCLPKMBJBD.Clone();
		NMKLNBIAPCC = FAGMGGJEEDO.NMKLNBIAPCC.Clone();
		AIDDLENPCKG = FAGMGGJEEDO.AIDDLENPCKG;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
