using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GEIIPADNHCA : IMessage<GEIIPADNHCA>, IMessage, IEquatable<GEIIPADNHCA>, IDeepCloneable<GEIIPADNHCA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GEIIPADNHCA> MMNJJHHIGGP = new MessageParser<GEIIPADNHCA>(() => new GEIIPADNHCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AAHNEDPJMGH = 1;

	private static readonly FieldCodec<uint> KMNEMIEJEDB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> JODAGIGBKOA = new RepeatedField<uint>();

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int GHGIAGMAJBI = 3;

	private uint BEBKFMCBDDE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GEIIPADNHCA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FFKCGDEGCHJ => JODAGIGBKOA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOGOJKHFGPD
	{
		get
		{
			return BEBKFMCBDDE;
		}
		set
		{
			BEBKFMCBDDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GEIIPADNHCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JODAGIGBKOA.Equals(FAGMGGJEEDO.JODAGIGBKOA))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JOGOJKHFGPD != FAGMGGJEEDO.JOGOJKHFGPD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GEIIPADNHCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JODAGIGBKOA.Add(FAGMGGJEEDO.JODAGIGBKOA);
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.JOGOJKHFGPD != 0)
			{
				JOGOJKHFGPD = FAGMGGJEEDO.JOGOJKHFGPD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JODAGIGBKOA.WriteTo(ref PIDKCNDGKEF, KMNEMIEJEDB);
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JOGOJKHFGPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JOGOJKHFGPD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEIIPADNHCA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEIIPADNHCA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEIIPADNHCA(GEIIPADNHCA FAGMGGJEEDO)
		: this()
	{
		JODAGIGBKOA = FAGMGGJEEDO.JODAGIGBKOA.Clone();
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		BEBKFMCBDDE = FAGMGGJEEDO.BEBKFMCBDDE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEIIPADNHCA Clone()
	{
		return new GEIIPADNHCA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JODAGIGBKOA.CalculateSize(KMNEMIEJEDB);
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JOGOJKHFGPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGOJKHFGPD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				JODAGIGBKOA.AddEntriesFrom(ref NJLELAOLJLP, KMNEMIEJEDB);
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOGOJKHFGPD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12308u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JODAGIGBKOA.GetHashCode();
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JOGOJKHFGPD != 0)
		{
			num ^= JOGOJKHFGPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
