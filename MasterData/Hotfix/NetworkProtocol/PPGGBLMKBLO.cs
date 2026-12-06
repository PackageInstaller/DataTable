using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PPGGBLMKBLO : IMessage<PPGGBLMKBLO>, IMessage, IEquatable<PPGGBLMKBLO>, IDeepCloneable<PPGGBLMKBLO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PPGGBLMKBLO> MMNJJHHIGGP = new MessageParser<PPGGBLMKBLO>(() => new PPGGBLMKBLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHLLKGABKOE = 1;

	private uint DCAHDIFBIOI;

	public const int AGNPGPHKLIE = 2;

	private static readonly FieldCodec<BMJKLEPDHBI> KOHFONKEJBK = FieldCodec.ForMessage(18u, BMJKLEPDHBI.IDHIIDONIOL);

	private readonly RepeatedField<BMJKLEPDHBI> IMBJECEMFPI = new RepeatedField<BMJKLEPDHBI>();

	public const int KCHOHIOIEMK = 3;

	private static readonly MapField<uint, int>.Codec OLNHGCEIGPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<uint, int> JNGMPMPOBIA = new MapField<uint, int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PPGGBLMKBLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BMJKLEPDHBI> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> CPNDFIDKOMJ => JNGMPMPOBIA;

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
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 26u:
				JNGMPMPOBIA.AddEntriesFrom(ref NJLELAOLJLP, OLNHGCEIGPJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPGGBLMKBLO Clone()
	{
		return new PPGGBLMKBLO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPGGBLMKBLO(PPGGBLMKBLO FAGMGGJEEDO)
		: this()
	{
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPGGBLMKBLO);
	}

	public uint KGGCAEPMFHB()
	{
		return 26019u;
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
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		num ^= IMBJECEMFPI.GetHashCode();
		num ^= CPNDFIDKOMJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		JNGMPMPOBIA.WriteTo(ref PIDKCNDGKEF, OLNHGCEIGPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PPGGBLMKBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			JNGMPMPOBIA.Add(FAGMGGJEEDO.JNGMPMPOBIA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPGGBLMKBLO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PPGGBLMKBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (!CPNDFIDKOMJ.Equals(FAGMGGJEEDO.CPNDFIDKOMJ))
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
	public int CalculateSize()
	{
		int num = 0;
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		num += JNGMPMPOBIA.CalculateSize(OLNHGCEIGPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
