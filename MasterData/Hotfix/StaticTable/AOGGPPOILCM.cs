using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AOGGPPOILCM : FNJFJGIKAEC, IMessage<AOGGPPOILCM>, IMessage, IEquatable<AOGGPPOILCM>, IDeepCloneable<AOGGPPOILCM>, OCKHJIPBLAO
{
	private static readonly MessageParser<AOGGPPOILCM> MMNJJHHIGGP = new MessageParser<AOGGPPOILCM>(() => new AOGGPPOILCM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KLKKDEJDHJN = 2;

	private string PENPNMBMIPM = "";

	public const int NCINFPFKICI = 3;

	private string JIOBJNKOKNA = "";

	public const int ILMCHHHEGMI = 4;

	private string BKAOGDCAIDK = "";

	[CompilerGenerated]
	private List<List<uint>> HIPKJBEFACL__BackingField;

	[CompilerGenerated]
	private int AMPLHBLKBPK__BackingField;

	[CompilerGenerated]
	private int LJBOEIGGPOD__BackingField;

	[CompilerGenerated]
	private int HNIAHMMKMEH__BackingField;

	[CompilerGenerated]
	private int HPCLEMIJGCO__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<AOGGPPOILCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleShapeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string HFMEINEPBBE
	{
		get
		{
			return PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LGDNAJAPDHE
	{
		get
		{
			return BKAOGDCAIDK;
		}
		set
		{
			BKAOGDCAIDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FJGNLLKNIHD => HFMEINEPBBE;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string NMKKMNKICBD => LGDNAJAPDHE;

	public List<List<uint>> MPHELGJFLJC
	{
		[CompilerGenerated]
		get
		{
			return HIPKJBEFACL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIPKJBEFACL__BackingField = value;
		}
	}

	public int JBGCJPFHIAJ
	{
		[CompilerGenerated]
		get
		{
			return AMPLHBLKBPK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AMPLHBLKBPK__BackingField = value;
		}
	}

	public int ICGMCAOAHCH
	{
		[CompilerGenerated]
		get
		{
			return LJBOEIGGPOD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJBOEIGGPOD__BackingField = value;
		}
	}

	public int IPAHHGFCOBC
	{
		[CompilerGenerated]
		get
		{
			return HNIAHMMKMEH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HNIAHMMKMEH__BackingField = value;
		}
	}

	public int GEBDCJDHHAG
	{
		[CompilerGenerated]
		get
		{
			return HPCLEMIJGCO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPCLEMIJGCO__BackingField = value;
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
		if (HFMEINEPBBE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HFMEINEPBBE);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LGDNAJAPDHE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOGGPPOILCM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AOGGPPOILCM FAGMGGJEEDO)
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
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (LGDNAJAPDHE != FAGMGGJEEDO.LGDNAJAPDHE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AOGGPPOILCM(AOGGPPOILCM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		BKAOGDCAIDK = FAGMGGJEEDO.BKAOGDCAIDK;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
	{
		string[] array = OPADFCOKLIM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		JBGCJPFHIAJ = int.Parse(array[0]);
		ICGMCAOAHCH = int.Parse(array[1]);
		string[] array2 = HFMEINEPBBE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		MPHELGJFLJC = new List<List<uint>>();
		string[] array3 = array2;
		foreach (string text in array3)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			List<uint> list = new List<uint>();
			MPHELGJFLJC.Add(list);
			string[] array4 = text.Trim('[').Trim(']').Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int j = 0; j < array4.Length; j++)
			{
				if (uint.TryParse(array4[j], out var result))
				{
					list.Add(result);
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC($"Battle_Shape id:{BJHIGAPDGBP} Shape字段中 {text} 有无法解析为 uint的字符");
				}
			}
		}
		string[] array5 = LGDNAJAPDHE.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		IPAHHGFCOBC = int.Parse(array5[0]);
		GEBDCJDHHAG = int.Parse(array5[1]);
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
				HFMEINEPBBE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				LGDNAJAPDHE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AOGGPPOILCM Clone()
	{
		return new AOGGPPOILCM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOGGPPOILCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFMEINEPBBE.Length != 0)
			{
				HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.LGDNAJAPDHE.Length != 0)
			{
				LGDNAJAPDHE = FAGMGGJEEDO.LGDNAJAPDHE;
			}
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
		if (HFMEINEPBBE.Length != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			num ^= LGDNAJAPDHE.GetHashCode();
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
		if (HFMEINEPBBE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HFMEINEPBBE);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGDNAJAPDHE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AOGGPPOILCM()
	{
	}
}
