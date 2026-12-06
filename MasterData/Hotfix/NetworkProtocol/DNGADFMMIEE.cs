using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DNGADFMMIEE : IMessage<DNGADFMMIEE>, IMessage, IEquatable<DNGADFMMIEE>, IDeepCloneable<DNGADFMMIEE>, IBufferMessage
{
	private static readonly MessageParser<DNGADFMMIEE> MMNJJHHIGGP = new MessageParser<DNGADFMMIEE>(() => new DNGADFMMIEE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFNNGJHKBGA = 1;

	private uint OJOPFCGMGIM;

	public const int AFFACCAOKGF = 2;

	private long KJDKPBGECEE;

	public const int DGKELINAJGE = 3;

	private uint EGBOHIFPMME;

	public const int CPEEJFACFCH = 4;

	private bool CKDIADNAIIM;

	public const int PBMKKEANLHB = 5;

	private long OIBLKNFDFML;

	public const int IHAMBPHIMCK = 7;

	private static readonly FieldCodec<HAFPHHJAOLK> BCHMLCJEGBD = FieldCodec.ForMessage(58u, HAFPHHJAOLK.IDHIIDONIOL);

	private readonly RepeatedField<HAFPHHJAOLK> FBOFPJLDBPF = new RepeatedField<HAFPHHJAOLK>();

	public const int CFACPAMHJEE = 6;

	private static readonly FieldCodec<KGLGPOBFABJ> NJHKIJGOGLK = FieldCodec.ForMessage(50u, KGLGPOBFABJ.IDHIIDONIOL);

	private readonly RepeatedField<KGLGPOBFABJ> FHJJCKEMDJB = new RepeatedField<KGLGPOBFABJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DNGADFMMIEE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKFEJIEOGIP
	{
		get
		{
			return OJOPFCGMGIM;
		}
		set
		{
			OJOPFCGMGIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KEBPCGHDCNO
	{
		get
		{
			return KJDKPBGECEE;
		}
		set
		{
			KJDKPBGECEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AOOEAKNIMKB
	{
		get
		{
			return EGBOHIFPMME;
		}
		set
		{
			EGBOHIFPMME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HJHIMCMNHJD
	{
		get
		{
			return CKDIADNAIIM;
		}
		set
		{
			CKDIADNAIIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LJNEHPNEOLD
	{
		get
		{
			return OIBLKNFDFML;
		}
		set
		{
			OIBLKNFDFML = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HAFPHHJAOLK> HHIKEHFPENP => FBOFPJLDBPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KGLGPOBFABJ> IECIINGBPCE => FHJJCKEMDJB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DNGADFMMIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKFEJIEOGIP != FAGMGGJEEDO.IKFEJIEOGIP)
		{
			return false;
		}
		if (KEBPCGHDCNO != FAGMGGJEEDO.KEBPCGHDCNO)
		{
			return false;
		}
		if (AOOEAKNIMKB != FAGMGGJEEDO.AOOEAKNIMKB)
		{
			return false;
		}
		if (HJHIMCMNHJD != FAGMGGJEEDO.HJHIMCMNHJD)
		{
			return false;
		}
		if (LJNEHPNEOLD != FAGMGGJEEDO.LJNEHPNEOLD)
		{
			return false;
		}
		if (!FBOFPJLDBPF.Equals(FAGMGGJEEDO.FBOFPJLDBPF))
		{
			return false;
		}
		if (!FHJJCKEMDJB.Equals(FAGMGGJEEDO.FHJJCKEMDJB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNGADFMMIEE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNGADFMMIEE Clone()
	{
		return new DNGADFMMIEE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IKFEJIEOGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFEJIEOGIP);
		}
		if (KEBPCGHDCNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KEBPCGHDCNO);
		}
		if (AOOEAKNIMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOOEAKNIMKB);
		}
		if (HJHIMCMNHJD)
		{
			num += 2;
		}
		if (LJNEHPNEOLD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LJNEHPNEOLD);
		}
		num += FBOFPJLDBPF.CalculateSize(BCHMLCJEGBD);
		num += FHJJCKEMDJB.CalculateSize(NJHKIJGOGLK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNGADFMMIEE(DNGADFMMIEE FAGMGGJEEDO)
		: this()
	{
		OJOPFCGMGIM = FAGMGGJEEDO.OJOPFCGMGIM;
		KJDKPBGECEE = FAGMGGJEEDO.KJDKPBGECEE;
		EGBOHIFPMME = FAGMGGJEEDO.EGBOHIFPMME;
		CKDIADNAIIM = FAGMGGJEEDO.CKDIADNAIIM;
		OIBLKNFDFML = FAGMGGJEEDO.OIBLKNFDFML;
		FBOFPJLDBPF = FAGMGGJEEDO.FBOFPJLDBPF.Clone();
		FHJJCKEMDJB = FAGMGGJEEDO.FHJJCKEMDJB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IKFEJIEOGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KEBPCGHDCNO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				AOOEAKNIMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HJHIMCMNHJD = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				LJNEHPNEOLD = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				FHJJCKEMDJB.AddEntriesFrom(ref NJLELAOLJLP, NJHKIJGOGLK);
				break;
			case 58u:
				FBOFPJLDBPF.AddEntriesFrom(ref NJLELAOLJLP, BCHMLCJEGBD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNGADFMMIEE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKFEJIEOGIP != 0)
		{
			num ^= IKFEJIEOGIP.GetHashCode();
		}
		if (KEBPCGHDCNO != 0L)
		{
			num ^= KEBPCGHDCNO.GetHashCode();
		}
		if (AOOEAKNIMKB != 0)
		{
			num ^= AOOEAKNIMKB.GetHashCode();
		}
		if (HJHIMCMNHJD)
		{
			num ^= HJHIMCMNHJD.GetHashCode();
		}
		if (LJNEHPNEOLD != 0L)
		{
			num ^= LJNEHPNEOLD.GetHashCode();
		}
		num ^= FBOFPJLDBPF.GetHashCode();
		num ^= FHJJCKEMDJB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKFEJIEOGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IKFEJIEOGIP);
		}
		if (KEBPCGHDCNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(KEBPCGHDCNO);
		}
		if (AOOEAKNIMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AOOEAKNIMKB);
		}
		if (HJHIMCMNHJD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HJHIMCMNHJD);
		}
		if (LJNEHPNEOLD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LJNEHPNEOLD);
		}
		FHJJCKEMDJB.WriteTo(ref PIDKCNDGKEF, NJHKIJGOGLK);
		FBOFPJLDBPF.WriteTo(ref PIDKCNDGKEF, BCHMLCJEGBD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DNGADFMMIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKFEJIEOGIP != 0)
			{
				IKFEJIEOGIP = FAGMGGJEEDO.IKFEJIEOGIP;
			}
			if (FAGMGGJEEDO.KEBPCGHDCNO != 0L)
			{
				KEBPCGHDCNO = FAGMGGJEEDO.KEBPCGHDCNO;
			}
			if (FAGMGGJEEDO.AOOEAKNIMKB != 0)
			{
				AOOEAKNIMKB = FAGMGGJEEDO.AOOEAKNIMKB;
			}
			if (FAGMGGJEEDO.HJHIMCMNHJD)
			{
				HJHIMCMNHJD = FAGMGGJEEDO.HJHIMCMNHJD;
			}
			if (FAGMGGJEEDO.LJNEHPNEOLD != 0L)
			{
				LJNEHPNEOLD = FAGMGGJEEDO.LJNEHPNEOLD;
			}
			FBOFPJLDBPF.Add(FAGMGGJEEDO.FBOFPJLDBPF);
			FHJJCKEMDJB.Add(FAGMGGJEEDO.FHJJCKEMDJB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
