using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOALCKMGCJI : IMessage<HOALCKMGCJI>, IMessage, IEquatable<HOALCKMGCJI>, IDeepCloneable<HOALCKMGCJI>, IBufferMessage
{
	private static readonly MessageParser<HOALCKMGCJI> MMNJJHHIGGP = new MessageParser<HOALCKMGCJI>(() => new HOALCKMGCJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OHDKIDODPON = 1;

	private bool EJBEEKBPKOH;

	public const int ECJGJNJIDIN = 2;

	private string ADNBGFLDDON = "";

	public const int PGDGIMDAAKG = 3;

	private static readonly FieldCodec<uint> GBEEIPNHKFO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KCIDIPHLAKD = new RepeatedField<uint>();

	public const int ILEKMAOLNAO = 4;

	private uint APLNJEKHIMI;

	public const int KDOPOOHLKAP = 5;

	private bool PPJPICLBHLM;

	public const int KFKNEICLIOM = 6;

	private long KFOEBOCCBKA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HOALCKMGCJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OELLHDILCAI
	{
		get
		{
			return EJBEEKBPKOH;
		}
		set
		{
			EJBEEKBPKOH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NGNIICJHAGL
	{
		get
		{
			return ADNBGFLDDON;
		}
		set
		{
			ADNBGFLDDON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FEGFKGIBEBO => KCIDIPHLAKD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMLJAMJDABL
	{
		get
		{
			return APLNJEKHIMI;
		}
		set
		{
			APLNJEKHIMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool COBCIHAMJFP
	{
		get
		{
			return PPJPICLBHLM;
		}
		set
		{
			PPJPICLBHLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BKHEIJPKNMG
	{
		get
		{
			return KFOEBOCCBKA;
		}
		set
		{
			KFOEBOCCBKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HOALCKMGCJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OELLHDILCAI != FAGMGGJEEDO.OELLHDILCAI)
		{
			return false;
		}
		if (NGNIICJHAGL != FAGMGGJEEDO.NGNIICJHAGL)
		{
			return false;
		}
		if (!KCIDIPHLAKD.Equals(FAGMGGJEEDO.KCIDIPHLAKD))
		{
			return false;
		}
		if (DMLJAMJDABL != FAGMGGJEEDO.DMLJAMJDABL)
		{
			return false;
		}
		if (COBCIHAMJFP != FAGMGGJEEDO.COBCIHAMJFP)
		{
			return false;
		}
		if (BKHEIJPKNMG != FAGMGGJEEDO.BKHEIJPKNMG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				OELLHDILCAI = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				NGNIICJHAGL = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				KCIDIPHLAKD.AddEntriesFrom(ref NJLELAOLJLP, GBEEIPNHKFO);
				break;
			case 32u:
				DMLJAMJDABL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				COBCIHAMJFP = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				BKHEIJPKNMG = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOALCKMGCJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HOALCKMGCJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OELLHDILCAI)
			{
				OELLHDILCAI = FAGMGGJEEDO.OELLHDILCAI;
			}
			if (FAGMGGJEEDO.NGNIICJHAGL.Length != 0)
			{
				NGNIICJHAGL = FAGMGGJEEDO.NGNIICJHAGL;
			}
			KCIDIPHLAKD.Add(FAGMGGJEEDO.KCIDIPHLAKD);
			if (FAGMGGJEEDO.DMLJAMJDABL != 0)
			{
				DMLJAMJDABL = FAGMGGJEEDO.DMLJAMJDABL;
			}
			if (FAGMGGJEEDO.COBCIHAMJFP)
			{
				COBCIHAMJFP = FAGMGGJEEDO.COBCIHAMJFP;
			}
			if (FAGMGGJEEDO.BKHEIJPKNMG != 0L)
			{
				BKHEIJPKNMG = FAGMGGJEEDO.BKHEIJPKNMG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OELLHDILCAI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(OELLHDILCAI);
		}
		if (NGNIICJHAGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGNIICJHAGL);
		}
		KCIDIPHLAKD.WriteTo(ref PIDKCNDGKEF, GBEEIPNHKFO);
		if (DMLJAMJDABL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMLJAMJDABL);
		}
		if (COBCIHAMJFP)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(COBCIHAMJFP);
		}
		if (BKHEIJPKNMG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(BKHEIJPKNMG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOALCKMGCJI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OELLHDILCAI)
		{
			num ^= OELLHDILCAI.GetHashCode();
		}
		if (NGNIICJHAGL.Length != 0)
		{
			num ^= NGNIICJHAGL.GetHashCode();
		}
		num ^= KCIDIPHLAKD.GetHashCode();
		if (DMLJAMJDABL != 0)
		{
			num ^= DMLJAMJDABL.GetHashCode();
		}
		if (COBCIHAMJFP)
		{
			num ^= COBCIHAMJFP.GetHashCode();
		}
		if (BKHEIJPKNMG != 0L)
		{
			num ^= BKHEIJPKNMG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOALCKMGCJI(HOALCKMGCJI FAGMGGJEEDO)
		: this()
	{
		EJBEEKBPKOH = FAGMGGJEEDO.EJBEEKBPKOH;
		ADNBGFLDDON = FAGMGGJEEDO.ADNBGFLDDON;
		KCIDIPHLAKD = FAGMGGJEEDO.KCIDIPHLAKD.Clone();
		APLNJEKHIMI = FAGMGGJEEDO.APLNJEKHIMI;
		PPJPICLBHLM = FAGMGGJEEDO.PPJPICLBHLM;
		KFOEBOCCBKA = FAGMGGJEEDO.KFOEBOCCBKA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOALCKMGCJI Clone()
	{
		return new HOALCKMGCJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OELLHDILCAI)
		{
			num += 2;
		}
		if (NGNIICJHAGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGNIICJHAGL);
		}
		num += KCIDIPHLAKD.CalculateSize(GBEEIPNHKFO);
		if (DMLJAMJDABL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMLJAMJDABL);
		}
		if (COBCIHAMJFP)
		{
			num += 2;
		}
		if (BKHEIJPKNMG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BKHEIJPKNMG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
