using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IEPGDGCJACI : FNJFJGIKAEC, IMessage<IEPGDGCJACI>, IMessage, IEquatable<IEPGDGCJACI>, IDeepCloneable<IEPGDGCJACI>
{
	private static readonly MessageParser<IEPGDGCJACI> MMNJJHHIGGP = new MessageParser<IEPGDGCJACI>(() => new IEPGDGCJACI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AMGIDAHLJPF = 2;

	private uint LICIPODLFKN;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int GMNHGABNBEF = 4;

	private uint EAEMBLJMOIH;

	[DebuggerNonUserCode]
	public static MessageParser<IEPGDGCJACI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpTalentKeyBattleSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JFIFEFPEBFB
	{
		get
		{
			return LICIPODLFKN;
		}
		set
		{
			LICIPODLFKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCLPJLOHLBP
	{
		get
		{
			return EAEMBLJMOIH;
		}
		set
		{
			EAEMBLJMOIH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ANBCKPGDJAM => JFIFEFPEBFB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint OOOMLDFDAFD => BCLPJLOHLBP;

	public override long GetID()
	{
		return BCLPJLOHLBP;
	}

	[DebuggerNonUserCode]
	public IEPGDGCJACI(IEPGDGCJACI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LICIPODLFKN = FAGMGGJEEDO.LICIPODLFKN;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EAEMBLJMOIH = FAGMGGJEEDO.EAEMBLJMOIH;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JFIFEFPEBFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BCLPJLOHLBP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IEPGDGCJACI()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JFIFEFPEBFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JFIFEFPEBFB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (BCLPJLOHLBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BCLPJLOHLBP);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JFIFEFPEBFB != 0)
		{
			num ^= JFIFEFPEBFB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (BCLPJLOHLBP != 0)
		{
			num ^= BCLPJLOHLBP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JFIFEFPEBFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFIFEFPEBFB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (BCLPJLOHLBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCLPJLOHLBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IEPGDGCJACI Clone()
	{
		return new IEPGDGCJACI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEPGDGCJACI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEPGDGCJACI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JFIFEFPEBFB != 0)
			{
				JFIFEFPEBFB = FAGMGGJEEDO.JFIFEFPEBFB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.BCLPJLOHLBP != 0)
			{
				BCLPJLOHLBP = FAGMGGJEEDO.BCLPJLOHLBP;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IEPGDGCJACI FAGMGGJEEDO)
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
		if (JFIFEFPEBFB != FAGMGGJEEDO.JFIFEFPEBFB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (BCLPJLOHLBP != FAGMGGJEEDO.BCLPJLOHLBP)
		{
			return false;
		}
		return true;
	}
}
