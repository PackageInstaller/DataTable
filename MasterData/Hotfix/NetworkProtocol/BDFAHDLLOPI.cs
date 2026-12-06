using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BDFAHDLLOPI : IMessage<BDFAHDLLOPI>, IMessage, IEquatable<BDFAHDLLOPI>, IDeepCloneable<BDFAHDLLOPI>, IBufferMessage
{
	private static readonly MessageParser<BDFAHDLLOPI> MMNJJHHIGGP = new MessageParser<BDFAHDLLOPI>(() => new BDFAHDLLOPI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FOCDOEAPNAD = 2;

	private static readonly MapField<uint, LAKMNJLMEML>.Codec LGBMKDKEDFA = new MapField<uint, LAKMNJLMEML>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LAKMNJLMEML.IDHIIDONIOL), 18u);

	private readonly MapField<uint, LAKMNJLMEML> LOPKKPJBILG = new MapField<uint, LAKMNJLMEML>();

	public const int GIMCMGBDADO = 3;

	private uint NAJGFJAGDGJ;

	public const int LJOMFPOFGAP = 4;

	private AIBBIKEOIOJ HAJDGCNJDHL;

	public const int DEFEOEMFAFD = 5;

	private static readonly FieldCodec<KBPGCGPOPJD> KJJEKHDFJME = FieldCodec.ForMessage(42u, KBPGCGPOPJD.IDHIIDONIOL);

	private readonly RepeatedField<KBPGCGPOPJD> HPGHEDFKANN = new RepeatedField<KBPGCGPOPJD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BDFAHDLLOPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityAmoTescoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LAKMNJLMEML> CIJGIKIIAJC => LOPKKPJBILG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIBBIKEOIOJ LFADKDHKKMA
	{
		get
		{
			return HAJDGCNJDHL;
		}
		set
		{
			HAJDGCNJDHL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KBPGCGPOPJD> ACCOADBDKEM => HPGHEDFKANN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CIJGIKIIAJC.GetHashCode();
		if (BEILDEGLDFI != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (HAJDGCNJDHL != null)
		{
			num ^= LFADKDHKKMA.GetHashCode();
		}
		num ^= HPGHEDFKANN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFAHDLLOPI(BDFAHDLLOPI FAGMGGJEEDO)
		: this()
	{
		LOPKKPJBILG = FAGMGGJEEDO.LOPKKPJBILG.Clone();
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
		HAJDGCNJDHL = ((FAGMGGJEEDO.HAJDGCNJDHL != null) ? FAGMGGJEEDO.HAJDGCNJDHL.Clone() : null);
		HPGHEDFKANN = FAGMGGJEEDO.HPGHEDFKANN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BDFAHDLLOPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CIJGIKIIAJC.Equals(FAGMGGJEEDO.CIJGIKIIAJC))
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
		{
			return false;
		}
		if (!object.Equals(LFADKDHKKMA, FAGMGGJEEDO.LFADKDHKKMA))
		{
			return false;
		}
		if (!HPGHEDFKANN.Equals(FAGMGGJEEDO.HPGHEDFKANN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFAHDLLOPI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDFAHDLLOPI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 18u:
				LOPKKPJBILG.AddEntriesFrom(ref NJLELAOLJLP, LGBMKDKEDFA);
				break;
			case 24u:
				BEILDEGLDFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (HAJDGCNJDHL == null)
				{
					LFADKDHKKMA = new AIBBIKEOIOJ();
				}
				NJLELAOLJLP.ReadMessage(LFADKDHKKMA);
				break;
			case 42u:
				HPGHEDFKANN.AddEntriesFrom(ref NJLELAOLJLP, KJJEKHDFJME);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LOPKKPJBILG.CalculateSize(LGBMKDKEDFA);
		if (BEILDEGLDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEILDEGLDFI);
		}
		if (HAJDGCNJDHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFADKDHKKMA);
		}
		num += HPGHEDFKANN.CalculateSize(KJJEKHDFJME);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFAHDLLOPI Clone()
	{
		return new BDFAHDLLOPI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LOPKKPJBILG.WriteTo(ref PIDKCNDGKEF, LGBMKDKEDFA);
		if (BEILDEGLDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BEILDEGLDFI);
		}
		if (HAJDGCNJDHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFADKDHKKMA);
		}
		HPGHEDFKANN.WriteTo(ref PIDKCNDGKEF, KJJEKHDFJME);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDFAHDLLOPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		LOPKKPJBILG.Add(FAGMGGJEEDO.LOPKKPJBILG);
		if (FAGMGGJEEDO.BEILDEGLDFI != 0)
		{
			BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
		}
		if (FAGMGGJEEDO.HAJDGCNJDHL != null)
		{
			if (HAJDGCNJDHL == null)
			{
				LFADKDHKKMA = new AIBBIKEOIOJ();
			}
			LFADKDHKKMA.MergeFrom(FAGMGGJEEDO.LFADKDHKKMA);
		}
		HPGHEDFKANN.Add(FAGMGGJEEDO.HPGHEDFKANN);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
