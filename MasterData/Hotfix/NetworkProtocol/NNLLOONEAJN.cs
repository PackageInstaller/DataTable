using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NNLLOONEAJN : IMessage<NNLLOONEAJN>, IMessage, IEquatable<NNLLOONEAJN>, IDeepCloneable<NNLLOONEAJN>, IBufferMessage
{
	private static readonly MessageParser<NNLLOONEAJN> MMNJJHHIGGP = new MessageParser<NNLLOONEAJN>(() => new NNLLOONEAJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PPIGIEDNGOK = 1;

	private uint FAAGEKGPLAO;

	public const int NGGDOAAIJOH = 2;

	private uint BMHCGGNCFDI;

	public const int DLGLBLBPFNP = 3;

	private uint HLOHLCDGMDN;

	public const int IOOENDFMKFB = 4;

	private ICEGCOAINHF GHPIKNGJKDJ;

	public const int CFCKFKEIHOK = 5;

	private static readonly FieldCodec<uint> PGGOPPFGELH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DBCIAABINIP = new RepeatedField<uint>();

	public const int OLFJFEPIEDJ = 6;

	private static readonly FieldCodec<FBGCLIOMHED> KMHKJILKGAG = FieldCodec.ForMessage(50u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> ACJEFEGGNED = new RepeatedField<FBGCLIOMHED>();

	public const int OPHLMCBBBJG = 7;

	private static readonly FieldCodec<OHKGKALHLJG> AKDMHMOLMDL = FieldCodec.ForMessage(58u, OHKGKALHLJG.IDHIIDONIOL);

	private readonly RepeatedField<OHKGKALHLJG> OJAAJGHHJIH = new RepeatedField<OHKGKALHLJG>();

	public const int AKOHPBIMGBI = 8;

	private long HEGGMIAFPMB;

	public const int DCMCNOOKCKN = 9;

	private long DJEDMLJKGIH;

	public const int PFAGIKPDOPJ = 10;

	private static readonly MapField<uint, int>.Codec KELNMGPGAPE = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<uint, int> OHGLDGGJENA = new MapField<uint, int>();

	public const int MDIMHHKLJMI = 11;

	private DLMIHLHPLMK AMPACCEAFHO;

	public const int FHGABALJMPL = 12;

	private IDIOFNDPCHC IGHNCBPBPBG;

	public const int IHOBNNBNJDP = 13;

	private static readonly FieldCodec<uint> BAPMDIPIJFJ = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> BBGOOPCKJMJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNLLOONEAJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DIPFOJBBAKF
	{
		get
		{
			return FAAGEKGPLAO;
		}
		set
		{
			FAAGEKGPLAO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MINCOOPPMND
	{
		get
		{
			return BMHCGGNCFDI;
		}
		set
		{
			BMHCGGNCFDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICEGCOAINHF ICJLPNAMLJO
	{
		get
		{
			return GHPIKNGJKDJ;
		}
		set
		{
			GHPIKNGJKDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EJDJJAOGPIC => DBCIAABINIP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBGCLIOMHED> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OHKGKALHLJG> MKFEHHPFAPG => OJAAJGHHJIH;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LFCAABDMJFE
	{
		get
		{
			return HEGGMIAFPMB;
		}
		set
		{
			HEGGMIAFPMB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GCMMLACBKKL
	{
		get
		{
			return DJEDMLJKGIH;
		}
		set
		{
			DJEDMLJKGIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> ECLIPAKGIDO => OHGLDGGJENA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLMIHLHPLMK LOPFDOPGCMA
	{
		get
		{
			return AMPACCEAFHO;
		}
		set
		{
			AMPACCEAFHO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDIOFNDPCHC IELKOMJDCBL
	{
		get
		{
			return IGHNCBPBPBG;
		}
		set
		{
			IGHNCBPBPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NNGNNCAAOAA => BBGOOPCKJMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNLLOONEAJN(NNLLOONEAJN FAGMGGJEEDO)
		: this()
	{
		FAAGEKGPLAO = FAGMGGJEEDO.FAAGEKGPLAO;
		BMHCGGNCFDI = FAGMGGJEEDO.BMHCGGNCFDI;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		GHPIKNGJKDJ = ((FAGMGGJEEDO.GHPIKNGJKDJ != null) ? FAGMGGJEEDO.GHPIKNGJKDJ.Clone() : null);
		DBCIAABINIP = FAGMGGJEEDO.DBCIAABINIP.Clone();
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		OJAAJGHHJIH = FAGMGGJEEDO.OJAAJGHHJIH.Clone();
		HEGGMIAFPMB = FAGMGGJEEDO.HEGGMIAFPMB;
		DJEDMLJKGIH = FAGMGGJEEDO.DJEDMLJKGIH;
		OHGLDGGJENA = FAGMGGJEEDO.OHGLDGGJENA.Clone();
		AMPACCEAFHO = ((FAGMGGJEEDO.AMPACCEAFHO != null) ? FAGMGGJEEDO.AMPACCEAFHO.Clone() : null);
		IGHNCBPBPBG = ((FAGMGGJEEDO.IGHNCBPBPBG != null) ? FAGMGGJEEDO.IGHNCBPBPBG.Clone() : null);
		BBGOOPCKJMJ = FAGMGGJEEDO.BBGOOPCKJMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNLLOONEAJN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNLLOONEAJN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNLLOONEAJN Clone()
	{
		return new NNLLOONEAJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIPFOJBBAKF != 0)
		{
			num ^= DIPFOJBBAKF.GetHashCode();
		}
		if (MINCOOPPMND != 0)
		{
			num ^= MINCOOPPMND.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (GHPIKNGJKDJ != null)
		{
			num ^= ICJLPNAMLJO.GetHashCode();
		}
		num ^= DBCIAABINIP.GetHashCode();
		num ^= ACJEFEGGNED.GetHashCode();
		num ^= OJAAJGHHJIH.GetHashCode();
		if (LFCAABDMJFE != 0L)
		{
			num ^= LFCAABDMJFE.GetHashCode();
		}
		if (GCMMLACBKKL != 0L)
		{
			num ^= GCMMLACBKKL.GetHashCode();
		}
		num ^= ECLIPAKGIDO.GetHashCode();
		if (AMPACCEAFHO != null)
		{
			num ^= LOPFDOPGCMA.GetHashCode();
		}
		if (IGHNCBPBPBG != null)
		{
			num ^= IELKOMJDCBL.GetHashCode();
		}
		num ^= BBGOOPCKJMJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DIPFOJBBAKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIPFOJBBAKF);
		}
		if (MINCOOPPMND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MINCOOPPMND);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (GHPIKNGJKDJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICJLPNAMLJO);
		}
		num += DBCIAABINIP.CalculateSize(PGGOPPFGELH);
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		num += OJAAJGHHJIH.CalculateSize(AKDMHMOLMDL);
		if (LFCAABDMJFE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LFCAABDMJFE);
		}
		if (GCMMLACBKKL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GCMMLACBKKL);
		}
		num += OHGLDGGJENA.CalculateSize(KELNMGPGAPE);
		if (AMPACCEAFHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOPFDOPGCMA);
		}
		if (IGHNCBPBPBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IELKOMJDCBL);
		}
		num += BBGOOPCKJMJ.CalculateSize(BAPMDIPIJFJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NNLLOONEAJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DIPFOJBBAKF != 0)
		{
			DIPFOJBBAKF = FAGMGGJEEDO.DIPFOJBBAKF;
		}
		if (FAGMGGJEEDO.MINCOOPPMND != 0)
		{
			MINCOOPPMND = FAGMGGJEEDO.MINCOOPPMND;
		}
		if (FAGMGGJEEDO.MMDABBJGEAC != 0)
		{
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
		}
		if (FAGMGGJEEDO.GHPIKNGJKDJ != null)
		{
			if (GHPIKNGJKDJ == null)
			{
				ICJLPNAMLJO = new ICEGCOAINHF();
			}
			ICJLPNAMLJO.MergeFrom(FAGMGGJEEDO.ICJLPNAMLJO);
		}
		DBCIAABINIP.Add(FAGMGGJEEDO.DBCIAABINIP);
		ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
		OJAAJGHHJIH.Add(FAGMGGJEEDO.OJAAJGHHJIH);
		if (FAGMGGJEEDO.LFCAABDMJFE != 0L)
		{
			LFCAABDMJFE = FAGMGGJEEDO.LFCAABDMJFE;
		}
		if (FAGMGGJEEDO.GCMMLACBKKL != 0L)
		{
			GCMMLACBKKL = FAGMGGJEEDO.GCMMLACBKKL;
		}
		OHGLDGGJENA.Add(FAGMGGJEEDO.OHGLDGGJENA);
		if (FAGMGGJEEDO.AMPACCEAFHO != null)
		{
			if (AMPACCEAFHO == null)
			{
				LOPFDOPGCMA = new DLMIHLHPLMK();
			}
			LOPFDOPGCMA.MergeFrom(FAGMGGJEEDO.LOPFDOPGCMA);
		}
		if (FAGMGGJEEDO.IGHNCBPBPBG != null)
		{
			if (IGHNCBPBPBG == null)
			{
				IELKOMJDCBL = new IDIOFNDPCHC();
			}
			IELKOMJDCBL.MergeFrom(FAGMGGJEEDO.IELKOMJDCBL);
		}
		BBGOOPCKJMJ.Add(FAGMGGJEEDO.BBGOOPCKJMJ);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NNLLOONEAJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIPFOJBBAKF != FAGMGGJEEDO.DIPFOJBBAKF)
		{
			return false;
		}
		if (MINCOOPPMND != FAGMGGJEEDO.MINCOOPPMND)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!object.Equals(ICJLPNAMLJO, FAGMGGJEEDO.ICJLPNAMLJO))
		{
			return false;
		}
		if (!DBCIAABINIP.Equals(FAGMGGJEEDO.DBCIAABINIP))
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (!OJAAJGHHJIH.Equals(FAGMGGJEEDO.OJAAJGHHJIH))
		{
			return false;
		}
		if (LFCAABDMJFE != FAGMGGJEEDO.LFCAABDMJFE)
		{
			return false;
		}
		if (GCMMLACBKKL != FAGMGGJEEDO.GCMMLACBKKL)
		{
			return false;
		}
		if (!ECLIPAKGIDO.Equals(FAGMGGJEEDO.ECLIPAKGIDO))
		{
			return false;
		}
		if (!object.Equals(LOPFDOPGCMA, FAGMGGJEEDO.LOPFDOPGCMA))
		{
			return false;
		}
		if (!object.Equals(IELKOMJDCBL, FAGMGGJEEDO.IELKOMJDCBL))
		{
			return false;
		}
		if (!BBGOOPCKJMJ.Equals(FAGMGGJEEDO.BBGOOPCKJMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DIPFOJBBAKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DIPFOJBBAKF);
		}
		if (MINCOOPPMND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MINCOOPPMND);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (GHPIKNGJKDJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ICJLPNAMLJO);
		}
		DBCIAABINIP.WriteTo(ref PIDKCNDGKEF, PGGOPPFGELH);
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		OJAAJGHHJIH.WriteTo(ref PIDKCNDGKEF, AKDMHMOLMDL);
		if (LFCAABDMJFE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(LFCAABDMJFE);
		}
		if (GCMMLACBKKL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(GCMMLACBKKL);
		}
		OHGLDGGJENA.WriteTo(ref PIDKCNDGKEF, KELNMGPGAPE);
		if (AMPACCEAFHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(LOPFDOPGCMA);
		}
		if (IGHNCBPBPBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(IELKOMJDCBL);
		}
		BBGOOPCKJMJ.WriteTo(ref PIDKCNDGKEF, BAPMDIPIJFJ);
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
				DIPFOJBBAKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MINCOOPPMND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (GHPIKNGJKDJ == null)
				{
					ICJLPNAMLJO = new ICEGCOAINHF();
				}
				NJLELAOLJLP.ReadMessage(ICJLPNAMLJO);
				break;
			case 40u:
			case 42u:
				DBCIAABINIP.AddEntriesFrom(ref NJLELAOLJLP, PGGOPPFGELH);
				break;
			case 50u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 58u:
				OJAAJGHHJIH.AddEntriesFrom(ref NJLELAOLJLP, AKDMHMOLMDL);
				break;
			case 64u:
				LFCAABDMJFE = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				GCMMLACBKKL = NJLELAOLJLP.ReadInt64();
				break;
			case 82u:
				OHGLDGGJENA.AddEntriesFrom(ref NJLELAOLJLP, KELNMGPGAPE);
				break;
			case 90u:
				if (AMPACCEAFHO == null)
				{
					LOPFDOPGCMA = new DLMIHLHPLMK();
				}
				NJLELAOLJLP.ReadMessage(LOPFDOPGCMA);
				break;
			case 98u:
				if (IGHNCBPBPBG == null)
				{
					IELKOMJDCBL = new IDIOFNDPCHC();
				}
				NJLELAOLJLP.ReadMessage(IELKOMJDCBL);
				break;
			case 104u:
			case 106u:
				BBGOOPCKJMJ.AddEntriesFrom(ref NJLELAOLJLP, BAPMDIPIJFJ);
				break;
			}
		}
	}
}
