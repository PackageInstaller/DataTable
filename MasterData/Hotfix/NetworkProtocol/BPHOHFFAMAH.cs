using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BPHOHFFAMAH : IMessage<BPHOHFFAMAH>, IMessage, IEquatable<BPHOHFFAMAH>, IDeepCloneable<BPHOHFFAMAH>, IBufferMessage
{
	private static readonly MessageParser<BPHOHFFAMAH> MMNJJHHIGGP = new MessageParser<BPHOHFFAMAH>(() => new BPHOHFFAMAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private MCJIIIFBLKJ CEKLNLFLDNM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	public const int JAKMNIPIOBC = 4;

	private static readonly FieldCodec<GBFPBLJIDCP> AKPHDJALOPN = FieldCodec.ForMessage(34u, GBFPBLJIDCP.IDHIIDONIOL);

	private readonly RepeatedField<GBFPBLJIDCP> BHEGPHHJNPP = new RepeatedField<GBFPBLJIDCP>();

	public const int ELKMFODCHLK = 5;

	private NILBMCKDDAI PDHPHNAAMCN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BPHOHFFAMAH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonRankReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCJIIIFBLKJ ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GBFPBLJIDCP> LGCHOCFKNFG => BHEGPHHJNPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NILBMCKDDAI DHKJKLMFFIG
	{
		get
		{
			return PDHPHNAAMCN;
		}
		set
		{
			PDHPHNAAMCN = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPHOHFFAMAH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPHOHFFAMAH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPHOHFFAMAH(BPHOHFFAMAH FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		BHEGPHHJNPP = FAGMGGJEEDO.BHEGPHHJNPP.Clone();
		PDHPHNAAMCN = ((FAGMGGJEEDO.PDHPHNAAMCN != null) ? FAGMGGJEEDO.PDHPHNAAMCN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		BHEGPHHJNPP.WriteTo(ref PIDKCNDGKEF, AKPHDJALOPN);
		if (PDHPHNAAMCN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DHKJKLMFFIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPHOHFFAMAH Clone()
	{
		return new BPHOHFFAMAH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += BHEGPHHJNPP.CalculateSize(AKPHDJALOPN);
		if (PDHPHNAAMCN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHKJKLMFFIG);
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
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= BHEGPHHJNPP.GetHashCode();
		if (PDHPHNAAMCN != null)
		{
			num ^= DHKJKLMFFIG.GetHashCode();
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
			case 10u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new MCJIIIFBLKJ();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 16u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BHEGPHHJNPP.AddEntriesFrom(ref NJLELAOLJLP, AKPHDJALOPN);
				break;
			case 42u:
				if (PDHPHNAAMCN == null)
				{
					DHKJKLMFFIG = new NILBMCKDDAI();
				}
				NJLELAOLJLP.ReadMessage(DHKJKLMFFIG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BPHOHFFAMAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!BHEGPHHJNPP.Equals(FAGMGGJEEDO.BHEGPHHJNPP))
		{
			return false;
		}
		if (!object.Equals(DHKJKLMFFIG, FAGMGGJEEDO.DHKJKLMFFIG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BPHOHFFAMAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new MCJIIIFBLKJ();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		BHEGPHHJNPP.Add(FAGMGGJEEDO.BHEGPHHJNPP);
		if (FAGMGGJEEDO.PDHPHNAAMCN != null)
		{
			if (PDHPHNAAMCN == null)
			{
				DHKJKLMFFIG = new NILBMCKDDAI();
			}
			DHKJKLMFFIG.MergeFrom(FAGMGGJEEDO.DHKJKLMFFIG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
