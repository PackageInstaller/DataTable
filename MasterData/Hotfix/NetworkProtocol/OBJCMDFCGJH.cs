using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OBJCMDFCGJH : IMessage<OBJCMDFCGJH>, IMessage, IEquatable<OBJCMDFCGJH>, IDeepCloneable<OBJCMDFCGJH>, IBufferMessage
{
	private static readonly MessageParser<OBJCMDFCGJH> MMNJJHHIGGP = new MessageParser<OBJCMDFCGJH>(() => new OBJCMDFCGJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FHMCKMIIDHH = 1;

	private static readonly MapField<uint, uint>.Codec KHIICMPLBOK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> LECAPOAIGFA = new MapField<uint, uint>();

	public const int LOPHDPGKELC = 2;

	private static readonly MapField<uint, HOGEADCPFMJ>.Codec FNDNIPNHBHE = new MapField<uint, HOGEADCPFMJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HOGEADCPFMJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HOGEADCPFMJ> NEOAFFKAGNG = new MapField<uint, HOGEADCPFMJ>();

	public const int IELBJIBPEDC = 3;

	private uint KGHLHFCGIDJ;

	public const int IGGGKHNDEBL = 4;

	private static readonly MapField<uint, uint>.Codec LNKJFDFIOAG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> IOEPNIHGEAH = new MapField<uint, uint>();

	public const int MHPJNGALBAB = 5;

	private uint LIPCPBMOFME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OBJCMDFCGJH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HFIBKNHBNNB => LECAPOAIGFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HOGEADCPFMJ> GNFCOGGNDKE => NEOAFFKAGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOLIBPEEAEM
	{
		get
		{
			return KGHLHFCGIDJ;
		}
		set
		{
			KGHLHFCGIDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LPNHCNDAKJB => IOEPNIHGEAH;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DFFIODIDPOD
	{
		get
		{
			return LIPCPBMOFME;
		}
		set
		{
			LIPCPBMOFME = value;
		}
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
				LECAPOAIGFA.AddEntriesFrom(ref NJLELAOLJLP, KHIICMPLBOK);
				break;
			case 18u:
				NEOAFFKAGNG.AddEntriesFrom(ref NJLELAOLJLP, FNDNIPNHBHE);
				break;
			case 24u:
				HOLIBPEEAEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				IOEPNIHGEAH.AddEntriesFrom(ref NJLELAOLJLP, LNKJFDFIOAG);
				break;
			case 40u:
				DFFIODIDPOD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HFIBKNHBNNB.GetHashCode();
		num ^= GNFCOGGNDKE.GetHashCode();
		if (HOLIBPEEAEM != 0)
		{
			num ^= HOLIBPEEAEM.GetHashCode();
		}
		num ^= LPNHCNDAKJB.GetHashCode();
		if (DFFIODIDPOD != 0)
		{
			num ^= DFFIODIDPOD.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += LECAPOAIGFA.CalculateSize(KHIICMPLBOK);
		num += NEOAFFKAGNG.CalculateSize(FNDNIPNHBHE);
		if (HOLIBPEEAEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOLIBPEEAEM);
		}
		num += IOEPNIHGEAH.CalculateSize(LNKJFDFIOAG);
		if (DFFIODIDPOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFFIODIDPOD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OBJCMDFCGJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HFIBKNHBNNB.Equals(FAGMGGJEEDO.HFIBKNHBNNB))
		{
			return false;
		}
		if (!GNFCOGGNDKE.Equals(FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (HOLIBPEEAEM != FAGMGGJEEDO.HOLIBPEEAEM)
		{
			return false;
		}
		if (!LPNHCNDAKJB.Equals(FAGMGGJEEDO.LPNHCNDAKJB))
		{
			return false;
		}
		if (DFFIODIDPOD != FAGMGGJEEDO.DFFIODIDPOD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJCMDFCGJH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OBJCMDFCGJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LECAPOAIGFA.Add(FAGMGGJEEDO.LECAPOAIGFA);
			NEOAFFKAGNG.Add(FAGMGGJEEDO.NEOAFFKAGNG);
			if (FAGMGGJEEDO.HOLIBPEEAEM != 0)
			{
				HOLIBPEEAEM = FAGMGGJEEDO.HOLIBPEEAEM;
			}
			IOEPNIHGEAH.Add(FAGMGGJEEDO.IOEPNIHGEAH);
			if (FAGMGGJEEDO.DFFIODIDPOD != 0)
			{
				DFFIODIDPOD = FAGMGGJEEDO.DFFIODIDPOD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBJCMDFCGJH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LECAPOAIGFA.WriteTo(ref PIDKCNDGKEF, KHIICMPLBOK);
		NEOAFFKAGNG.WriteTo(ref PIDKCNDGKEF, FNDNIPNHBHE);
		if (HOLIBPEEAEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HOLIBPEEAEM);
		}
		IOEPNIHGEAH.WriteTo(ref PIDKCNDGKEF, LNKJFDFIOAG);
		if (DFFIODIDPOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DFFIODIDPOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJCMDFCGJH(OBJCMDFCGJH FAGMGGJEEDO)
		: this()
	{
		LECAPOAIGFA = FAGMGGJEEDO.LECAPOAIGFA.Clone();
		NEOAFFKAGNG = FAGMGGJEEDO.NEOAFFKAGNG.Clone();
		KGHLHFCGIDJ = FAGMGGJEEDO.KGHLHFCGIDJ;
		IOEPNIHGEAH = FAGMGGJEEDO.IOEPNIHGEAH.Clone();
		LIPCPBMOFME = FAGMGGJEEDO.LIPCPBMOFME;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJCMDFCGJH Clone()
	{
		return new OBJCMDFCGJH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
