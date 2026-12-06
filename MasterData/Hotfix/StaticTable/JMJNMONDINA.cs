using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JMJNMONDINA : FNJFJGIKAEC, IMessage<JMJNMONDINA>, IMessage, IEquatable<JMJNMONDINA>, IDeepCloneable<JMJNMONDINA>, OCKHJIPBLAO
{
	private static readonly MessageParser<JMJNMONDINA> MMNJJHHIGGP = new MessageParser<JMJNMONDINA>(() => new JMJNMONDINA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GANJKIFJGNL = 2;

	private string HMDNPLIMFDN = "";

	public const int CLMGOGLDOIJ = 3;

	private string LDJKFJGCFPK = "";

	public const int OFBJPNLLDHP = 4;

	private string AKOMHHLPDNB = "";

	public int[] LJLNLACNKMG;

	public int[] JKIGNFMIFNI;

	[DebuggerNonUserCode]
	public static MessageParser<JMJNMONDINA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubGridReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NLNIOFKGBOH
	{
		get
		{
			return LDJKFJGCFPK;
		}
		set
		{
			LDJKFJGCFPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OGCDMPENHOI => BMIIGAFHLBN;

	public string MAFGBGEHLBJ => NLNIOFKGBOH;

	public string MICLJJNHJEA => OCIPEFDNGOB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMJNMONDINA);
	}

	[DebuggerNonUserCode]
	public JMJNMONDINA Clone()
	{
		return new JMJNMONDINA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMIIGAFHLBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMIIGAFHLBN);
		}
		if (NLNIOFKGBOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLNIOFKGBOH);
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCIPEFDNGOB);
		}
		return num;
	}

	public void Init()
	{
		LJLNLACNKMG = BMIIGAFHLBN.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
		JKIGNFMIFNI = OCIPEFDNGOB.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
	}

	[DebuggerNonUserCode]
	public JMJNMONDINA(JMJNMONDINA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		LDJKFJGCFPK = FAGMGGJEEDO.LDJKFJGCFPK;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BMIIGAFHLBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BMIIGAFHLBN);
		}
		if (NLNIOFKGBOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NLNIOFKGBOH);
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OCIPEFDNGOB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JMJNMONDINA FAGMGGJEEDO)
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
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (NLNIOFKGBOH != FAGMGGJEEDO.NLNIOFKGBOH)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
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
		if (BMIIGAFHLBN.Length != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (NLNIOFKGBOH.Length != 0)
		{
			num ^= NLNIOFKGBOH.GetHashCode();
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JMJNMONDINA()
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
			case 18u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NLNIOFKGBOH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JMJNMONDINA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN.Length != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			if (FAGMGGJEEDO.NLNIOFKGBOH.Length != 0)
			{
				NLNIOFKGBOH = FAGMGGJEEDO.NLNIOFKGBOH;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB.Length != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
