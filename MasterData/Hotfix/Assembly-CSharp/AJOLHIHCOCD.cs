using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class AJOLHIHCOCD
{
	public FAEHAADGHNP JKBFIAPPDKF;

	public List<DDGLJAGIPOG> BPDHLDPECAO;

	public uint BJHIGAPDGBP => JKBFIAPPDKF.BJHIGAPDGBP;

	public bool FNLGCMJABCJ
	{
		get
		{
			bool flag = false;
			bool flag2 = false;
			RepeatedField<uint> repeatedField = JKBFIAPPDKF.MGPHKNMPCNJ;
			flag = repeatedField.Count == 0 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(repeatedField[0]);
			flag2 = JKBFIAPPDKF.CBNBLLBHFNP == 0 || Singleton<KILGDGPEMBF>.Instance.CNOGNNHKPJG(JKBFIAPPDKF.CBNBLLBHFNP).ANCLLGMIGPE;
			if (flag & flag2)
			{
				return Singleton<KILGDGPEMBF>.Instance.GOGKCJDDHJB(JKBFIAPPDKF.IHCHOJFOAAJ);
			}
			return false;
		}
	}

	public int NAEJIDJEDKH
	{
		get
		{
			int num = 0;
			foreach (DDGLJAGIPOG item in BPDHLDPECAO)
			{
				if (item.ANCLLGMIGPE && JKBFIAPPDKF.CFABEMEOOOI.Contains(item.BJHIGAPDGBP))
				{
					num++;
				}
			}
			return GFMath.RoundToInt((float)num * 100f / (float)OBCPFFEOLPO);
		}
	}

	public bool ANCLLGMIGPE => NAEJIDJEDKH >= 100;

	public int CFDDLCKAEEB
	{
		get
		{
			int num = 0;
			foreach (DDGLJAGIPOG item in BPDHLDPECAO)
			{
				if (JKBFIAPPDKF.CFABEMEOOOI.Contains(item.BJHIGAPDGBP) && item.IAMEIIJMJIN)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int OBCPFFEOLPO => JKBFIAPPDKF.CFABEMEOOOI.Count;

	private int IENBEGJFGMC => GFMath.RoundToInt((float)CFDDLCKAEEB * 100f / (float)JKBFIAPPDKF.CFABEMEOOOI.Count);

	public bool NCJGGAEGIEC
	{
		get
		{
			if (EAEBGPHEMCM())
			{
				return IENBEGJFGMC >= 100;
			}
			return false;
		}
	}

	public bool EDLALKJILIH => Singleton<KILGDGPEMBF>.Instance.JDPIGONHDLL(JKBFIAPPDKF.IHCHOJFOAAJ);

	public AJOLHIHCOCD(FAEHAADGHNP DMLAAAJAFLL)
	{
		JKBFIAPPDKF = DMLAAAJAFLL;
		BPDHLDPECAO = Singleton<KILGDGPEMBF>.Instance.DIFIJAHBGON(DMLAAAJAFLL.IHCHOJFOAAJ);
	}

	public bool FCCMPKJFACA()
	{
		if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_section_{JKBFIAPPDKF.IHCHOJFOAAJ}") == 0)
		{
			return true;
		}
		return false;
	}

	public bool EAEBGPHEMCM()
	{
		EKPINDPCIKI dataById = LKPKEOCIFAI.KFHDFCEKFEA.GetDataById(JKBFIAPPDKF.IHCHOJFOAAJ);
		if (dataById == null || dataById.JLMBMBFEDOJ == null || dataById.JLMBMBFEDOJ.Count == 0)
		{
			foreach (DDGLJAGIPOG item in BPDHLDPECAO)
			{
				if (item.IAMEIIJMJIN && !item.EDLALKJILIH)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void NNECMCBLDMM()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_section_{JKBFIAPPDKF.IHCHOJFOAAJ}", 1);
	}

	public bool EMAFBBDHPEB()
	{
		if (!FNLGCMJABCJ)
		{
			return false;
		}
		if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_section_{JKBFIAPPDKF.IHCHOJFOAAJ}") == 0)
		{
			return true;
		}
		EKPINDPCIKI dataById = LKPKEOCIFAI.KFHDFCEKFEA.GetDataById(JKBFIAPPDKF.IHCHOJFOAAJ);
		if (dataById == null || dataById.JLMBMBFEDOJ == null || dataById.JLMBMBFEDOJ.Count == 0)
		{
			foreach (DDGLJAGIPOG item in BPDHLDPECAO)
			{
				if (item.IAMEIIJMJIN && !item.EDLALKJILIH)
				{
					return true;
				}
			}
			return false;
		}
		if (NCJGGAEGIEC && !EDLALKJILIH)
		{
			return true;
		}
		foreach (DDGLJAGIPOG item2 in BPDHLDPECAO)
		{
			if (item2.IAMEIIJMJIN && !item2.EDLALKJILIH)
			{
				return true;
			}
		}
		return false;
	}
}
