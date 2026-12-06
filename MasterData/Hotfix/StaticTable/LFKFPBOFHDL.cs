using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LFKFPBOFHDL : FNJFJGIKAEC, IMessage<LFKFPBOFHDL>, IMessage, IEquatable<LFKFPBOFHDL>, IDeepCloneable<LFKFPBOFHDL>, OCKHJIPBLAO
{
	private static readonly MessageParser<LFKFPBOFHDL> MMNJJHHIGGP = new MessageParser<LFKFPBOFHDL>(() => new LFKFPBOFHDL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int HIMPMFHIGOA = 3;

	private string EEPJEONBCLO = "";

	public const int COOKKKPMHJI = 4;

	private string CNMAALPKHEF = "";

	public const int CBDOLPMDMBL = 5;

	private string FDMGNBGPNKB = "";

	public List<int> NCNICNLOGDF = new List<int>();

	public List<int> PAKFKLDBJNK = new List<int>();

	public List<MPPHCKGIHCF> GNCIIBBOCBA = new List<MPPHCKGIHCF>();

	[DebuggerNonUserCode]
	public static MessageParser<LFKFPBOFHDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BuffShareLimitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MEHKCJEJPLI
	{
		get
		{
			return EEPJEONBCLO;
		}
		set
		{
			EEPJEONBCLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EEFPHMEGNJB
	{
		get
		{
			return CNMAALPKHEF;
		}
		set
		{
			CNMAALPKHEF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LNACJKKBFCK
	{
		get
		{
			return FDMGNBGPNKB;
		}
		set
		{
			FDMGNBGPNKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string GNHLOGBGEIM => MEHKCJEJPLI;

	public string HPLEEOKOEGO => EEFPHMEGNJB;

	public string AIGDKNCFJMJ => LNACJKKBFCK;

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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MEHKCJEJPLI = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EEFPHMEGNJB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				LNACJKKBFCK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LFKFPBOFHDL FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (MEHKCJEJPLI != FAGMGGJEEDO.MEHKCJEJPLI)
		{
			return false;
		}
		if (EEFPHMEGNJB != FAGMGGJEEDO.EEFPHMEGNJB)
		{
			return false;
		}
		if (LNACJKKBFCK != FAGMGGJEEDO.LNACJKKBFCK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFKFPBOFHDL);
	}

	[DebuggerNonUserCode]
	public LFKFPBOFHDL(LFKFPBOFHDL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO;
		CNMAALPKHEF = FAGMGGJEEDO.CNMAALPKHEF;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB;
	}

	[DebuggerNonUserCode]
	public LFKFPBOFHDL()
	{
	}

	public void Init()
	{
		string[] array = GNHLOGBGEIM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		string[] array2 = HPLEEOKOEGO.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		string[] array3 = AIGDKNCFJMJ.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (array2.Length != array3.Length)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"gun_grade，Length:{array2.Length} 和 bufflist,Length:{array3.Length} 数据对不上，请相关策划检查配置");
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				NCNICNLOGDF.Add(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[i].BBIDCLOJABF()));
			}
		}
		for (int j = 0; j < array2.Length; j++)
		{
			if (!string.IsNullOrEmpty(array2[j]))
			{
				PAKFKLDBJNK.Add(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array2[j].BBIDCLOJABF()));
			}
		}
		for (int k = 0; k < array2.Length; k++)
		{
			string[] array4 = array3[k].Split(FOLNGIKNDAM.GLJPJKMCGDD);
			if (array4.Length != 2)
			{
				NKPCJIMOOLG.HCACLDKOOCC("bufflist是否没配层数上限？");
			}
			int lCHABBJIFDJ = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array4[1].BBIDCLOJABF());
			GNCIIBBOCBA.Add(new MPPHCKGIHCF(lCHABBJIFDJ, array4[0]));
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LFKFPBOFHDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.MEHKCJEJPLI.Length != 0)
			{
				MEHKCJEJPLI = FAGMGGJEEDO.MEHKCJEJPLI;
			}
			if (FAGMGGJEEDO.EEFPHMEGNJB.Length != 0)
			{
				EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB;
			}
			if (FAGMGGJEEDO.LNACJKKBFCK.Length != 0)
			{
				LNACJKKBFCK = FAGMGGJEEDO.LNACJKKBFCK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LFKFPBOFHDL Clone()
	{
		return new LFKFPBOFHDL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (MEHKCJEJPLI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MEHKCJEJPLI);
		}
		if (EEFPHMEGNJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EEFPHMEGNJB);
		}
		if (LNACJKKBFCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LNACJKKBFCK);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (MEHKCJEJPLI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MEHKCJEJPLI);
		}
		if (EEFPHMEGNJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EEFPHMEGNJB);
		}
		if (LNACJKKBFCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LNACJKKBFCK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (MEHKCJEJPLI.Length != 0)
		{
			num ^= MEHKCJEJPLI.GetHashCode();
		}
		if (EEFPHMEGNJB.Length != 0)
		{
			num ^= EEFPHMEGNJB.GetHashCode();
		}
		if (LNACJKKBFCK.Length != 0)
		{
			num ^= LNACJKKBFCK.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
