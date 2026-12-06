using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GMMHDJHAKKG : FNJFJGIKAEC, IMessage<GMMHDJHAKKG>, IMessage, IEquatable<GMMHDJHAKKG>, IDeepCloneable<GMMHDJHAKKG>
{
	private static readonly MessageParser<GMMHDJHAKKG> MMNJJHHIGGP = new MessageParser<GMMHDJHAKKG>(() => new GMMHDJHAKKG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int ECKECIBJHCI = 3;

	private uint BJDMHGMOCKL;

	public const int HCDOGKKLGEG = 4;

	private uint ELAEBIOOFIN;

	public const int NEKIFCPHJEH = 5;

	private uint MHDJOLDNOPG;

	public const int MHMKHLLBLAG = 6;

	private uint BBFMEGMPIEK;

	[DebuggerNonUserCode]
	public static MessageParser<GMMHDJHAKKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubTriggerEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABPMIDKJMPN
	{
		get
		{
			return ELAEBIOOFIN;
		}
		set
		{
			ELAEBIOOFIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNGAMPMBIIK
	{
		get
		{
			return MHDJOLDNOPG;
		}
		set
		{
			MHDJOLDNOPG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public uint LEHIDNNMLFA => ABPMIDKJMPN;

	public uint DFPCKPOIFBK => KNGAMPMBIIK;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	[DebuggerNonUserCode]
	public GMMHDJHAKKG Clone()
	{
		return new GMMHDJHAKKG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GMMHDJHAKKG FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (ABPMIDKJMPN != FAGMGGJEEDO.ABPMIDKJMPN)
		{
			return false;
		}
		if (KNGAMPMBIIK != FAGMGGJEEDO.KNGAMPMBIIK)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (ABPMIDKJMPN != 0)
		{
			num ^= ABPMIDKJMPN.GetHashCode();
		}
		if (KNGAMPMBIIK != 0)
		{
			num ^= KNGAMPMBIIK.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMMHDJHAKKG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		if (ABPMIDKJMPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ABPMIDKJMPN);
		}
		if (KNGAMPMBIIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KNGAMPMBIIK);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMMHDJHAKKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.ABPMIDKJMPN != 0)
			{
				ABPMIDKJMPN = FAGMGGJEEDO.ABPMIDKJMPN;
			}
			if (FAGMGGJEEDO.KNGAMPMBIIK != 0)
			{
				KNGAMPMBIIK = FAGMGGJEEDO.KNGAMPMBIIK;
			}
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
		}
	}

	[DebuggerNonUserCode]
	public GMMHDJHAKKG(GMMHDJHAKKG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		ELAEBIOOFIN = FAGMGGJEEDO.ELAEBIOOFIN;
		MHDJOLDNOPG = FAGMGGJEEDO.MHDJOLDNOPG;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
	}

	[DebuggerNonUserCode]
	public GMMHDJHAKKG()
	{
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ABPMIDKJMPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KNGAMPMBIIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		if (ABPMIDKJMPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABPMIDKJMPN);
		}
		if (KNGAMPMBIIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNGAMPMBIIK);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
