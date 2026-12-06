using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KANPGIHHPPH : FNJFJGIKAEC, IMessage<KANPGIHHPPH>, IMessage, IEquatable<KANPGIHHPPH>, IDeepCloneable<KANPGIHHPPH>
{
	private static readonly MessageParser<KANPGIHHPPH> MMNJJHHIGGP = new MessageParser<KANPGIHHPPH>(() => new KANPGIHHPPH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int BAKNFKLNJEI = 3;

	private JPKBLHJDOAI JMIGJCDAHLI;

	public const int KJDFIGMLJAD = 4;

	private JHCFGJPMEPJ LKEEGJDMIOJ;

	public const int BBDJJICJJPA = 5;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int HGMLOGLEBBM = 7;

	private uint JNBAFEFKGLN;

	[DebuggerNonUserCode]
	public static MessageParser<KANPGIHHPPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopDailyQuestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FPOOBNFFAHG
	{
		get
		{
			return JMIGJCDAHLI;
		}
		set
		{
			JMIGJCDAHLI = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GEHGMPEGIGK
	{
		get
		{
			return LKEEGJDMIOJ;
		}
		set
		{
			LKEEGJDMIOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONHIKJGODG
	{
		get
		{
			return JNBAFEFKGLN;
		}
		set
		{
			JNBAFEFKGLN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public JPKBLHJDOAI MJGFNLNAMIA => FPOOBNFFAHG;

	public JHCFGJPMEPJ EBCBACLDIMF => GEHGMPEGIGK;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	[DebuggerNonUserCode]
	public void MergeFrom(KANPGIHHPPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.JMIGJCDAHLI != null)
		{
			if (JMIGJCDAHLI == null)
			{
				JMIGJCDAHLI = new JPKBLHJDOAI();
			}
			FPOOBNFFAHG.MergeFrom(FAGMGGJEEDO.FPOOBNFFAHG);
		}
		if (FAGMGGJEEDO.LKEEGJDMIOJ != null)
		{
			if (LKEEGJDMIOJ == null)
			{
				LKEEGJDMIOJ = new JHCFGJPMEPJ();
			}
			GEHGMPEGIGK.MergeFrom(FAGMGGJEEDO.GEHGMPEGIGK);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (JMIGJCDAHLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FPOOBNFFAHG);
		}
		if (LKEEGJDMIOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GEHGMPEGIGK);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (JMIGJCDAHLI == null)
				{
					JMIGJCDAHLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMIGJCDAHLI);
				break;
			case 34u:
				if (LKEEGJDMIOJ == null)
				{
					LKEEGJDMIOJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(LKEEGJDMIOJ);
				break;
			case 40u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (JMIGJCDAHLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FPOOBNFFAHG);
		}
		if (LKEEGJDMIOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEHGMPEGIGK);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KANPGIHHPPH FAGMGGJEEDO)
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
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!object.Equals(FPOOBNFFAHG, FAGMGGJEEDO.FPOOBNFFAHG))
		{
			return false;
		}
		if (!object.Equals(GEHGMPEGIGK, FAGMGGJEEDO.GEHGMPEGIGK))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KANPGIHHPPH Clone()
	{
		return new KANPGIHHPPH(this);
	}

	[DebuggerNonUserCode]
	public KANPGIHHPPH()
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
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (JMIGJCDAHLI != null)
		{
			num ^= FPOOBNFFAHG.GetHashCode();
		}
		if (LKEEGJDMIOJ != null)
		{
			num ^= GEHGMPEGIGK.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KANPGIHHPPH(KANPGIHHPPH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		FPOOBNFFAHG = ((FAGMGGJEEDO.JMIGJCDAHLI != null) ? FAGMGGJEEDO.FPOOBNFFAHG.Clone() : null);
		GEHGMPEGIGK = ((FAGMGGJEEDO.LKEEGJDMIOJ != null) ? FAGMGGJEEDO.GEHGMPEGIGK.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KANPGIHHPPH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
