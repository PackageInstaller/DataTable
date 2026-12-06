using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EAEGDPPNDIP : IMessage<EAEGDPPNDIP>, IMessage, IEquatable<EAEGDPPNDIP>, IDeepCloneable<EAEGDPPNDIP>, IBufferMessage
{
	private static readonly MessageParser<EAEGDPPNDIP> MMNJJHHIGGP = new MessageParser<EAEGDPPNDIP>(() => new EAEGDPPNDIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HJBJNINBLDH = 1;

	private static readonly FieldCodec<uint> AIOIFJNIHEM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CKJADDOFCEI = new RepeatedField<uint>();

	public const int DLGLBLBPFNP = 2;

	private KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP HLOHLCDGMDN;

	public const int KOEKFGCFMFB = 3;

	private static readonly MapField<uint, int>.Codec NHACKFPHKKN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<uint, int> GPAMNPOPFPL = new MapField<uint, int>();

	public const int POEPFEDCIPA = 4;

	private static readonly FieldCodec<CACGJCOJEBI> CONOCGNDNAL = FieldCodec.ForMessage(34u, CACGJCOJEBI.IDHIIDONIOL);

	private readonly RepeatedField<CACGJCOJEBI> ANLIMOLPMAO = new RepeatedField<CACGJCOJEBI>();

	public const int HHFBKGLELAJ = 5;

	private static readonly FieldCodec<uint> IJEFKAMEBOF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JDCCCBLOGLA = new RepeatedField<uint>();

	public const int NBEBEMOHPOI = 6;

	private bool LCONNLGOMPI;

	public const int HAJBGKHJHJO = 7;

	private uint OLPHBBLKCJK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EAEGDPPNDIP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FFEKGHBPMJC => CKJADDOFCEI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> GCJPJIEABIH => GPAMNPOPFPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CACGJCOJEBI> MIILBLCEIFN => ANLIMOLPMAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HPILIGMCEDM => JDCCCBLOGLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FAKKAIBLBAL
	{
		get
		{
			return LCONNLGOMPI;
		}
		set
		{
			LCONNLGOMPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFDLLDBOFCO
	{
		get
		{
			return OLPHBBLKCJK;
		}
		set
		{
			OLPHBBLKCJK = value;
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
	public EAEGDPPNDIP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CKJADDOFCEI.CalculateSize(AIOIFJNIHEM);
		if (MMDABBJGEAC != KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MMDABBJGEAC);
		}
		num += GPAMNPOPFPL.CalculateSize(NHACKFPHKKN);
		num += ANLIMOLPMAO.CalculateSize(CONOCGNDNAL);
		num += JDCCCBLOGLA.CalculateSize(IJEFKAMEBOF);
		if (FAKKAIBLBAL)
		{
			num += 2;
		}
		if (PFDLLDBOFCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDLLDBOFCO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAEGDPPNDIP Clone()
	{
		return new EAEGDPPNDIP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAEGDPPNDIP(EAEGDPPNDIP FAGMGGJEEDO)
		: this()
	{
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI.Clone();
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		GPAMNPOPFPL = FAGMGGJEEDO.GPAMNPOPFPL.Clone();
		ANLIMOLPMAO = FAGMGGJEEDO.ANLIMOLPMAO.Clone();
		JDCCCBLOGLA = FAGMGGJEEDO.JDCCCBLOGLA.Clone();
		LCONNLGOMPI = FAGMGGJEEDO.LCONNLGOMPI;
		OLPHBBLKCJK = FAGMGGJEEDO.OLPHBBLKCJK;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKJADDOFCEI.WriteTo(ref PIDKCNDGKEF, AIOIFJNIHEM);
		if (MMDABBJGEAC != KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)MMDABBJGEAC);
		}
		GPAMNPOPFPL.WriteTo(ref PIDKCNDGKEF, NHACKFPHKKN);
		ANLIMOLPMAO.WriteTo(ref PIDKCNDGKEF, CONOCGNDNAL);
		JDCCCBLOGLA.WriteTo(ref PIDKCNDGKEF, IJEFKAMEBOF);
		if (FAKKAIBLBAL)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(FAKKAIBLBAL);
		}
		if (PFDLLDBOFCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PFDLLDBOFCO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EAEGDPPNDIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CKJADDOFCEI.Add(FAGMGGJEEDO.CKJADDOFCEI);
			if (FAGMGGJEEDO.MMDABBJGEAC != KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Default)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			GPAMNPOPFPL.Add(FAGMGGJEEDO.GPAMNPOPFPL);
			ANLIMOLPMAO.Add(FAGMGGJEEDO.ANLIMOLPMAO);
			JDCCCBLOGLA.Add(FAGMGGJEEDO.JDCCCBLOGLA);
			if (FAGMGGJEEDO.FAKKAIBLBAL)
			{
				FAKKAIBLBAL = FAGMGGJEEDO.FAKKAIBLBAL;
			}
			if (FAGMGGJEEDO.PFDLLDBOFCO != 0)
			{
				PFDLLDBOFCO = FAGMGGJEEDO.PFDLLDBOFCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
			case 10u:
				CKJADDOFCEI.AddEntriesFrom(ref NJLELAOLJLP, AIOIFJNIHEM);
				break;
			case 16u:
				MMDABBJGEAC = (KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				GPAMNPOPFPL.AddEntriesFrom(ref NJLELAOLJLP, NHACKFPHKKN);
				break;
			case 34u:
				ANLIMOLPMAO.AddEntriesFrom(ref NJLELAOLJLP, CONOCGNDNAL);
				break;
			case 40u:
			case 42u:
				JDCCCBLOGLA.AddEntriesFrom(ref NJLELAOLJLP, IJEFKAMEBOF);
				break;
			case 48u:
				FAKKAIBLBAL = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				PFDLLDBOFCO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAEGDPPNDIP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EAEGDPPNDIP FAGMGGJEEDO)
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
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!GCJPJIEABIH.Equals(FAGMGGJEEDO.GCJPJIEABIH))
		{
			return false;
		}
		if (!ANLIMOLPMAO.Equals(FAGMGGJEEDO.ANLIMOLPMAO))
		{
			return false;
		}
		if (!JDCCCBLOGLA.Equals(FAGMGGJEEDO.JDCCCBLOGLA))
		{
			return false;
		}
		if (FAKKAIBLBAL != FAGMGGJEEDO.FAKKAIBLBAL)
		{
			return false;
		}
		if (PFDLLDBOFCO != FAGMGGJEEDO.PFDLLDBOFCO)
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
		num ^= CKJADDOFCEI.GetHashCode();
		if (MMDABBJGEAC != KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= GCJPJIEABIH.GetHashCode();
		num ^= ANLIMOLPMAO.GetHashCode();
		num ^= JDCCCBLOGLA.GetHashCode();
		if (FAKKAIBLBAL)
		{
			num ^= FAKKAIBLBAL.GetHashCode();
		}
		if (PFDLLDBOFCO != 0)
		{
			num ^= PFDLLDBOFCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
