using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MMKNPKIIDFA : IMessage<MMKNPKIIDFA>, IMessage, IEquatable<MMKNPKIIDFA>, IDeepCloneable<MMKNPKIIDFA>, IBufferMessage
{
	private static readonly MessageParser<MMKNPKIIDFA> MMNJJHHIGGP = new MessageParser<MMKNPKIIDFA>(() => new MMKNPKIIDFA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int AFGMHBGNJGJ = 2;

	private BNDOBNBJFBP PFKMENHJJGC;

	public const int FBFKJFEFFEM = 4;

	private static readonly FieldCodec<DHBILMGKDOF> CBLONKBOOGN = FieldCodec.ForMessage(34u, DHBILMGKDOF.IDHIIDONIOL);

	private readonly RepeatedField<DHBILMGKDOF> PKFJNHBIKOI = new RepeatedField<DHBILMGKDOF>();

	public const int OFLGMJIIMCD = 5;

	private static readonly FieldCodec<BKLKBBMDOEK> AGBIBMABFPC = FieldCodec.ForMessage(42u, BKLKBBMDOEK.IDHIIDONIOL);

	private readonly RepeatedField<BKLKBBMDOEK> AHLBKJIIMGN = new RepeatedField<BKLKBBMDOEK>();

	public const int PFDBLELNPFN = 6;

	private static readonly FieldCodec<ALGPLACKJBH> PAHDBKJOPMG = FieldCodec.ForMessage(50u, ALGPLACKJBH.IDHIIDONIOL);

	private readonly RepeatedField<ALGPLACKJBH> OOFBAJAONDG = new RepeatedField<ALGPLACKJBH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MMKNPKIIDFA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP GPHDCFACILF
	{
		get
		{
			return PFKMENHJJGC;
		}
		set
		{
			PFKMENHJJGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DHBILMGKDOF> LGFMDEONNHI => PKFJNHBIKOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BKLKBBMDOEK> LBGJIAPKMDE => AHLBKJIIMGN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ALGPLACKJBH> PNEHGJGMHPK => OOFBAJAONDG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (PFKMENHJJGC != null)
		{
			num ^= GPHDCFACILF.GetHashCode();
		}
		num ^= PKFJNHBIKOI.GetHashCode();
		num ^= AHLBKJIIMGN.GetHashCode();
		num ^= OOFBAJAONDG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMKNPKIIDFA Clone()
	{
		return new MMKNPKIIDFA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MMKNPKIIDFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (!object.Equals(GPHDCFACILF, FAGMGGJEEDO.GPHDCFACILF))
		{
			return false;
		}
		if (!PKFJNHBIKOI.Equals(FAGMGGJEEDO.PKFJNHBIKOI))
		{
			return false;
		}
		if (!AHLBKJIIMGN.Equals(FAGMGGJEEDO.AHLBKJIIMGN))
		{
			return false;
		}
		if (!OOFBAJAONDG.Equals(FAGMGGJEEDO.OOFBAJAONDG))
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
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (PFKMENHJJGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPHDCFACILF);
		}
		num += PKFJNHBIKOI.CalculateSize(CBLONKBOOGN);
		num += AHLBKJIIMGN.CalculateSize(AGBIBMABFPC);
		num += OOFBAJAONDG.CalculateSize(PAHDBKJOPMG);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMKNPKIIDFA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMKNPKIIDFA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MMKNPKIIDFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		if (FAGMGGJEEDO.PFKMENHJJGC != null)
		{
			if (PFKMENHJJGC == null)
			{
				GPHDCFACILF = new BNDOBNBJFBP();
			}
			GPHDCFACILF.MergeFrom(FAGMGGJEEDO.GPHDCFACILF);
		}
		PKFJNHBIKOI.Add(FAGMGGJEEDO.PKFJNHBIKOI);
		AHLBKJIIMGN.Add(FAGMGGJEEDO.AHLBKJIIMGN);
		OOFBAJAONDG.Add(FAGMGGJEEDO.OOFBAJAONDG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (PFKMENHJJGC == null)
				{
					GPHDCFACILF = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(GPHDCFACILF);
				break;
			case 34u:
				PKFJNHBIKOI.AddEntriesFrom(ref NJLELAOLJLP, CBLONKBOOGN);
				break;
			case 42u:
				AHLBKJIIMGN.AddEntriesFrom(ref NJLELAOLJLP, AGBIBMABFPC);
				break;
			case 50u:
				OOFBAJAONDG.AddEntriesFrom(ref NJLELAOLJLP, PAHDBKJOPMG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMKNPKIIDFA(MMKNPKIIDFA FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		PFKMENHJJGC = ((FAGMGGJEEDO.PFKMENHJJGC != null) ? FAGMGGJEEDO.PFKMENHJJGC.Clone() : null);
		PKFJNHBIKOI = FAGMGGJEEDO.PKFJNHBIKOI.Clone();
		AHLBKJIIMGN = FAGMGGJEEDO.AHLBKJIIMGN.Clone();
		OOFBAJAONDG = FAGMGGJEEDO.OOFBAJAONDG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (PFKMENHJJGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GPHDCFACILF);
		}
		PKFJNHBIKOI.WriteTo(ref PIDKCNDGKEF, CBLONKBOOGN);
		AHLBKJIIMGN.WriteTo(ref PIDKCNDGKEF, AGBIBMABFPC);
		OOFBAJAONDG.WriteTo(ref PIDKCNDGKEF, PAHDBKJOPMG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
