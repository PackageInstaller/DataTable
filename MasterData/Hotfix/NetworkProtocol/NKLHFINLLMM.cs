using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NKLHFINLLMM : IMessage<NKLHFINLLMM>, IMessage, IEquatable<NKLHFINLLMM>, IDeepCloneable<NKLHFINLLMM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NKLHFINLLMM> MMNJJHHIGGP = new MessageParser<NKLHFINLLMM>(() => new NKLHFINLLMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NODHOABCGJB = 1;

	private static readonly MapField<uint, uint>.Codec FBFGILGNNFC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> CJJPPCHKFNI = new MapField<uint, uint>();

	public const int EAEDNPFALLN = 7;

	private static readonly MapField<uint, DGPADCCEAIN>.Codec JILJMEELNEC = new MapField<uint, DGPADCCEAIN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DGPADCCEAIN.IDHIIDONIOL), 58u);

	private readonly MapField<uint, DGPADCCEAIN> JIICBPILBFO = new MapField<uint, DGPADCCEAIN>();

	public const int MGPHPIAJPHE = 8;

	private APFCNDMIIBI HBCBFDGPCKE;

	public const int GGNFEIBBPAE = 10;

	private static readonly FieldCodec<KLKAEDIJJHO> FKKBNOAFKIH = FieldCodec.ForMessage(82u, KLKAEDIJJHO.IDHIIDONIOL);

	private readonly RepeatedField<KLKAEDIJJHO> LFIBIFDKIJI = new RepeatedField<KLKAEDIJJHO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NKLHFINLLMM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PHLMOMKOHOP => CJJPPCHKFNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DGPADCCEAIN> IIPLJJGIPHD => JIICBPILBFO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APFCNDMIIBI ACDACCOFKCK
	{
		get
		{
			return HBCBFDGPCKE;
		}
		set
		{
			HBCBFDGPCKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KLKAEDIJJHO> DBGNBONIJGO => LFIBIFDKIJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJJPPCHKFNI.WriteTo(ref PIDKCNDGKEF, FBFGILGNNFC);
		JIICBPILBFO.WriteTo(ref PIDKCNDGKEF, JILJMEELNEC);
		if (HBCBFDGPCKE != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ACDACCOFKCK);
		}
		LFIBIFDKIJI.WriteTo(ref PIDKCNDGKEF, FKKBNOAFKIH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHLMOMKOHOP.GetHashCode();
		num ^= IIPLJJGIPHD.GetHashCode();
		if (HBCBFDGPCKE != null)
		{
			num ^= ACDACCOFKCK.GetHashCode();
		}
		num ^= LFIBIFDKIJI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKLHFINLLMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CJJPPCHKFNI.Add(FAGMGGJEEDO.CJJPPCHKFNI);
		JIICBPILBFO.Add(FAGMGGJEEDO.JIICBPILBFO);
		if (FAGMGGJEEDO.HBCBFDGPCKE != null)
		{
			if (HBCBFDGPCKE == null)
			{
				ACDACCOFKCK = new APFCNDMIIBI();
			}
			ACDACCOFKCK.MergeFrom(FAGMGGJEEDO.ACDACCOFKCK);
		}
		LFIBIFDKIJI.Add(FAGMGGJEEDO.LFIBIFDKIJI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKLHFINLLMM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NKLHFINLLMM FAGMGGJEEDO)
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
		if (!IIPLJJGIPHD.Equals(FAGMGGJEEDO.IIPLJJGIPHD))
		{
			return false;
		}
		if (!object.Equals(ACDACCOFKCK, FAGMGGJEEDO.ACDACCOFKCK))
		{
			return false;
		}
		if (!LFIBIFDKIJI.Equals(FAGMGGJEEDO.LFIBIFDKIJI))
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
			case 58u:
				JIICBPILBFO.AddEntriesFrom(ref NJLELAOLJLP, JILJMEELNEC);
				break;
			case 66u:
				if (HBCBFDGPCKE == null)
				{
					ACDACCOFKCK = new APFCNDMIIBI();
				}
				NJLELAOLJLP.ReadMessage(ACDACCOFKCK);
				break;
			case 82u:
				LFIBIFDKIJI.AddEntriesFrom(ref NJLELAOLJLP, FKKBNOAFKIH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKLHFINLLMM);
	}

	public uint KGGCAEPMFHB()
	{
		return 12115u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKLHFINLLMM Clone()
	{
		return new NKLHFINLLMM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CJJPPCHKFNI.CalculateSize(FBFGILGNNFC);
		num += JIICBPILBFO.CalculateSize(JILJMEELNEC);
		if (HBCBFDGPCKE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDACCOFKCK);
		}
		num += LFIBIFDKIJI.CalculateSize(FKKBNOAFKIH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKLHFINLLMM(NKLHFINLLMM FAGMGGJEEDO)
		: this()
	{
		CJJPPCHKFNI = FAGMGGJEEDO.CJJPPCHKFNI.Clone();
		JIICBPILBFO = FAGMGGJEEDO.JIICBPILBFO.Clone();
		HBCBFDGPCKE = ((FAGMGGJEEDO.HBCBFDGPCKE != null) ? FAGMGGJEEDO.HBCBFDGPCKE.Clone() : null);
		LFIBIFDKIJI = FAGMGGJEEDO.LFIBIFDKIJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
