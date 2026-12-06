using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

internal class HEFIKEHGAOK
{
	[CompilerGenerated]
	private int JHHEMJFIEMP__BackingField;

	internal bool CGCMCHPJEMK;

	[CompilerGenerated]
	private bool ELAJOCKDDGC__BackingField;

	private Random HIBBBJFCMJO = new Random();

	private string EGBJIDOIHOG = "";

	private List<string> HFKELLILMHD = new List<string>();

	private bool BKLCKNGEIED;

	internal int MJLOJFKOEED
	{
		[CompilerGenerated]
		get
		{
			return JHHEMJFIEMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHHEMJFIEMP__BackingField = value;
		}
	}

	internal bool NKJEJJMOLDA
	{
		get
		{
			if (MJLOJFKOEED != -1)
			{
				return !CGCMCHPJEMK;
			}
			return false;
		}
	}

	internal bool CPKOKLBKPPO
	{
		[CompilerGenerated]
		get
		{
			return ELAJOCKDDGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELAJOCKDDGC__BackingField = value;
		}
	}

	public string LGIIHILLIEG()
	{
		string result = "";
		if (HFKELLILMHD == null)
		{
			return result;
		}
		if (HFKELLILMHD.Count < 2)
		{
			result = HFKELLILMHD.get_Item(0);
			HDGAPLCDFKJ();
			return result;
		}
		if (BKLCKNGEIED)
		{
			int index = HIBBBJFCMJO.Next(0, HFKELLILMHD.Count);
			result = HFKELLILMHD.get_Item(index);
			HFKELLILMHD.Remove(result);
			HDGAPLCDFKJ();
		}
		else
		{
			int index2 = HIBBBJFCMJO.Next(0, HFKELLILMHD.Count - 1);
			result = HFKELLILMHD.get_Item(index2);
			HFKELLILMHD.Remove(result);
		}
		return result;
	}

	public void HDGAPLCDFKJ()
	{
		EGBJIDOIHOG = "";
		HFKELLILMHD.Clear();
		BKLCKNGEIED = false;
	}

	public bool FICNCHNALLI(DCHOHJHIGOA IMGMGNEHCGF)
	{
		if (EGBJIDOIHOG != "")
		{
			return IMGMGNEHCGF.JIHMJKMMILL == EGBJIDOIHOG;
		}
		return false;
	}

	internal void HJLNLEADINB(bool HCLCAPMABPE)
	{
		CPKOKLBKPPO = HCLCAPMABPE;
	}

	public void JIPMCCELHAN()
	{
		MJLOJFKOEED = -1;
		CGCMCHPJEMK = false;
	}

	public void HOEPAPONJCH(string EDEEIIGLIBH, List<string> EMLENHFKBKL, bool EFBOODABGEP = false)
	{
		if (!(EDEEIIGLIBH == EGBJIDOIHOG))
		{
			HDGAPLCDFKJ();
			EGBJIDOIHOG = EDEEIIGLIBH;
			HFKELLILMHD = EMLENHFKBKL;
			BKLCKNGEIED = EFBOODABGEP;
		}
	}

	internal void IACOCDIDOEE()
	{
		MJLOJFKOEED = -1;
		CPKOKLBKPPO = false;
	}

	internal void DJOKLNEAKIH(int KOOIMILBHOL, bool HKAJEOIJAAI)
	{
		MJLOJFKOEED = KOOIMILBHOL;
		CGCMCHPJEMK = HKAJEOIJAAI;
		Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DJumpLabelRegistered, null, MJLOJFKOEED);
	}

	internal void NIJCKENBIHJ()
	{
		IACOCDIDOEE();
		HDGAPLCDFKJ();
	}
}
