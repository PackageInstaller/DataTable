using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DGPFKKFOGFF : IMessage<DGPFKKFOGFF>, IMessage, IEquatable<DGPFKKFOGFF>, IDeepCloneable<DGPFKKFOGFF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DGPFKKFOGFF> MMNJJHHIGGP = new MessageParser<DGPFKKFOGFF>(() => new DGPFKKFOGFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NFGFMMJNJCF = 1;

	private static readonly FieldCodec<uint> NLDIGDIFJHA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> JGGGIMKAJJM = new RepeatedField<uint>();

	public const int OAKKAGGGLML = 2;

	private static readonly MapField<uint, uint>.Codec EICGKANCNCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> NAAIPCHIMAA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DGPFKKFOGFF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KHPPBHLBPLM => JGGGIMKAJJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PMJJGOPCFGK => NAAIPCHIMAA;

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
			case 10u:
				JGGGIMKAJJM.AddEntriesFrom(ref NJLELAOLJLP, NLDIGDIFJHA);
				break;
			case 18u:
				NAAIPCHIMAA.AddEntriesFrom(ref NJLELAOLJLP, EICGKANCNCE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGPFKKFOGFF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGPFKKFOGFF(DGPFKKFOGFF FAGMGGJEEDO)
		: this()
	{
		JGGGIMKAJJM = FAGMGGJEEDO.JGGGIMKAJJM.Clone();
		NAAIPCHIMAA = FAGMGGJEEDO.NAAIPCHIMAA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JGGGIMKAJJM.CalculateSize(NLDIGDIFJHA);
		num += NAAIPCHIMAA.CalculateSize(EICGKANCNCE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JGGGIMKAJJM.GetHashCode();
		num ^= PMJJGOPCFGK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DGPFKKFOGFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JGGGIMKAJJM.Add(FAGMGGJEEDO.JGGGIMKAJJM);
			NAAIPCHIMAA.Add(FAGMGGJEEDO.NAAIPCHIMAA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGPFKKFOGFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JGGGIMKAJJM.Equals(FAGMGGJEEDO.JGGGIMKAJJM))
		{
			return false;
		}
		if (!PMJJGOPCFGK.Equals(FAGMGGJEEDO.PMJJGOPCFGK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGPFKKFOGFF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JGGGIMKAJJM.WriteTo(ref PIDKCNDGKEF, NLDIGDIFJHA);
		NAAIPCHIMAA.WriteTo(ref PIDKCNDGKEF, EICGKANCNCE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26034u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGPFKKFOGFF Clone()
	{
		return new DGPFKKFOGFF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
