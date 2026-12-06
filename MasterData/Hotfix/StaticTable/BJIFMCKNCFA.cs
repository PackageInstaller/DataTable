using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJIFMCKNCFA : FNJFJGIKAEC, IMessage<BJIFMCKNCFA>, IMessage, IEquatable<BJIFMCKNCFA>, IDeepCloneable<BJIFMCKNCFA>
{
	private static readonly MessageParser<BJIFMCKNCFA> MMNJJHHIGGP = new MessageParser<BJIFMCKNCFA>(() => new BJIFMCKNCFA());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int APIBCBIAAGK = 2;

	private uint FGFGGBCJABB;

	public const int MNDKGPGFEIH = 3;

	private static readonly FieldCodec<uint> FHCBNHAPLGH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CJAABEBGPPB = new RepeatedField<uint>();

	public const int CHBIJOLAIHG = 4;

	private uint PGPJICNIKLI;

	[DebuggerNonUserCode]
	public static MessageParser<BJIFMCKNCFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportCoreAutoLockCsReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DIBGGMDKABI
	{
		get
		{
			return FGFGGBCJABB;
		}
		set
		{
			FGFGGBCJABB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IBMDJBHLJBM => CJAABEBGPPB;

	[DebuggerNonUserCode]
	public uint FPKMLNMLAIN
	{
		get
		{
			return PGPJICNIKLI;
		}
		set
		{
			PGPJICNIKLI = value;
		}
	}

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNLMMJKFDF => DIBGGMDKABI;

	public RepeatedField<uint> DMPHJPKPKDO => IBMDJBHLJBM;

	public uint NIBMIHMLJGD => FPKMLNMLAIN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DIBGGMDKABI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DIBGGMDKABI);
		}
		CJAABEBGPPB.WriteTo(PIDKCNDGKEF, FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FPKMLNMLAIN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DIBGGMDKABI != 0)
		{
			num ^= DIBGGMDKABI.GetHashCode();
		}
		num ^= CJAABEBGPPB.GetHashCode();
		if (FPKMLNMLAIN != 0)
		{
			num ^= FPKMLNMLAIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BJIFMCKNCFA(BJIFMCKNCFA FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB;
		CJAABEBGPPB = FAGMGGJEEDO.CJAABEBGPPB.Clone();
		PGPJICNIKLI = FAGMGGJEEDO.PGPJICNIKLI;
	}

	[DebuggerNonUserCode]
	public bool Equals(BJIFMCKNCFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DIBGGMDKABI != FAGMGGJEEDO.DIBGGMDKABI)
		{
			return false;
		}
		if (!CJAABEBGPPB.Equals(FAGMGGJEEDO.CJAABEBGPPB))
		{
			return false;
		}
		if (FPKMLNMLAIN != FAGMGGJEEDO.FPKMLNMLAIN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BJIFMCKNCFA Clone()
	{
		return new BJIFMCKNCFA(this);
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DIBGGMDKABI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIBGGMDKABI);
		}
		num += CJAABEBGPPB.CalculateSize(FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMLNMLAIN);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DIBGGMDKABI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				CJAABEBGPPB.AddEntriesFrom(NJLELAOLJLP, FHCBNHAPLGH);
				break;
			case 32u:
				FPKMLNMLAIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BJIFMCKNCFA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJIFMCKNCFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.DIBGGMDKABI != 0)
			{
				DIBGGMDKABI = FAGMGGJEEDO.DIBGGMDKABI;
			}
			CJAABEBGPPB.Add(FAGMGGJEEDO.CJAABEBGPPB);
			if (FAGMGGJEEDO.FPKMLNMLAIN != 0)
			{
				FPKMLNMLAIN = FAGMGGJEEDO.FPKMLNMLAIN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJIFMCKNCFA);
	}
}
