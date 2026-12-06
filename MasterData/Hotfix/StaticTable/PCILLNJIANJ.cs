using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCILLNJIANJ : FNJFJGIKAEC, IMessage<PCILLNJIANJ>, IMessage, IEquatable<PCILLNJIANJ>, IDeepCloneable<PCILLNJIANJ>
{
	private static readonly MessageParser<PCILLNJIANJ> MMNJJHHIGGP = new MessageParser<PCILLNJIANJ>(() => new PCILLNJIANJ());

	public const int EAMEOODFMNO = 1;

	private uint GFDDDFCJCNA;

	public const int CJHHJHPEPHH = 2;

	private static readonly FieldCodec<uint> JEHKDMAKCOA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FLFKPGGMLOK = new RepeatedField<uint>();

	public const int AABDMBJINAC = 3;

	private static readonly FieldCodec<uint> DMONGEIEDBG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AHHEHLBBKCC = new RepeatedField<uint>();

	public const int BLGMBGKBKPL = 4;

	private string ILNIIIOGJKP = "";

	[DebuggerNonUserCode]
	public static MessageParser<PCILLNJIANJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyStructureReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OKGPKENFCEK
	{
		get
		{
			return GFDDDFCJCNA;
		}
		set
		{
			GFDDDFCJCNA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EJOEJOKBFHH => FLFKPGGMLOK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BPOLPJFNNCJ => AHHEHLBBKCC;

	[DebuggerNonUserCode]
	public string EBKMFMDEPBE
	{
		get
		{
			return ILNIIIOGJKP;
		}
		set
		{
			ILNIIIOGJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint MFJPNGBHNLJ => OKGPKENFCEK;

	public RepeatedField<uint> FDKMFJFIDEI => EJOEJOKBFHH;

	public RepeatedField<uint> LGKKPAIPPBM => BPOLPJFNNCJ;

	public string BJIHIPDGHFH => EBKMFMDEPBE;

	[DebuggerNonUserCode]
	public void MergeFrom(PCILLNJIANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OKGPKENFCEK != 0)
			{
				OKGPKENFCEK = FAGMGGJEEDO.OKGPKENFCEK;
			}
			FLFKPGGMLOK.Add(FAGMGGJEEDO.FLFKPGGMLOK);
			AHHEHLBBKCC.Add(FAGMGGJEEDO.AHHEHLBBKCC);
			if (FAGMGGJEEDO.EBKMFMDEPBE.Length != 0)
			{
				EBKMFMDEPBE = FAGMGGJEEDO.EBKMFMDEPBE;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCILLNJIANJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PCILLNJIANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OKGPKENFCEK != FAGMGGJEEDO.OKGPKENFCEK)
		{
			return false;
		}
		if (!FLFKPGGMLOK.Equals(FAGMGGJEEDO.FLFKPGGMLOK))
		{
			return false;
		}
		if (!AHHEHLBBKCC.Equals(FAGMGGJEEDO.AHHEHLBBKCC))
		{
			return false;
		}
		if (EBKMFMDEPBE != FAGMGGJEEDO.EBKMFMDEPBE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OKGPKENFCEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OKGPKENFCEK);
		}
		FLFKPGGMLOK.WriteTo(PIDKCNDGKEF, JEHKDMAKCOA);
		AHHEHLBBKCC.WriteTo(PIDKCNDGKEF, DMONGEIEDBG);
		if (EBKMFMDEPBE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EBKMFMDEPBE);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OKGPKENFCEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKGPKENFCEK);
		}
		num += FLFKPGGMLOK.CalculateSize(JEHKDMAKCOA);
		num += AHHEHLBBKCC.CalculateSize(DMONGEIEDBG);
		if (EBKMFMDEPBE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBKMFMDEPBE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKGPKENFCEK != 0)
		{
			num ^= OKGPKENFCEK.GetHashCode();
		}
		num ^= FLFKPGGMLOK.GetHashCode();
		num ^= AHHEHLBBKCC.GetHashCode();
		if (EBKMFMDEPBE.Length != 0)
		{
			num ^= EBKMFMDEPBE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				OKGPKENFCEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FLFKPGGMLOK.AddEntriesFrom(NJLELAOLJLP, JEHKDMAKCOA);
				break;
			case 24u:
			case 26u:
				AHHEHLBBKCC.AddEntriesFrom(NJLELAOLJLP, DMONGEIEDBG);
				break;
			case 34u:
				EBKMFMDEPBE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PCILLNJIANJ()
	{
	}

	public override long GetID()
	{
		return OKGPKENFCEK;
	}

	[DebuggerNonUserCode]
	public PCILLNJIANJ(PCILLNJIANJ FAGMGGJEEDO)
		: this()
	{
		GFDDDFCJCNA = FAGMGGJEEDO.GFDDDFCJCNA;
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK.Clone();
		AHHEHLBBKCC = FAGMGGJEEDO.AHHEHLBBKCC.Clone();
		ILNIIIOGJKP = FAGMGGJEEDO.ILNIIIOGJKP;
	}

	[DebuggerNonUserCode]
	public PCILLNJIANJ Clone()
	{
		return new PCILLNJIANJ(this);
	}
}
