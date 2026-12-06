using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OMJOLDLEBEG : IMessage<OMJOLDLEBEG>, IMessage, IEquatable<OMJOLDLEBEG>, IDeepCloneable<OMJOLDLEBEG>, IBufferMessage
{
	private static readonly MessageParser<OMJOLDLEBEG> MMNJJHHIGGP = new MessageParser<OMJOLDLEBEG>(() => new OMJOLDLEBEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKMAALEJAJO = 1;

	private uint FHNHHMKHFDL;

	public const int LHJBCCHLLHB = 2;

	private KFPABHOKLIB OABFILPBLDD;

	public const int OLFJFEPIEDJ = 3;

	private static readonly FieldCodec<uint> KMHKJILKGAG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ACJEFEGGNED = new RepeatedField<uint>();

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	public const int EMHNLJMLCAD = 5;

	private long HGAPACCMMAA;

	public const int DPFDPANKCPK = 6;

	private static readonly MapField<uint, uint>.Codec KKELMGNGGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> HJBDMFEPMLA = new MapField<uint, uint>();

	public const int JNABEDPFGAP = 7;

	private static readonly MapField<uint, uint>.Codec JAOBKAFDKEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> AKBOALNOJHC = new MapField<uint, uint>();

	public const int OCKGNFDNJHP = 8;

	private int KMEPBMOJCCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OMJOLDLEBEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFPABHOKLIB BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DCHHBJBFKKI
	{
		get
		{
			return HGAPACCMMAA;
		}
		set
		{
			HGAPACCMMAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IEJMHKIGCLA => HJBDMFEPMLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LOMOBIKPLLF => AKBOALNOJHC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JGHOMMNALCB
	{
		get
		{
			return KMEPBMOJCCM;
		}
		set
		{
			KMEPBMOJCCM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMJOLDLEBEG(OMJOLDLEBEG FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		HGAPACCMMAA = FAGMGGJEEDO.HGAPACCMMAA;
		HJBDMFEPMLA = FAGMGGJEEDO.HJBDMFEPMLA.Clone();
		AKBOALNOJHC = FAGMGGJEEDO.AKBOALNOJHC.Clone();
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMJOLDLEBEG Clone()
	{
		return new OMJOLDLEBEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMJOLDLEBEG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OMJOLDLEBEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
			{
				NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != KFPABHOKLIB.None)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.DCHHBJBFKKI != 0L)
			{
				DCHHBJBFKKI = FAGMGGJEEDO.DCHHBJBFKKI;
			}
			HJBDMFEPMLA.Add(FAGMGGJEEDO.HJBDMFEPMLA);
			AKBOALNOJHC.Add(FAGMGGJEEDO.AKBOALNOJHC);
			if (FAGMGGJEEDO.JGHOMMNALCB != 0)
			{
				JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (BFNMHCFDELN != KFPABHOKLIB.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (DCHHBJBFKKI != 0L)
		{
			num ^= DCHHBJBFKKI.GetHashCode();
		}
		num ^= IEJMHKIGCLA.GetHashCode();
		num ^= LOMOBIKPLLF.GetHashCode();
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMJOLDLEBEG()
	{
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
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BFNMHCFDELN = (KFPABHOKLIB)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
			case 26u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				DCHHBJBFKKI = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				HJBDMFEPMLA.AddEntriesFrom(ref NJLELAOLJLP, KKELMGNGGEG);
				break;
			case 58u:
				AKBOALNOJHC.AddEntriesFrom(ref NJLELAOLJLP, JAOBKAFDKEL);
				break;
			case 64u:
				JGHOMMNALCB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (BFNMHCFDELN != KFPABHOKLIB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (DCHHBJBFKKI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DCHHBJBFKKI);
		}
		num += HJBDMFEPMLA.CalculateSize(KKELMGNGGEG);
		num += AKBOALNOJHC.CalculateSize(JAOBKAFDKEL);
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JGHOMMNALCB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (BFNMHCFDELN != KFPABHOKLIB.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (DCHHBJBFKKI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(DCHHBJBFKKI);
		}
		HJBDMFEPMLA.WriteTo(ref PIDKCNDGKEF, KKELMGNGGEG);
		AKBOALNOJHC.WriteTo(ref PIDKCNDGKEF, JAOBKAFDKEL);
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(JGHOMMNALCB);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OMJOLDLEBEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (DCHHBJBFKKI != FAGMGGJEEDO.DCHHBJBFKKI)
		{
			return false;
		}
		if (!IEJMHKIGCLA.Equals(FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (!LOMOBIKPLLF.Equals(FAGMGGJEEDO.LOMOBIKPLLF))
		{
			return false;
		}
		if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
