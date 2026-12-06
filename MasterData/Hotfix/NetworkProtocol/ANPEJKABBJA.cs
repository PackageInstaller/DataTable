using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ANPEJKABBJA : IMessage<ANPEJKABBJA>, IMessage, IEquatable<ANPEJKABBJA>, IDeepCloneable<ANPEJKABBJA>, IBufferMessage
{
	private static readonly MessageParser<ANPEJKABBJA> MMNJJHHIGGP = new MessageParser<ANPEJKABBJA>(() => new ANPEJKABBJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCPLLMECJHK = 1;

	private static readonly MapField<uint, FOGKDJMNAMG>.Codec HHIEDPEPDLB = new MapField<uint, FOGKDJMNAMG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FOGKDJMNAMG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, FOGKDJMNAMG> DMKMFFNDKJA = new MapField<uint, FOGKDJMNAMG>();

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int BMHONLGBPNB = 3;

	private bool LPHKKPFHAKF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANPEJKABBJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FOGKDJMNAMG> JHBJIBCCILG => DMKMFFNDKJA;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PGOHNOALCCO
	{
		get
		{
			return LPHKKPFHAKF;
		}
		set
		{
			LPHKKPFHAKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DMKMFFNDKJA.WriteTo(ref PIDKCNDGKEF, HHIEDPEPDLB);
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (PGOHNOALCCO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PGOHNOALCCO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANPEJKABBJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JHBJIBCCILG.Equals(FAGMGGJEEDO.JHBJIBCCILG))
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (PGOHNOALCCO != FAGMGGJEEDO.PGOHNOALCCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANPEJKABBJA Clone()
	{
		return new ANPEJKABBJA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JHBJIBCCILG.GetHashCode();
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PGOHNOALCCO)
		{
			num ^= PGOHNOALCCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ANPEJKABBJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DMKMFFNDKJA.Add(FAGMGGJEEDO.DMKMFFNDKJA);
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.PGOHNOALCCO)
			{
				PGOHNOALCCO = FAGMGGJEEDO.PGOHNOALCCO;
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANPEJKABBJA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANPEJKABBJA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANPEJKABBJA(ANPEJKABBJA FAGMGGJEEDO)
		: this()
	{
		DMKMFFNDKJA = FAGMGGJEEDO.DMKMFFNDKJA.Clone();
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LPHKKPFHAKF = FAGMGGJEEDO.LPHKKPFHAKF;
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
				DMKMFFNDKJA.AddEntriesFrom(ref NJLELAOLJLP, HHIEDPEPDLB);
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				PGOHNOALCCO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DMKMFFNDKJA.CalculateSize(HHIEDPEPDLB);
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (PGOHNOALCCO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
