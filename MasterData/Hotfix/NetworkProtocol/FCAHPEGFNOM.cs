using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FCAHPEGFNOM : IMessage<FCAHPEGFNOM>, IMessage, IEquatable<FCAHPEGFNOM>, IDeepCloneable<FCAHPEGFNOM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FCAHPEGFNOM> MMNJJHHIGGP = new MessageParser<FCAHPEGFNOM>(() => new FCAHPEGFNOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPKIHENHNJL = 1;

	private uint MDLNFMENDOM;

	public const int HGAANPLAGBE = 2;

	private static readonly MapField<int, int>.Codec GEDEPNFKKHB = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> NBFFHMNLGOC = new MapField<int, int>();

	public const int AIHNOPCBMGD = 4;

	private uint DNPAOGHKGHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FCAHPEGFNOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FAPKFNKKECK
	{
		get
		{
			return MDLNFMENDOM;
		}
		set
		{
			MDLNFMENDOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BOEHBCOLIAE => NBFFHMNLGOC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBACDPDBDBE
	{
		get
		{
			return DNPAOGHKGHG;
		}
		set
		{
			DNPAOGHKGHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FCAHPEGFNOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FAPKFNKKECK != 0)
			{
				FAPKFNKKECK = FAGMGGJEEDO.FAPKFNKKECK;
			}
			NBFFHMNLGOC.Add(FAGMGGJEEDO.NBFFHMNLGOC);
			if (FAGMGGJEEDO.LBACDPDBDBE != 0)
			{
				LBACDPDBDBE = FAGMGGJEEDO.LBACDPDBDBE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCAHPEGFNOM Clone()
	{
		return new FCAHPEGFNOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCAHPEGFNOM(FCAHPEGFNOM FAGMGGJEEDO)
		: this()
	{
		MDLNFMENDOM = FAGMGGJEEDO.MDLNFMENDOM;
		NBFFHMNLGOC = FAGMGGJEEDO.NBFFHMNLGOC.Clone();
		DNPAOGHKGHG = FAGMGGJEEDO.DNPAOGHKGHG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCAHPEGFNOM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCAHPEGFNOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FCAHPEGFNOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FAPKFNKKECK != FAGMGGJEEDO.FAPKFNKKECK)
		{
			return false;
		}
		if (!BOEHBCOLIAE.Equals(FAGMGGJEEDO.BOEHBCOLIAE))
		{
			return false;
		}
		if (LBACDPDBDBE != FAGMGGJEEDO.LBACDPDBDBE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FAPKFNKKECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FAPKFNKKECK);
		}
		NBFFHMNLGOC.WriteTo(ref PIDKCNDGKEF, GEDEPNFKKHB);
		if (LBACDPDBDBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBACDPDBDBE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FAPKFNKKECK != 0)
		{
			num ^= FAPKFNKKECK.GetHashCode();
		}
		num ^= BOEHBCOLIAE.GetHashCode();
		if (LBACDPDBDBE != 0)
		{
			num ^= LBACDPDBDBE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 22046u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FAPKFNKKECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAPKFNKKECK);
		}
		num += NBFFHMNLGOC.CalculateSize(GEDEPNFKKHB);
		if (LBACDPDBDBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBACDPDBDBE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				FAPKFNKKECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NBFFHMNLGOC.AddEntriesFrom(ref NJLELAOLJLP, GEDEPNFKKHB);
				break;
			case 32u:
				LBACDPDBDBE = NJLELAOLJLP.ReadUInt32();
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
}
