using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GACFGNMHEFH : IMessage<GACFGNMHEFH>, IMessage, IEquatable<GACFGNMHEFH>, IDeepCloneable<GACFGNMHEFH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GACFGNMHEFH> MMNJJHHIGGP = new MessageParser<GACFGNMHEFH>(() => new GACFGNMHEFH());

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

	public const int LOPHDPGKELC = 5;

	private JBILIPOCDND NEOAFFKAGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GACFGNMHEFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EDBNJANLCMB> LCKPJBPHNOJ => FKKHLOBNPJF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<uint> FPDIIHPFOOC => HCIHKIKJJFC;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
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

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public JBILIPOCDND GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11891u;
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
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new JBILIPOCDND();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			}
		}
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
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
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
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GACFGNMHEFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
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
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new JBILIPOCDND();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GACFGNMHEFH FAGMGGJEEDO)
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
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GACFGNMHEFH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GACFGNMHEFH(GACFGNMHEFH FAGMGGJEEDO)
		: this()
	{
		FKKHLOBNPJF = FAGMGGJEEDO.FKKHLOBNPJF.Clone();
		HCIHKIKJJFC = FAGMGGJEEDO.HCIHKIKJJFC.Clone();
		HOEBNNGFFDM = FAGMGGJEEDO.HOEBNNGFFDM;
		PILNFILADII = FAGMGGJEEDO.PILNFILADII;
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GACFGNMHEFH Clone()
	{
		return new GACFGNMHEFH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GACFGNMHEFH);
	}
}
