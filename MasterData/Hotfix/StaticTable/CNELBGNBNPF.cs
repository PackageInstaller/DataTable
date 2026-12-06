using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNELBGNBNPF : FNJFJGIKAEC, IMessage<CNELBGNBNPF>, IMessage, IEquatable<CNELBGNBNPF>, IDeepCloneable<CNELBGNBNPF>
{
	private static readonly MessageParser<CNELBGNBNPF> MMNJJHHIGGP = new MessageParser<CNELBGNBNPF>(() => new CNELBGNBNPF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDJDGFICLKB = 2;

	private uint DODDBMOHJEM;

	public const int BGECEFADFJE = 3;

	private uint CKFKMLDCAON;

	public const int GOBCPHJEBAN = 4;

	private uint OMNCGLJIBEL;

	public const int KDNDIOKOEIB = 5;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CNELBGNBNPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOGOBPCIDHF
	{
		get
		{
			return CKFKMLDCAON;
		}
		set
		{
			CKFKMLDCAON = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGHEPALOMCN
	{
		get
		{
			return OMNCGLJIBEL;
		}
		set
		{
			OMNCGLJIBEL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GOKKOCDHCGC => LKOFFGEAJNJ;

	public uint BGCCEOICDBK => BOGOBPCIDHF;

	public uint HMHPLNEPPHP => IGHEPALOMCN;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BOGOBPCIDHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IGHEPALOMCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNELBGNBNPF);
	}

	[DebuggerNonUserCode]
	public bool Equals(CNELBGNBNPF FAGMGGJEEDO)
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
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (BOGOBPCIDHF != FAGMGGJEEDO.BOGOBPCIDHF)
		{
			return false;
		}
		if (IGHEPALOMCN != FAGMGGJEEDO.IGHEPALOMCN)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNELBGNBNPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
			{
				LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
			}
			if (FAGMGGJEEDO.BOGOBPCIDHF != 0)
			{
				BOGOBPCIDHF = FAGMGGJEEDO.BOGOBPCIDHF;
			}
			if (FAGMGGJEEDO.IGHEPALOMCN != 0)
			{
				IGHEPALOMCN = FAGMGGJEEDO.IGHEPALOMCN;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		}
	}

	[DebuggerNonUserCode]
	public CNELBGNBNPF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (BOGOBPCIDHF != 0)
		{
			num ^= BOGOBPCIDHF.GetHashCode();
		}
		if (IGHEPALOMCN != 0)
		{
			num ^= IGHEPALOMCN.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (BOGOBPCIDHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOGOBPCIDHF);
		}
		if (IGHEPALOMCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGHEPALOMCN);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public CNELBGNBNPF Clone()
	{
		return new CNELBGNBNPF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CNELBGNBNPF(CNELBGNBNPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		CKFKMLDCAON = FAGMGGJEEDO.CKFKMLDCAON;
		OMNCGLJIBEL = FAGMGGJEEDO.OMNCGLJIBEL;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (BOGOBPCIDHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BOGOBPCIDHF);
		}
		if (IGHEPALOMCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGHEPALOMCN);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}
}
