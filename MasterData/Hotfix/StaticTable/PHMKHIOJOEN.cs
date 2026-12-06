using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHMKHIOJOEN : FNJFJGIKAEC, IMessage<PHMKHIOJOEN>, IMessage, IEquatable<PHMKHIOJOEN>, IDeepCloneable<PHMKHIOJOEN>
{
	private static readonly MessageParser<PHMKHIOJOEN> MMNJJHHIGGP = new MessageParser<PHMKHIOJOEN>(() => new PHMKHIOJOEN());

	public const int BLFHKNDBCPM = 1;

	private uint JDIKMLLBHJK;

	public const int CKKJNFPOIEF = 2;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int BJGJGNEFAHH = 3;

	private uint PDHGBEEILMP;

	public const int HLJJMKANJLE = 4;

	private uint CIEFPBKPEFO;

	[DebuggerNonUserCode]
	public static MessageParser<PHMKHIOJOEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Dz2SlgBuffConvertEnemyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GEBGKDHOIHB
	{
		get
		{
			return JDIKMLLBHJK;
		}
		set
		{
			JDIKMLLBHJK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public uint LGMCKOKFIMI
	{
		get
		{
			return PDHGBEEILMP;
		}
		set
		{
			PDHGBEEILMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJIOAGGGBPM
	{
		get
		{
			return CIEFPBKPEFO;
		}
		set
		{
			CIEFPBKPEFO = value;
		}
	}

	public uint FDCAGGJIIJN => GEBGKDHOIHB;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public uint NNEBENKKCIF => LGMCKOKFIMI;

	public uint DJCAJEMJFNP => GJIOAGGGBPM;

	[DebuggerNonUserCode]
	public PHMKHIOJOEN Clone()
	{
		return new PHMKHIOJOEN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHMKHIOJOEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEBGKDHOIHB != 0)
			{
				GEBGKDHOIHB = FAGMGGJEEDO.GEBGKDHOIHB;
			}
			DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
			if (FAGMGGJEEDO.LGMCKOKFIMI != 0)
			{
				LGMCKOKFIMI = FAGMGGJEEDO.LGMCKOKFIMI;
			}
			if (FAGMGGJEEDO.GJIOAGGGBPM != 0)
			{
				GJIOAGGGBPM = FAGMGGJEEDO.GJIOAGGGBPM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GEBGKDHOIHB != 0)
		{
			num ^= GEBGKDHOIHB.GetHashCode();
		}
		num ^= DEMNKNDBLGH.GetHashCode();
		if (LGMCKOKFIMI != 0)
		{
			num ^= LGMCKOKFIMI.GetHashCode();
		}
		if (GJIOAGGGBPM != 0)
		{
			num ^= GJIOAGGGBPM.GetHashCode();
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
				GEBGKDHOIHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 24u:
				LGMCKOKFIMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GJIOAGGGBPM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHMKHIOJOEN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return GEBGKDHOIHB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GEBGKDHOIHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEBGKDHOIHB);
		}
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		if (LGMCKOKFIMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGMCKOKFIMI);
		}
		if (GJIOAGGGBPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJIOAGGGBPM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PHMKHIOJOEN(PHMKHIOJOEN FAGMGGJEEDO)
		: this()
	{
		JDIKMLLBHJK = FAGMGGJEEDO.JDIKMLLBHJK;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		PDHGBEEILMP = FAGMGGJEEDO.PDHGBEEILMP;
		CIEFPBKPEFO = FAGMGGJEEDO.CIEFPBKPEFO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GEBGKDHOIHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GEBGKDHOIHB);
		}
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		if (LGMCKOKFIMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LGMCKOKFIMI);
		}
		if (GJIOAGGGBPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GJIOAGGGBPM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PHMKHIOJOEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEBGKDHOIHB != FAGMGGJEEDO.GEBGKDHOIHB)
		{
			return false;
		}
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (LGMCKOKFIMI != FAGMGGJEEDO.LGMCKOKFIMI)
		{
			return false;
		}
		if (GJIOAGGGBPM != FAGMGGJEEDO.GJIOAGGGBPM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PHMKHIOJOEN()
	{
	}
}
