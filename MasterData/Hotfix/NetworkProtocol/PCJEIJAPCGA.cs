using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PCJEIJAPCGA : IMessage<PCJEIJAPCGA>, IMessage, IEquatable<PCJEIJAPCGA>, IDeepCloneable<PCJEIJAPCGA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PCJEIJAPCGA> MMNJJHHIGGP = new MessageParser<PCJEIJAPCGA>(() => new PCJEIJAPCGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJKNAADOOHC = 1;

	private uint MEOKILPIJBK;

	public const int HDNBIJHEKMD = 2;

	private MAJJKGOBIAC.LCJGKPGCDHA.LEMMICCELMI CACEIAJJKIK;

	public const int JKNGKMLHHJC = 3;

	private static readonly FieldCodec<MKHECBNKFHP> NCAKCEDPMDG = FieldCodec.ForMessage(26u, MKHECBNKFHP.IDHIIDONIOL);

	private readonly RepeatedField<MKHECBNKFHP> IEHIGGJDGAB = new RepeatedField<MKHECBNKFHP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PCJEIJAPCGA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(121);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAJJKGOBIAC.LCJGKPGCDHA.LEMMICCELMI NEOEFDAGDKA
	{
		get
		{
			return CACEIAJJKIK;
		}
		set
		{
			CACEIAJJKIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MKHECBNKFHP> GJPPMAPDKKF => IEHIGGJDGAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (CACEIAJJKIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEOEFDAGDKA);
		}
		num += IEHIGGJDGAB.CalculateSize(NCAKCEDPMDG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCJEIJAPCGA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (CACEIAJJKIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NEOEFDAGDKA);
		}
		IEHIGGJDGAB.WriteTo(ref PIDKCNDGKEF, NCAKCEDPMDG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCJEIJAPCGA(PCJEIJAPCGA FAGMGGJEEDO)
		: this()
	{
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		CACEIAJJKIK = ((FAGMGGJEEDO.CACEIAJJKIK != null) ? FAGMGGJEEDO.CACEIAJJKIK.Clone() : null);
		IEHIGGJDGAB = FAGMGGJEEDO.IEHIGGJDGAB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCJEIJAPCGA Clone()
	{
		return new PCJEIJAPCGA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCJEIJAPCGA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PCJEIJAPCGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
		{
			ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
		}
		if (FAGMGGJEEDO.CACEIAJJKIK != null)
		{
			if (CACEIAJJKIK == null)
			{
				NEOEFDAGDKA = new MAJJKGOBIAC.LCJGKPGCDHA.LEMMICCELMI();
			}
			NEOEFDAGDKA.MergeFrom(FAGMGGJEEDO.NEOEFDAGDKA);
		}
		IEHIGGJDGAB.Add(FAGMGGJEEDO.IEHIGGJDGAB);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PCJEIJAPCGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (!object.Equals(NEOEFDAGDKA, FAGMGGJEEDO.NEOEFDAGDKA))
		{
			return false;
		}
		if (!IEHIGGJDGAB.Equals(FAGMGGJEEDO.IEHIGGJDGAB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (CACEIAJJKIK != null)
		{
			num ^= NEOEFDAGDKA.GetHashCode();
		}
		num ^= IEHIGGJDGAB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CACEIAJJKIK == null)
				{
					NEOEFDAGDKA = new MAJJKGOBIAC.LCJGKPGCDHA.LEMMICCELMI();
				}
				NJLELAOLJLP.ReadMessage(NEOEFDAGDKA);
				break;
			case 26u:
				IEHIGGJDGAB.AddEntriesFrom(ref NJLELAOLJLP, NCAKCEDPMDG);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20021u;
	}
}
