using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FCBHHGEEJFJ : IMessage<FCBHHGEEJFJ>, IMessage, IEquatable<FCBHHGEEJFJ>, IDeepCloneable<FCBHHGEEJFJ>, IBufferMessage
{
	private static readonly MessageParser<FCBHHGEEJFJ> MMNJJHHIGGP = new MessageParser<FCBHHGEEJFJ>(() => new FCBHHGEEJFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int EIJEKIHHKMP = 2;

	private static readonly FieldCodec<uint> CKCLIMINALE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PPKPCONAJBG = new RepeatedField<uint>();

	public const int DKAMLGPCAON = 3;

	private bool DFOPBLMJJKN;

	public const int OFLLPJJPEGE = 4;

	private uint CHKKEJKLIIG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FCBHHGEEJFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PBBFKEAHGEH => PPKPCONAJBG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HGOLLIJAOMA
	{
		get
		{
			return DFOPBLMJJKN;
		}
		set
		{
			DFOPBLMJJKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHDPGDCCAAD
	{
		get
		{
			return CHKKEJKLIIG;
		}
		set
		{
			CHKKEJKLIIG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= PPKPCONAJBG.GetHashCode();
		if (HGOLLIJAOMA)
		{
			num ^= HGOLLIJAOMA.GetHashCode();
		}
		if (NHDPGDCCAAD != 0)
		{
			num ^= NHDPGDCCAAD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += PPKPCONAJBG.CalculateSize(CKCLIMINALE);
		if (HGOLLIJAOMA)
		{
			num += 2;
		}
		if (NHDPGDCCAAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHDPGDCCAAD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBHHGEEJFJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PPKPCONAJBG.AddEntriesFrom(ref NJLELAOLJLP, CKCLIMINALE);
				break;
			case 24u:
				HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				NHDPGDCCAAD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCBHHGEEJFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FCBHHGEEJFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!PPKPCONAJBG.Equals(FAGMGGJEEDO.PPKPCONAJBG))
		{
			return false;
		}
		if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
		{
			return false;
		}
		if (NHDPGDCCAAD != FAGMGGJEEDO.NHDPGDCCAAD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCBHHGEEJFJ Clone()
	{
		return new FCBHHGEEJFJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		PPKPCONAJBG.WriteTo(ref PIDKCNDGKEF, CKCLIMINALE);
		if (HGOLLIJAOMA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
		}
		if (NHDPGDCCAAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NHDPGDCCAAD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FCBHHGEEJFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			PPKPCONAJBG.Add(FAGMGGJEEDO.PPKPCONAJBG);
			if (FAGMGGJEEDO.HGOLLIJAOMA)
			{
				HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
			}
			if (FAGMGGJEEDO.NHDPGDCCAAD != 0)
			{
				NHDPGDCCAAD = FAGMGGJEEDO.NHDPGDCCAAD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBHHGEEJFJ(FCBHHGEEJFJ FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PPKPCONAJBG = FAGMGGJEEDO.PPKPCONAJBG.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
		CHKKEJKLIIG = FAGMGGJEEDO.CHKKEJKLIIG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
