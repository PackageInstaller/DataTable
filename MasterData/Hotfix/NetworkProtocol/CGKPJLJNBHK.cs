using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CGKPJLJNBHK : IMessage<CGKPJLJNBHK>, IMessage, IEquatable<CGKPJLJNBHK>, IDeepCloneable<CGKPJLJNBHK>, IBufferMessage
{
	private static readonly MessageParser<CGKPJLJNBHK> MMNJJHHIGGP = new MessageParser<CGKPJLJNBHK>(() => new CGKPJLJNBHK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHOOJMDLAOH = 2;

	private static readonly FieldCodec<CCJKFNPKFNM> CPDIPCKCOPB = FieldCodec.ForMessage(18u, CCJKFNPKFNM.IDHIIDONIOL);

	private readonly RepeatedField<CCJKFNPKFNM> FKKHLOBNPJF = new RepeatedField<CCJKFNPKFNM>();

	public const int LDKLOJBPEBF = 3;

	private bool JEDMMGGJLHE;

	public const int FBMELGGHDHA = 4;

	private uint FLFOEKPLICD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CGKPJLJNBHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CCJKFNPKFNM> LCKPJBPHNOJ => FKKHLOBNPJF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IBNGOMEDHEE
	{
		get
		{
			return JEDMMGGJLHE;
		}
		set
		{
			JEDMMGGJLHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += FKKHLOBNPJF.CalculateSize(CPDIPCKCOPB);
		if (IBNGOMEDHEE)
		{
			num += 2;
		}
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= FKKHLOBNPJF.GetHashCode();
		if (IBNGOMEDHEE)
		{
			num ^= IBNGOMEDHEE.GetHashCode();
		}
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGKPJLJNBHK()
	{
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FKKHLOBNPJF.AddEntriesFrom(ref NJLELAOLJLP, CPDIPCKCOPB);
				break;
			case 24u:
				IBNGOMEDHEE = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public CGKPJLJNBHK Clone()
	{
		return new CGKPJLJNBHK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGKPJLJNBHK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CGKPJLJNBHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FKKHLOBNPJF.Add(FAGMGGJEEDO.FKKHLOBNPJF);
			if (FAGMGGJEEDO.IBNGOMEDHEE)
			{
				IBNGOMEDHEE = FAGMGGJEEDO.IBNGOMEDHEE;
			}
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGKPJLJNBHK(CGKPJLJNBHK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FKKHLOBNPJF = FAGMGGJEEDO.FKKHLOBNPJF.Clone();
		JEDMMGGJLHE = FAGMGGJEEDO.JEDMMGGJLHE;
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FKKHLOBNPJF.WriteTo(ref PIDKCNDGKEF, CPDIPCKCOPB);
		if (IBNGOMEDHEE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IBNGOMEDHEE);
		}
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGKPJLJNBHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!FKKHLOBNPJF.Equals(FAGMGGJEEDO.FKKHLOBNPJF))
		{
			return false;
		}
		if (IBNGOMEDHEE != FAGMGGJEEDO.IBNGOMEDHEE)
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
