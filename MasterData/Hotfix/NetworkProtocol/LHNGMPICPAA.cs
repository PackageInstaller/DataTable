using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHNGMPICPAA : IMessage<LHNGMPICPAA>, IMessage, IEquatable<LHNGMPICPAA>, IDeepCloneable<LHNGMPICPAA>, IBufferMessage
{
	private static readonly MessageParser<LHNGMPICPAA> MMNJJHHIGGP = new MessageParser<LHNGMPICPAA>(() => new LHNGMPICPAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private CAEGLBFAMDG CEKLNLFLDNM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int ODBGDIFLLFF = 3;

	private long HBIBAJGOENO;

	public const int NNJKPJKPNOC = 4;

	private static readonly FieldCodec<FADGOELMKNG> FGILFNKNHIP = FieldCodec.ForMessage(34u, FADGOELMKNG.IDHIIDONIOL);

	private readonly RepeatedField<FADGOELMKNG> EIDJDBKMGAN = new RepeatedField<FADGOELMKNG>();

	public const int IDNLAFJOFNE = 5;

	private static readonly FieldCodec<uint> IFNHKDJMEAJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KEMDLFAEMDO = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LHNGMPICPAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long HJOKEPJPFPD
	{
		get
		{
			return HBIBAJGOENO;
		}
		set
		{
			HBIBAJGOENO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FADGOELMKNG> OCAHJKLPGKK => EIDJDBKMGAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JKBICMBJBNH => KEMDLFAEMDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LHNGMPICPAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new CAEGLBFAMDG();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.HJOKEPJPFPD != 0L)
		{
			HJOKEPJPFPD = FAGMGGJEEDO.HJOKEPJPFPD;
		}
		EIDJDBKMGAN.Add(FAGMGGJEEDO.EIDJDBKMGAN);
		KEMDLFAEMDO.Add(FAGMGGJEEDO.KEMDLFAEMDO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHNGMPICPAA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (HJOKEPJPFPD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(HJOKEPJPFPD);
		}
		EIDJDBKMGAN.WriteTo(ref PIDKCNDGKEF, FGILFNKNHIP);
		KEMDLFAEMDO.WriteTo(ref PIDKCNDGKEF, IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHNGMPICPAA Clone()
	{
		return new LHNGMPICPAA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (HJOKEPJPFPD != 0L)
		{
			num ^= HJOKEPJPFPD.GetHashCode();
		}
		num ^= EIDJDBKMGAN.GetHashCode();
		num ^= KEMDLFAEMDO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHNGMPICPAA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHNGMPICPAA(LHNGMPICPAA FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		HBIBAJGOENO = FAGMGGJEEDO.HBIBAJGOENO;
		EIDJDBKMGAN = FAGMGGJEEDO.EIDJDBKMGAN.Clone();
		KEMDLFAEMDO = FAGMGGJEEDO.KEMDLFAEMDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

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
			case 10u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 16u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJOKEPJPFPD = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				EIDJDBKMGAN.AddEntriesFrom(ref NJLELAOLJLP, FGILFNKNHIP);
				break;
			case 40u:
			case 42u:
				KEMDLFAEMDO.AddEntriesFrom(ref NJLELAOLJLP, IFNHKDJMEAJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHNGMPICPAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (HJOKEPJPFPD != FAGMGGJEEDO.HJOKEPJPFPD)
		{
			return false;
		}
		if (!EIDJDBKMGAN.Equals(FAGMGGJEEDO.EIDJDBKMGAN))
		{
			return false;
		}
		if (!KEMDLFAEMDO.Equals(FAGMGGJEEDO.KEMDLFAEMDO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (HJOKEPJPFPD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HJOKEPJPFPD);
		}
		num += EIDJDBKMGAN.CalculateSize(FGILFNKNHIP);
		num += KEMDLFAEMDO.CalculateSize(IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
