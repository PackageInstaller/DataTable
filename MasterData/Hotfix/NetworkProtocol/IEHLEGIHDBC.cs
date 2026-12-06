using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IEHLEGIHDBC : IMessage<IEHLEGIHDBC>, IMessage, IEquatable<IEHLEGIHDBC>, IDeepCloneable<IEHLEGIHDBC>, IBufferMessage
{
	private static readonly MessageParser<IEHLEGIHDBC> MMNJJHHIGGP = new MessageParser<IEHLEGIHDBC>(() => new IEHLEGIHDBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DACPKBFJEJK = 1;

	private uint BFPKBMJMIMO;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

	public const int HHCEJBMCGII = 3;

	private static readonly FieldCodec<uint> LNPJBIHDLMB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CNENAJGKAFI = new RepeatedField<uint>();

	public const int IDMHGACILLN = 4;

	private static readonly FieldCodec<uint> PGBCHMCJLMH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JPBHCHCJNFH = new RepeatedField<uint>();

	public const int KAHAECKDBNF = 5;

	private uint CBBCBFILOBB;

	public const int BBMKPLJIKFM = 6;

	private KDLFDPBJKBH CLNEGIAHEBI;

	public const int LIMODGMMPME = 7;

	private uint APKNCDMPKAB;

	public const int PJFBHGCOBKJ = 8;

	private uint FINLHHDIEAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IEHLEGIHDBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FCHJBJPJHMK => CNENAJGKAFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ADFFFMHNKHN => JPBHCHCJNFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPDMFEDMGIP
	{
		get
		{
			return CBBCBFILOBB;
		}
		set
		{
			CBBCBFILOBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLFDPBJKBH CJKPLMIEDIO
	{
		get
		{
			return CLNEGIAHEBI;
		}
		set
		{
			CLNEGIAHEBI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LHPCJAELCBK
	{
		get
		{
			return APKNCDMPKAB;
		}
		set
		{
			APKNCDMPKAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKFKBKOLDIF
	{
		get
		{
			return FINLHHDIEAN;
		}
		set
		{
			FINLHHDIEAN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= CNENAJGKAFI.GetHashCode();
		num ^= JPBHCHCJNFH.GetHashCode();
		if (OPDMFEDMGIP != 0)
		{
			num ^= OPDMFEDMGIP.GetHashCode();
		}
		if (CLNEGIAHEBI != null)
		{
			num ^= CJKPLMIEDIO.GetHashCode();
		}
		if (LHPCJAELCBK != 0)
		{
			num ^= LHPCJAELCBK.GetHashCode();
		}
		if (GKFKBKOLDIF != 0)
		{
			num ^= GKFKBKOLDIF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEHLEGIHDBC Clone()
	{
		return new IEHLEGIHDBC(this);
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
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 24u:
			case 26u:
				CNENAJGKAFI.AddEntriesFrom(ref NJLELAOLJLP, LNPJBIHDLMB);
				break;
			case 32u:
			case 34u:
				JPBHCHCJNFH.AddEntriesFrom(ref NJLELAOLJLP, PGBCHMCJLMH);
				break;
			case 40u:
				OPDMFEDMGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (CLNEGIAHEBI == null)
				{
					CJKPLMIEDIO = new KDLFDPBJKBH();
				}
				NJLELAOLJLP.ReadMessage(CJKPLMIEDIO);
				break;
			case 56u:
				LHPCJAELCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GKFKBKOLDIF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEHLEGIHDBC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += CNENAJGKAFI.CalculateSize(LNPJBIHDLMB);
		num += JPBHCHCJNFH.CalculateSize(PGBCHMCJLMH);
		if (OPDMFEDMGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDMFEDMGIP);
		}
		if (CLNEGIAHEBI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJKPLMIEDIO);
		}
		if (LHPCJAELCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHPCJAELCBK);
		}
		if (GKFKBKOLDIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKFKBKOLDIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEHLEGIHDBC(IEHLEGIHDBC FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		CNENAJGKAFI = FAGMGGJEEDO.CNENAJGKAFI.Clone();
		JPBHCHCJNFH = FAGMGGJEEDO.JPBHCHCJNFH.Clone();
		CBBCBFILOBB = FAGMGGJEEDO.CBBCBFILOBB;
		CLNEGIAHEBI = ((FAGMGGJEEDO.CLNEGIAHEBI != null) ? FAGMGGJEEDO.CLNEGIAHEBI.Clone() : null);
		APKNCDMPKAB = FAGMGGJEEDO.APKNCDMPKAB;
		FINLHHDIEAN = FAGMGGJEEDO.FINLHHDIEAN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IEHLEGIHDBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!CNENAJGKAFI.Equals(FAGMGGJEEDO.CNENAJGKAFI))
		{
			return false;
		}
		if (!JPBHCHCJNFH.Equals(FAGMGGJEEDO.JPBHCHCJNFH))
		{
			return false;
		}
		if (OPDMFEDMGIP != FAGMGGJEEDO.OPDMFEDMGIP)
		{
			return false;
		}
		if (!object.Equals(CJKPLMIEDIO, FAGMGGJEEDO.CJKPLMIEDIO))
		{
			return false;
		}
		if (LHPCJAELCBK != FAGMGGJEEDO.LHPCJAELCBK)
		{
			return false;
		}
		if (GKFKBKOLDIF != FAGMGGJEEDO.GKFKBKOLDIF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		CNENAJGKAFI.WriteTo(ref PIDKCNDGKEF, LNPJBIHDLMB);
		JPBHCHCJNFH.WriteTo(ref PIDKCNDGKEF, PGBCHMCJLMH);
		if (OPDMFEDMGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OPDMFEDMGIP);
		}
		if (CLNEGIAHEBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CJKPLMIEDIO);
		}
		if (LHPCJAELCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LHPCJAELCBK);
		}
		if (GKFKBKOLDIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GKFKBKOLDIF);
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
	public void MergeFrom(IEHLEGIHDBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JOFKANPGNHN != 0)
		{
			JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		CNENAJGKAFI.Add(FAGMGGJEEDO.CNENAJGKAFI);
		JPBHCHCJNFH.Add(FAGMGGJEEDO.JPBHCHCJNFH);
		if (FAGMGGJEEDO.OPDMFEDMGIP != 0)
		{
			OPDMFEDMGIP = FAGMGGJEEDO.OPDMFEDMGIP;
		}
		if (FAGMGGJEEDO.CLNEGIAHEBI != null)
		{
			if (CLNEGIAHEBI == null)
			{
				CJKPLMIEDIO = new KDLFDPBJKBH();
			}
			CJKPLMIEDIO.MergeFrom(FAGMGGJEEDO.CJKPLMIEDIO);
		}
		if (FAGMGGJEEDO.LHPCJAELCBK != 0)
		{
			LHPCJAELCBK = FAGMGGJEEDO.LHPCJAELCBK;
		}
		if (FAGMGGJEEDO.GKFKBKOLDIF != 0)
		{
			GKFKBKOLDIF = FAGMGGJEEDO.GKFKBKOLDIF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEHLEGIHDBC);
	}
}
