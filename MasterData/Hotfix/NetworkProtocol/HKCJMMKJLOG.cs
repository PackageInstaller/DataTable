using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKCJMMKJLOG : IMessage<HKCJMMKJLOG>, IMessage, IEquatable<HKCJMMKJLOG>, IDeepCloneable<HKCJMMKJLOG>, IBufferMessage
{
	private static readonly MessageParser<HKCJMMKJLOG> MMNJJHHIGGP = new MessageParser<HKCJMMKJLOG>(() => new HKCJMMKJLOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HJBJNINBLDH = 1;

	private static readonly FieldCodec<uint> AIOIFJNIHEM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CKJADDOFCEI = new RepeatedField<uint>();

	public const int POEPFEDCIPA = 2;

	private static readonly FieldCodec<NFGJMEPCAGM> CONOCGNDNAL = FieldCodec.ForMessage(18u, NFGJMEPCAGM.IDHIIDONIOL);

	private readonly RepeatedField<NFGJMEPCAGM> ANLIMOLPMAO = new RepeatedField<NFGJMEPCAGM>();

	public const int KJLBBEDAIBM = 3;

	private bool DAFKFFLBAPA;

	public const int KOEKFGCFMFB = 4;

	private static readonly MapField<uint, int>.Codec NHACKFPHKKN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<uint, int> GPAMNPOPFPL = new MapField<uint, int>();

	public const int AOGOAPGNMBL = 5;

	private static readonly FieldCodec<uint> NADEDPJCIFM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CEOIJBALPBN = new RepeatedField<uint>();

	public const int JCPFIHABGJF = 6;

	private uint EBCFFIJJPBG;

	public const int EGLEDADKFIH = 7;

	private static readonly FieldCodec<uint> HJELDNHAABA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> MCOIKMGGIJD = new RepeatedField<uint>();

	public const int AOMFEELIAMI = 8;

	private DBEAIPHACLO JOAMJMMGLNE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HKCJMMKJLOG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FFEKGHBPMJC => CKJADDOFCEI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NFGJMEPCAGM> MIILBLCEIFN => ANLIMOLPMAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IEDKIADHBEH
	{
		get
		{
			return DAFKFFLBAPA;
		}
		set
		{
			DAFKFFLBAPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> GCJPJIEABIH => GPAMNPOPFPL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OICIMMHAOJA => CEOIJBALPBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GCJHJEJHBKC => MCOIKMGGIJD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBEAIPHACLO DPKKCNDIHKI
	{
		get
		{
			return JOAMJMMGLNE;
		}
		set
		{
			JOAMJMMGLNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKCJMMKJLOG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKCJMMKJLOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CKJADDOFCEI.Equals(FAGMGGJEEDO.CKJADDOFCEI))
		{
			return false;
		}
		if (!ANLIMOLPMAO.Equals(FAGMGGJEEDO.ANLIMOLPMAO))
		{
			return false;
		}
		if (IEDKIADHBEH != FAGMGGJEEDO.IEDKIADHBEH)
		{
			return false;
		}
		if (!GCJPJIEABIH.Equals(FAGMGGJEEDO.GCJPJIEABIH))
		{
			return false;
		}
		if (!CEOIJBALPBN.Equals(FAGMGGJEEDO.CEOIJBALPBN))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!MCOIKMGGIJD.Equals(FAGMGGJEEDO.MCOIKMGGIJD))
		{
			return false;
		}
		if (!object.Equals(DPKKCNDIHKI, FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKCJMMKJLOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CKJADDOFCEI.CalculateSize(AIOIFJNIHEM);
		num += ANLIMOLPMAO.CalculateSize(CONOCGNDNAL);
		if (IEDKIADHBEH)
		{
			num += 2;
		}
		num += GPAMNPOPFPL.CalculateSize(NHACKFPHKKN);
		num += CEOIJBALPBN.CalculateSize(NADEDPJCIFM);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += MCOIKMGGIJD.CalculateSize(HJELDNHAABA);
		if (JOAMJMMGLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPKKCNDIHKI);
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
			case 10u:
				CKJADDOFCEI.AddEntriesFrom(ref NJLELAOLJLP, AIOIFJNIHEM);
				break;
			case 18u:
				ANLIMOLPMAO.AddEntriesFrom(ref NJLELAOLJLP, CONOCGNDNAL);
				break;
			case 24u:
				IEDKIADHBEH = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				GPAMNPOPFPL.AddEntriesFrom(ref NJLELAOLJLP, NHACKFPHKKN);
				break;
			case 40u:
			case 42u:
				CEOIJBALPBN.AddEntriesFrom(ref NJLELAOLJLP, NADEDPJCIFM);
				break;
			case 48u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				MCOIKMGGIJD.AddEntriesFrom(ref NJLELAOLJLP, HJELDNHAABA);
				break;
			case 66u:
				if (JOAMJMMGLNE == null)
				{
					DPKKCNDIHKI = new DBEAIPHACLO();
				}
				NJLELAOLJLP.ReadMessage(DPKKCNDIHKI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKCJMMKJLOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CKJADDOFCEI.Add(FAGMGGJEEDO.CKJADDOFCEI);
		ANLIMOLPMAO.Add(FAGMGGJEEDO.ANLIMOLPMAO);
		if (FAGMGGJEEDO.IEDKIADHBEH)
		{
			IEDKIADHBEH = FAGMGGJEEDO.IEDKIADHBEH;
		}
		GPAMNPOPFPL.Add(FAGMGGJEEDO.GPAMNPOPFPL);
		CEOIJBALPBN.Add(FAGMGGJEEDO.CEOIJBALPBN);
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		MCOIKMGGIJD.Add(FAGMGGJEEDO.MCOIKMGGIJD);
		if (FAGMGGJEEDO.JOAMJMMGLNE != null)
		{
			if (JOAMJMMGLNE == null)
			{
				DPKKCNDIHKI = new DBEAIPHACLO();
			}
			DPKKCNDIHKI.MergeFrom(FAGMGGJEEDO.DPKKCNDIHKI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKJADDOFCEI.WriteTo(ref PIDKCNDGKEF, AIOIFJNIHEM);
		ANLIMOLPMAO.WriteTo(ref PIDKCNDGKEF, CONOCGNDNAL);
		if (IEDKIADHBEH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IEDKIADHBEH);
		}
		GPAMNPOPFPL.WriteTo(ref PIDKCNDGKEF, NHACKFPHKKN);
		CEOIJBALPBN.WriteTo(ref PIDKCNDGKEF, NADEDPJCIFM);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		MCOIKMGGIJD.WriteTo(ref PIDKCNDGKEF, HJELDNHAABA);
		if (JOAMJMMGLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DPKKCNDIHKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKCJMMKJLOG(HKCJMMKJLOG FAGMGGJEEDO)
		: this()
	{
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI.Clone();
		ANLIMOLPMAO = FAGMGGJEEDO.ANLIMOLPMAO.Clone();
		DAFKFFLBAPA = FAGMGGJEEDO.DAFKFFLBAPA;
		GPAMNPOPFPL = FAGMGGJEEDO.GPAMNPOPFPL.Clone();
		CEOIJBALPBN = FAGMGGJEEDO.CEOIJBALPBN.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		MCOIKMGGIJD = FAGMGGJEEDO.MCOIKMGGIJD.Clone();
		JOAMJMMGLNE = ((FAGMGGJEEDO.JOAMJMMGLNE != null) ? FAGMGGJEEDO.JOAMJMMGLNE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKCJMMKJLOG Clone()
	{
		return new HKCJMMKJLOG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CKJADDOFCEI.GetHashCode();
		num ^= ANLIMOLPMAO.GetHashCode();
		if (IEDKIADHBEH)
		{
			num ^= IEDKIADHBEH.GetHashCode();
		}
		num ^= GCJPJIEABIH.GetHashCode();
		num ^= CEOIJBALPBN.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= MCOIKMGGIJD.GetHashCode();
		if (JOAMJMMGLNE != null)
		{
			num ^= DPKKCNDIHKI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
