using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class HDBGGOJCGDK : AMIBIJIDOID
{
	[CompilerGenerated]
	private sealed class ODLIGPEAMJL
	{
		public EJPGKPFOGBN pvpOpponentInfo;

		public AIFHJFOPFIN pvpStageParam;

		public HDBGGOJCGDK _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		public ODLIGPEAMJL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void LNCIAHAOFIP(object o)
		{
			Singleton<IPEDFCLPJCD>.Instance.GCLACBBEKDC(pvpOpponentInfo.MEEFGMLIFEM, (int ret) =>
			{
				if (ret == -1000001)
				{
					LoggerHelper.Info("AFK_PVP回包");
					Singleton<IPEDFCLPJCD>.Instance.APFLLCOLBPC(pvpStageParam);
				}
				else
				{
					_003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.DoReward;
				}
			});
		}

		internal void PJMKCEDOBGO(int ret)
		{
			if (ret == -1000001)
			{
				LoggerHelper.Info("AFK_PVP回包");
				Singleton<IPEDFCLPJCD>.Instance.APFLLCOLBPC(pvpStageParam);
			}
			else
			{
				_003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.DoReward;
			}
		}
	}

	private bool KFDJNLJPHJJ()
	{
		HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
		if (hBINEAKOOGO.CHKKFHNDLNA != null && hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG != null && hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Count > 0)
		{
			return true;
		}
		return false;
	}

	protected override void HJLPBKBGICC()
	{
		LoggerHelper.Info("AFK_PVP领奖");
		KIFICDPDCNE = IJNMKFBGDDJ.DoingReward;
		List<uint> list = new List<uint>();
		for (uint num = 1u; num <= 3; num++)
		{
			int num2 = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(Singleton<IPEDFCLPJCD>.Instance.DNEIMDPHAFN.HLFEJJLAOEP);
			uint num3 = LKPKEOCIFAI.MPNKBMMMJNL.GetDataById(num).IMBDBDFDNLH;
			if (!Singleton<IPEDFCLPJCD>.Instance.PPLJFDJOOKD(num) && num2 >= num3)
			{
				list.Add(num);
			}
		}
		if (list.Count > 0)
		{
			Singleton<IPEDFCLPJCD>.Instance.IFHLCGBHJMB(list.ToArray(), (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(DNMJAGKFBKD, null, EGNEOBEKBEO: false, KGLOKKNMGBF: true)
					{
						AGNDHMKHCAB = true
					};
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					DNMJAGKFBKD();
				}
			});
		}
		else
		{
			DNMJAGKFBKD();
		}
	}

	private EJPGKPFOGBN CDLLBFFCAHF()
	{
		EJPGKPFOGBN[] dCMLOCOKJAC = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM.DCMLOCOKJAC;
		EJPGKPFOGBN eJPGKPFOGBN = null;
		if (AMNLAPCHKLM.CHKKFHNDLNA == null || AMNLAPCHKLM.CHKKFHNDLNA.OFOMKEHBOKB == 0)
		{
			int num = 0;
			while (eJPGKPFOGBN == null && dCMLOCOKJAC.Length > num)
			{
				if (dCMLOCOKJAC[num].PLDNADKNAIA == 0)
				{
					eJPGKPFOGBN = dCMLOCOKJAC[num];
					break;
				}
				num++;
			}
		}
		else if (AMNLAPCHKLM.CHKKFHNDLNA.OFOMKEHBOKB == 1)
		{
			int num2 = Singleton<IPEDFCLPJCD>.Instance.NNHHFBKFNMO(Singleton<IPEDFCLPJCD>.Instance.POHBCKDKLAP, 0);
			int num3 = int.MaxValue;
			EJPGKPFOGBN[] array = dCMLOCOKJAC;
			foreach (EJPGKPFOGBN eJPGKPFOGBN2 in array)
			{
				if (eJPGKPFOGBN2.PLDNADKNAIA == 0 && CGEMHMDNGBH.GILFOBPFLDA(eJPGKPFOGBN2.NGHOFMJGMLP() - num2) < num3)
				{
					num3 = CGEMHMDNGBH.GILFOBPFLDA(eJPGKPFOGBN2.NGHOFMJGMLP() - num2);
					eJPGKPFOGBN = eJPGKPFOGBN2;
				}
			}
		}
		else if (AMNLAPCHKLM.CHKKFHNDLNA.OFOMKEHBOKB == 2)
		{
			EJPGKPFOGBN[] array = dCMLOCOKJAC;
			foreach (EJPGKPFOGBN eJPGKPFOGBN3 in array)
			{
				if (eJPGKPFOGBN3.PLDNADKNAIA == 0 && (eJPGKPFOGBN == null || eJPGKPFOGBN.NGHOFMJGMLP() > eJPGKPFOGBN3.NGHOFMJGMLP()))
				{
					eJPGKPFOGBN = eJPGKPFOGBN3;
				}
			}
		}
		return eJPGKPFOGBN;
	}

	public override bool AFFJPPPMDLD(out string NOEFMOIEJAD)
	{
		NOEFMOIEJAD = "";
		if (!base.AFFJPPPMDLD(out NOEFMOIEJAD))
		{
			return false;
		}
		if (!KFDJNLJPHJJ())
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(360022);
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void AFAFGHJPLMC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(DNMJAGKFBKD, null, EGNEOBEKBEO: false, KGLOKKNMGBF: true)
			{
				AGNDHMKHCAB = true
			};
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			DNMJAGKFBKD();
		}
	}

	public override bool DDFOJMHHHLA(out string NOEFMOIEJAD)
	{
		if (!base.DDFOJMHHHLA(out NOEFMOIEJAD))
		{
			return false;
		}
		if (!KBKCHGFCLIG())
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(360086);
			return false;
		}
		string value = Singleton<IPEDFCLPJCD>.Instance.MMIOPELJKIA(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), Singleton<IPEDFCLPJCD>.Instance.OKJCFKMOBAJ);
		if (Singleton<IPEDFCLPJCD>.Instance.LJNDBIKCIFK <= 0 || string.IsNullOrEmpty(value))
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(120151);
			return false;
		}
		return true;
	}

	protected override void EFPAFAJKLJK()
	{
		ODLIGPEAMJL CS_0024_003C_003E8__locals12 = new ODLIGPEAMJL();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.pvpOpponentInfo = CDLLBFFCAHF();
		if (CS_0024_003C_003E8__locals12.pvpOpponentInfo == null)
		{
			KIFICDPDCNE = IJNMKFBGDDJ.DoReward;
			return;
		}
		CS_0024_003C_003E8__locals12.pvpStageParam = new AIFHJFOPFIN();
		CS_0024_003C_003E8__locals12.pvpStageParam.PHOPOONHANL = CS_0024_003C_003E8__locals12.pvpOpponentInfo.MEEFGMLIFEM;
		CS_0024_003C_003E8__locals12.pvpStageParam.DIKFDNMMGGD = CS_0024_003C_003E8__locals12.pvpOpponentInfo.DHIALHLNLFH;
		LoggerHelper.Info("AFK_PVP对象" + CS_0024_003C_003E8__locals12.pvpOpponentInfo.LOFOELMBDBM);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			Singleton<IPEDFCLPJCD>.Instance.GCLACBBEKDC(CS_0024_003C_003E8__locals12.pvpOpponentInfo.MEEFGMLIFEM, (int ret) =>
			{
				if (ret == -1000001)
				{
					LoggerHelper.Info("AFK_PVP回包");
					Singleton<IPEDFCLPJCD>.Instance.APFLLCOLBPC(CS_0024_003C_003E8__locals12.pvpStageParam);
				}
				else
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.DoReward;
				}
			});
		});
	}

	private bool KBKCHGFCLIG()
	{
		List<EOICOPLMKAL> list = Singleton<IPEDFCLPJCD>.Instance.ANCGNMMHFNI(Singleton<IPEDFCLPJCD>.Instance.POHBCKDKLAP, 0);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null)
			{
				return true;
			}
		}
		return false;
	}

	public override bool IJMABHHNHPM()
	{
		if (BNGMAKOMKFF.HGFLMPLBCBD(102u) <= 0)
		{
			return false;
		}
		if (CDLLBFFCAHF() == null)
		{
			return false;
		}
		return base.IJMABHHNHPM();
	}
}
