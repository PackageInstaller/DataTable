using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PGPFKAJBGHN : IMessage<PGPFKAJBGHN>, IMessage, IEquatable<PGPFKAJBGHN>, IDeepCloneable<PGPFKAJBGHN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PGPFKAJBGHN> MMNJJHHIGGP = new MessageParser<PGPFKAJBGHN>(() => new PGPFKAJBGHN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFGGCOFOEFD = 1;

	private int LECBPAAJMLB;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int GJEINLEGGCH = 3;

	private static readonly MapField<uint, uint>.Codec FNBDAKDOBOO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> LCMECKLNNCK = new MapField<uint, uint>();

	public const int ADOIBPPFAJA = 4;

	private uint CMEPCEHKAJG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PGPFKAJBGHN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JPBCIDJEJIH
	{
		get
		{
			return LECBPAAJMLB;
		}
		set
		{
			LECBPAAJMLB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BGOBEEDFHOL => LCMECKLNNCK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HKPCCJADGAE
	{
		get
		{
			return CMEPCEHKAJG;
		}
		set
		{
			CMEPCEHKAJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGPFKAJBGHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JPBCIDJEJIH != FAGMGGJEEDO.JPBCIDJEJIH)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!BGOBEEDFHOL.Equals(FAGMGGJEEDO.BGOBEEDFHOL))
		{
			return false;
		}
		if (HKPCCJADGAE != FAGMGGJEEDO.HKPCCJADGAE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				JPBCIDJEJIH = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, FNBDAKDOBOO);
				break;
			case 32u:
				HKPCCJADGAE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JPBCIDJEJIH != 0)
		{
			num ^= JPBCIDJEJIH.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= BGOBEEDFHOL.GetHashCode();
		if (HKPCCJADGAE != 0)
		{
			num ^= HKPCCJADGAE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JPBCIDJEJIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JPBCIDJEJIH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += LCMECKLNNCK.CalculateSize(FNBDAKDOBOO);
		if (HKPCCJADGAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKPCCJADGAE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20017u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PGPFKAJBGHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JPBCIDJEJIH != 0)
			{
				JPBCIDJEJIH = FAGMGGJEEDO.JPBCIDJEJIH;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			if (FAGMGGJEEDO.HKPCCJADGAE != 0)
			{
				HKPCCJADGAE = FAGMGGJEEDO.HKPCCJADGAE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JPBCIDJEJIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(JPBCIDJEJIH);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, FNBDAKDOBOO);
		if (HKPCCJADGAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HKPCCJADGAE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGPFKAJBGHN(PGPFKAJBGHN FAGMGGJEEDO)
		: this()
	{
		LECBPAAJMLB = FAGMGGJEEDO.LECBPAAJMLB;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		CMEPCEHKAJG = FAGMGGJEEDO.CMEPCEHKAJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGPFKAJBGHN()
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
		return Equals(FAGMGGJEEDO as PGPFKAJBGHN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGPFKAJBGHN Clone()
	{
		return new PGPFKAJBGHN(this);
	}
}
