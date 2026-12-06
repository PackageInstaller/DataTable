using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NCNFOFNIODA : IMessage<NCNFOFNIODA>, IMessage, IEquatable<NCNFOFNIODA>, IDeepCloneable<NCNFOFNIODA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NCNFOFNIODA> MMNJJHHIGGP = new MessageParser<NCNFOFNIODA>(() => new NCNFOFNIODA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHOOJMDLAOH = 1;

	private static readonly MapField<uint, EDBNJANLCMB>.Codec MKEGBOALBHO = new MapField<uint, EDBNJANLCMB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EDBNJANLCMB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EDBNJANLCMB> FKKHLOBNPJF = new MapField<uint, EDBNJANLCMB>();

	public const int HLOCJIAHDMP = 2;

	private static readonly FieldCodec<uint> JKPOMLHNLCH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HCIHKIKJJFC = new RepeatedField<uint>();

	public const int OICCHLHIIBM = 3;

	private long HOEBNNGFFDM;

	public const int DKPGEFEGFAP = 4;

	private bool PILNFILADII;

	public const int GNFAPHMOFKI = 5;

	private static readonly MapField<uint, uint>.Codec KOHAKODIHMM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> ABONCFLKOMP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NCNFOFNIODA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EDBNJANLCMB> LCKPJBPHNOJ => FKKHLOBNPJF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FPDIIHPFOOC => HCIHKIKJJFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PPELOIEOFMO
	{
		get
		{
			return HOEBNNGFFDM;
		}
		set
		{
			HOEBNNGFFDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AAOHFBBANHG
	{
		get
		{
			return PILNFILADII;
		}
		set
		{
			PILNFILADII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> HECIANNKDEB => ABONCFLKOMP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCNFOFNIODA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FKKHLOBNPJF.CalculateSize(MKEGBOALBHO);
		num += HCIHKIKJJFC.CalculateSize(JKPOMLHNLCH);
		if (PPELOIEOFMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PPELOIEOFMO);
		}
		if (AAOHFBBANHG)
		{
			num += 2;
		}
		num += ABONCFLKOMP.CalculateSize(KOHAKODIHMM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public bool Equals(NCNFOFNIODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCKPJBPHNOJ.Equals(FAGMGGJEEDO.LCKPJBPHNOJ))
		{
			return false;
		}
		if (!HCIHKIKJJFC.Equals(FAGMGGJEEDO.HCIHKIKJJFC))
		{
			return false;
		}
		if (PPELOIEOFMO != FAGMGGJEEDO.PPELOIEOFMO)
		{
			return false;
		}
		if (AAOHFBBANHG != FAGMGGJEEDO.AAOHFBBANHG)
		{
			return false;
		}
		if (!HECIANNKDEB.Equals(FAGMGGJEEDO.HECIANNKDEB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NCNFOFNIODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FKKHLOBNPJF.Add(FAGMGGJEEDO.FKKHLOBNPJF);
			HCIHKIKJJFC.Add(FAGMGGJEEDO.HCIHKIKJJFC);
			if (FAGMGGJEEDO.PPELOIEOFMO != 0L)
			{
				PPELOIEOFMO = FAGMGGJEEDO.PPELOIEOFMO;
			}
			if (FAGMGGJEEDO.AAOHFBBANHG)
			{
				AAOHFBBANHG = FAGMGGJEEDO.AAOHFBBANHG;
			}
			ABONCFLKOMP.Add(FAGMGGJEEDO.ABONCFLKOMP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCKPJBPHNOJ.GetHashCode();
		num ^= HCIHKIKJJFC.GetHashCode();
		if (PPELOIEOFMO != 0L)
		{
			num ^= PPELOIEOFMO.GetHashCode();
		}
		if (AAOHFBBANHG)
		{
			num ^= AAOHFBBANHG.GetHashCode();
		}
		num ^= HECIANNKDEB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FKKHLOBNPJF.WriteTo(ref PIDKCNDGKEF, MKEGBOALBHO);
		HCIHKIKJJFC.WriteTo(ref PIDKCNDGKEF, JKPOMLHNLCH);
		if (PPELOIEOFMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(PPELOIEOFMO);
		}
		if (AAOHFBBANHG)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AAOHFBBANHG);
		}
		ABONCFLKOMP.WriteTo(ref PIDKCNDGKEF, KOHAKODIHMM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCNFOFNIODA Clone()
	{
		return new NCNFOFNIODA(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11893u;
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
				FKKHLOBNPJF.AddEntriesFrom(ref NJLELAOLJLP, MKEGBOALBHO);
				break;
			case 16u:
			case 18u:
				HCIHKIKJJFC.AddEntriesFrom(ref NJLELAOLJLP, JKPOMLHNLCH);
				break;
			case 24u:
				PPELOIEOFMO = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				AAOHFBBANHG = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				ABONCFLKOMP.AddEntriesFrom(ref NJLELAOLJLP, KOHAKODIHMM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCNFOFNIODA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCNFOFNIODA(NCNFOFNIODA FAGMGGJEEDO)
		: this()
	{
		FKKHLOBNPJF = FAGMGGJEEDO.FKKHLOBNPJF.Clone();
		HCIHKIKJJFC = FAGMGGJEEDO.HCIHKIKJJFC.Clone();
		HOEBNNGFFDM = FAGMGGJEEDO.HOEBNNGFFDM;
		PILNFILADII = FAGMGGJEEDO.PILNFILADII;
		ABONCFLKOMP = FAGMGGJEEDO.ABONCFLKOMP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
