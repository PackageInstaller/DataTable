using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class LGIIGBEHDLO : IMessage<LGIIGBEHDLO>, IMessage, IEquatable<LGIIGBEHDLO>, IDeepCloneable<LGIIGBEHDLO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LGIIGBEHDLO> MMNJJHHIGGP = new MessageParser<LGIIGBEHDLO>(() => new LGIIGBEHDLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNBHPLPAOIN = 1;

	private static readonly FieldCodec<CLOIODFBNAO> HLEEDNADCDD = FieldCodec.ForMessage(10u, CLOIODFBNAO.IDHIIDONIOL);

	private readonly RepeatedField<CLOIODFBNAO> BLBJKHPCBDJ = new RepeatedField<CLOIODFBNAO>();

	public const int PBFAOAKHFIH = 2;

	private static readonly MapField<uint, uint>.Codec AGIEFGCIIGP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> EPJHAMBOLNK = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LGIIGBEHDLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<CLOIODFBNAO> MHBKGNCBDFG => BLBJKHPCBDJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> IOKOLGELNGP => EPJHAMBOLNK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BLBJKHPCBDJ.CalculateSize(HLEEDNADCDD);
		num += EPJHAMBOLNK.CalculateSize(AGIEFGCIIGP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGIIGBEHDLO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LGIIGBEHDLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BLBJKHPCBDJ.Equals(FAGMGGJEEDO.BLBJKHPCBDJ))
		{
			return false;
		}
		if (!IOKOLGELNGP.Equals(FAGMGGJEEDO.IOKOLGELNGP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12477u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BLBJKHPCBDJ.GetHashCode();
		num ^= IOKOLGELNGP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
		BLBJKHPCBDJ.WriteTo(ref PIDKCNDGKEF, HLEEDNADCDD);
		EPJHAMBOLNK.WriteTo(ref PIDKCNDGKEF, AGIEFGCIIGP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGIIGBEHDLO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGIIGBEHDLO Clone()
	{
		return new LGIIGBEHDLO(this);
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
				BLBJKHPCBDJ.AddEntriesFrom(ref NJLELAOLJLP, HLEEDNADCDD);
				break;
			case 18u:
				EPJHAMBOLNK.AddEntriesFrom(ref NJLELAOLJLP, AGIEFGCIIGP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGIIGBEHDLO(LGIIGBEHDLO FAGMGGJEEDO)
		: this()
	{
		BLBJKHPCBDJ = FAGMGGJEEDO.BLBJKHPCBDJ.Clone();
		EPJHAMBOLNK = FAGMGGJEEDO.EPJHAMBOLNK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LGIIGBEHDLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BLBJKHPCBDJ.Add(FAGMGGJEEDO.BLBJKHPCBDJ);
			EPJHAMBOLNK.Add(FAGMGGJEEDO.EPJHAMBOLNK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
