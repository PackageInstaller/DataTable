using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NHIHBMKOGFK : IMessage<NHIHBMKOGFK>, IMessage, IEquatable<NHIHBMKOGFK>, IDeepCloneable<NHIHBMKOGFK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NHIHBMKOGFK> MMNJJHHIGGP = new MessageParser<NHIHBMKOGFK>(() => new NHIHBMKOGFK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DBDPBLCIFFM = 1;

	private bool DKCNHBKEMEC;

	public const int BMLEDNPPINP = 2;

	private static readonly FieldCodec<AACKFODDAAE> MCLPGFGHODD = FieldCodec.ForMessage(18u, AACKFODDAAE.IDHIIDONIOL);

	private readonly RepeatedField<AACKFODDAAE> KBKKDHIAHBP = new RepeatedField<AACKFODDAAE>();

	public const int MPNDHIBMCKI = 3;

	private static readonly FieldCodec<AACKFODDAAE> HNHDLMNKCFJ = FieldCodec.ForMessage(26u, AACKFODDAAE.IDHIIDONIOL);

	private readonly RepeatedField<AACKFODDAAE> MJBKNEMNBCM = new RepeatedField<AACKFODDAAE>();

	public const int LDAHEMDJCPF = 4;

	private static readonly FieldCodec<AACKFODDAAE> JKAKHMGIKCJ = FieldCodec.ForMessage(34u, AACKFODDAAE.IDHIIDONIOL);

	private readonly RepeatedField<AACKFODDAAE> KJMEHECMDOI = new RepeatedField<AACKFODDAAE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NHIHBMKOGFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CLMHKIKNFKA
	{
		get
		{
			return DKCNHBKEMEC;
		}
		set
		{
			DKCNHBKEMEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AACKFODDAAE> PBFFDMABBIJ => KBKKDHIAHBP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<AACKFODDAAE> ALIGGBMBFLG => MJBKNEMNBCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AACKFODDAAE> EBDIAJLCGJC => KJMEHECMDOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CLMHKIKNFKA)
		{
			num += 2;
		}
		num += KBKKDHIAHBP.CalculateSize(MCLPGFGHODD);
		num += MJBKNEMNBCM.CalculateSize(HNHDLMNKCFJ);
		num += KJMEHECMDOI.CalculateSize(JKAKHMGIKCJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLMHKIKNFKA)
		{
			num ^= CLMHKIKNFKA.GetHashCode();
		}
		num ^= KBKKDHIAHBP.GetHashCode();
		num ^= MJBKNEMNBCM.GetHashCode();
		num ^= KJMEHECMDOI.GetHashCode();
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
				CLMHKIKNFKA = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				KBKKDHIAHBP.AddEntriesFrom(ref NJLELAOLJLP, MCLPGFGHODD);
				break;
			case 26u:
				MJBKNEMNBCM.AddEntriesFrom(ref NJLELAOLJLP, HNHDLMNKCFJ);
				break;
			case 34u:
				KJMEHECMDOI.AddEntriesFrom(ref NJLELAOLJLP, JKAKHMGIKCJ);
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CLMHKIKNFKA)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(CLMHKIKNFKA);
		}
		KBKKDHIAHBP.WriteTo(ref PIDKCNDGKEF, MCLPGFGHODD);
		MJBKNEMNBCM.WriteTo(ref PIDKCNDGKEF, HNHDLMNKCFJ);
		KJMEHECMDOI.WriteTo(ref PIDKCNDGKEF, JKAKHMGIKCJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHIHBMKOGFK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHIHBMKOGFK Clone()
	{
		return new NHIHBMKOGFK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHIHBMKOGFK);
	}

	public uint KGGCAEPMFHB()
	{
		return 10201u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NHIHBMKOGFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CLMHKIKNFKA != FAGMGGJEEDO.CLMHKIKNFKA)
		{
			return false;
		}
		if (!KBKKDHIAHBP.Equals(FAGMGGJEEDO.KBKKDHIAHBP))
		{
			return false;
		}
		if (!MJBKNEMNBCM.Equals(FAGMGGJEEDO.MJBKNEMNBCM))
		{
			return false;
		}
		if (!KJMEHECMDOI.Equals(FAGMGGJEEDO.KJMEHECMDOI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NHIHBMKOGFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CLMHKIKNFKA)
			{
				CLMHKIKNFKA = FAGMGGJEEDO.CLMHKIKNFKA;
			}
			KBKKDHIAHBP.Add(FAGMGGJEEDO.KBKKDHIAHBP);
			MJBKNEMNBCM.Add(FAGMGGJEEDO.MJBKNEMNBCM);
			KJMEHECMDOI.Add(FAGMGGJEEDO.KJMEHECMDOI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public NHIHBMKOGFK(NHIHBMKOGFK FAGMGGJEEDO)
		: this()
	{
		DKCNHBKEMEC = FAGMGGJEEDO.DKCNHBKEMEC;
		KBKKDHIAHBP = FAGMGGJEEDO.KBKKDHIAHBP.Clone();
		MJBKNEMNBCM = FAGMGGJEEDO.MJBKNEMNBCM.Clone();
		KJMEHECMDOI = FAGMGGJEEDO.KJMEHECMDOI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
