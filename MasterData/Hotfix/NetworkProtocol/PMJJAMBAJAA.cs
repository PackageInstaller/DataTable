using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PMJJAMBAJAA : IMessage<PMJJAMBAJAA>, IMessage, IEquatable<PMJJAMBAJAA>, IDeepCloneable<PMJJAMBAJAA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PMJJAMBAJAA> MMNJJHHIGGP = new MessageParser<PMJJAMBAJAA>(() => new PMJJAMBAJAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GNJFCIHMCLJ = 1;

	private uint KFEBBKIIIDA;

	public const int CBDKANIEJJC = 2;

	private static readonly MapField<uint, uint>.Codec LIIINDMBGHI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> LDJBBOBCAPM = new MapField<uint, uint>();

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PMJJAMBAJAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAFMICJIPDF
	{
		get
		{
			return KFEBBKIIIDA;
		}
		set
		{
			KFEBBKIIIDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MCACIJBFFEH => LDJBBOBCAPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20517u;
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
				KAFMICJIPDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LDJBBOBCAPM.AddEntriesFrom(ref NJLELAOLJLP, LIIINDMBGHI);
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMJJAMBAJAA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PMJJAMBAJAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KAFMICJIPDF != FAGMGGJEEDO.KAFMICJIPDF)
		{
			return false;
		}
		if (!MCACIJBFFEH.Equals(FAGMGGJEEDO.MCACIJBFFEH))
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMJJAMBAJAA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KAFMICJIPDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAFMICJIPDF);
		}
		num += LDJBBOBCAPM.CalculateSize(LIIINDMBGHI);
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMJJAMBAJAA(PMJJAMBAJAA FAGMGGJEEDO)
		: this()
	{
		KFEBBKIIIDA = FAGMGGJEEDO.KFEBBKIIIDA;
		LDJBBOBCAPM = FAGMGGJEEDO.LDJBBOBCAPM.Clone();
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMJJAMBAJAA Clone()
	{
		return new PMJJAMBAJAA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KAFMICJIPDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KAFMICJIPDF);
		}
		LDJBBOBCAPM.WriteTo(ref PIDKCNDGKEF, LIIINDMBGHI);
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (KAFMICJIPDF != 0)
		{
			num ^= KAFMICJIPDF.GetHashCode();
		}
		num ^= MCACIJBFFEH.GetHashCode();
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMJJAMBAJAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KAFMICJIPDF != 0)
			{
				KAFMICJIPDF = FAGMGGJEEDO.KAFMICJIPDF;
			}
			LDJBBOBCAPM.Add(FAGMGGJEEDO.LDJBBOBCAPM);
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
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
