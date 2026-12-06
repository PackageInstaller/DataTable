using System;
using System.Text;
using GF2.FixedMath;
using UnityEngine;

public sealed class AAFFNCNILBB : PFOHOGPEOAD
{
	private enum MPNPMJLLONI
	{
		None,
		Firing,
		Resting
	}

	private const bool KDNGLCJAGNH = true;

	private const int MHJBDLNHFNG = 5000;

	private int JEDFIHGIPFB;

	private int NJGCLBLMPOD;

	private int HCECACGBFEA;

	private MPNPMJLLONI DAJKJCGPHMJ;

	private long AIOKFFHALEI;

	private bool KOBHNJPKBMK;

	private long BMKLKJMPDLM;

	private bool JIFBDBPFCOG;

	private long HBDFFCBJGLN;

	private bool LFALGOCKIMK;

	private void MHPDFMHEKGO(long NPCCFMGCDCI)
	{
		KOBHNJPKBMK = true;
		BMKLKJMPDLM = NPCCFMGCDCI;
	}

	private int AJLHNPFLMKD()
	{
		return Math.Max(0, NJGCLBLMPOD);
	}

	private KJDPLLNIBGE JOJOCBGLNFC(EECGILIAIAN FBDAJJHBKAD, NEAAGALECHG IEELGIJIDAL)
	{
		long num = OMHIICNDGBA.PBPGNMMNBNC;
		if (DAJKJCGPHMJ == MPNPMJLLONI.None)
		{
			ELKFAOMPKPD(MPNPMJLLONI.Firing, num);
		}
		if (DAJKJCGPHMJ == MPNPMJLLONI.Firing)
		{
			if (!KOBHNJPKBMK)
			{
				FBDAJJHBKAD.BMIHLKDEJDB();
				if (JIFBDBPFCOG)
				{
					if (!FMIMAAIHGHJ(JKPKDGJLEKP(), num, HBDFFCBJGLN))
					{
						return KJDPLLNIBGE.RUNNING;
					}
					MHPDFMHEKGO(num);
					FFHOIDNKHCD($"据枪后瞄准等待完成({JKPKDGJLEKP()}ms) → 起算开火时长");
				}
				else
				{
					bool flag = FBDAJJHBKAD.HDHKJHCOCFN();
					bool flag2 = JNEMECKAAMO(5000, num);
					if (flag)
					{
						JIFBDBPFCOG = true;
						HBDFFCBJGLN = num;
						if (!FMIMAAIHGHJ(JKPKDGJLEKP(), num, HBDFFCBJGLN))
						{
							FFHOIDNKHCD($"据枪完成 → 开始额外瞄准等待({JKPKDGJLEKP()}ms)");
							return KJDPLLNIBGE.RUNNING;
						}
						MHPDFMHEKGO(num);
						FFHOIDNKHCD("据枪完成 → 起算开火时长(剔除抬枪耗时)");
					}
					else
					{
						if (!flag2)
						{
							FFHOIDNKHCD("正在据枪，计时暂停并保持停火");
							return KJDPLLNIBGE.RUNNING;
						}
						MHPDFMHEKGO(num);
						FFHOIDNKHCD("据枪等待超时(兜底) → 强制起算开火时长");
						ICGIBJMKKJL.HCACLDKOOCC($"[AttackTargetNode] 怪物实例={FBDAJJHBKAD.DECAHODEMEC}，据枪 {5000}ms 仍未完成（IsGunRaised=否），" + $"兜底强制起算开火时长；疑似据枪被换弹或被控长期阻断，请排查。开火时长={AJLHNPFLMKD()}ms");
					}
				}
			}
			long hCILMBKAGJO = (KOBHNJPKBMK ? BMKLKJMPDLM : AIOKFFHALEI);
			if (FMIMAAIHGHJ(AJLHNPFLMKD(), num, hCILMBKAGJO))
			{
				ELKFAOMPKPD(MPNPMJLLONI.Resting, num);
				FBDAJJHBKAD.BMIHLKDEJDB();
				FBDAJJHBKAD.AOECCINBPJE();
				FFHOIDNKHCD("调用攻击接口 [开火段结束→休息]");
				if (!JNEMECKAAMO(IIIBOIMBBJO(), num))
				{
					return KJDPLLNIBGE.RUNNING;
				}
				return PEFJPIMKFAB();
			}
			bool flag3 = FBDAJJHBKAD.JPDCLNANMIH();
			FFHOIDNKHCD($"调用攻击接口 IPuppet.Shoot(firstShoot={!flag3})");
			FBDAJJHBKAD.HAIABPHKMIA(!flag3);
			return KJDPLLNIBGE.RUNNING;
		}
		if (DAJKJCGPHMJ == MPNPMJLLONI.Resting)
		{
			FFHOIDNKHCD("调用攻击接口 IPuppet.ShootEnd() [休息段]");
			FBDAJJHBKAD.BMIHLKDEJDB();
			FBDAJJHBKAD.AOECCINBPJE();
			if (!DEPBCDEGJHL(FBDAJJHBKAD, IEELGIJIDAL))
			{
				ENIHPNNPKOH();
				return KJDPLLNIBGE.FAIL;
			}
			if (!JNEMECKAAMO(IIIBOIMBBJO(), num))
			{
				return KJDPLLNIBGE.RUNNING;
			}
			return PEFJPIMKFAB();
		}
		ENIHPNNPKOH();
		return KJDPLLNIBGE.SUCC;
	}

	public override void PGOBNPCMNHA()
	{
		base.PGOBNPCMNHA();
		LFALGOCKIMK = false;
	}

	private void ENIHPNNPKOH()
	{
		DAJKJCGPHMJ = MPNPMJLLONI.None;
		AIOKFFHALEI = 0L;
		KOBHNJPKBMK = false;
		BMKLKJMPDLM = 0L;
		JIFBDBPFCOG = false;
		HBDFFCBJGLN = 0L;
	}

	private KJDPLLNIBGE PEFJPIMKFAB()
	{
		ENIHPNNPKOH();
		return KJDPLLNIBGE.SUCC;
	}

	private void ELKFAOMPKPD(MPNPMJLLONI GEGHENLENEF, long NPCCFMGCDCI)
	{
		FFHOIDNKHCD($"阶段 {DAJKJCGPHMJ}->{GEGHENLENEF}");
		DAJKJCGPHMJ = GEGHENLENEF;
		AIOKFFHALEI = NPCCFMGCDCI;
		if (GEGHENLENEF == MPNPMJLLONI.Firing)
		{
			KOBHNJPKBMK = false;
			BMKLKJMPDLM = 0L;
			JIFBDBPFCOG = false;
			HBDFFCBJGLN = 0L;
		}
	}

	private int IIIBOIMBBJO()
	{
		return Math.Max(0, HCECACGBFEA);
	}

	private void FFHOIDNKHCD(string IHIJNGMLPPK)
	{
		if (HIIGJCANFIE.JEKKLONAJKK && HIIGJCANFIE.GGIBHGKOILK(typeof(AAFFNCNILBB)))
		{
			HIIGJCANFIE.CFAGEAGKLIM(OJMGDPAPKNL?.DECAHODEMEC ?? 0, "[AttackTargetNode] " + IHIJNGMLPPK);
		}
	}

	private static bool DEPBCDEGJHL(EECGILIAIAN FBDAJJHBKAD, NEAAGALECHG IEELGIJIDAL)
	{
		if (fix64.EADCAHOAADH(FBDAJJHBKAD.BALBOPDPDHC, fix64.MEKONCAOKFG(0)))
		{
			return false;
		}
		fixV3 fixV4 = FBDAJJHBKAD.BMPKMJAHGJB;
		if (fix64.FNCJFNAMCBH(fixV3.CBMMNJHIOLH(fixV4, IEELGIJIDAL.BMPKMJAHGJB), FBDAJJHBKAD.BALBOPDPDHC))
		{
			return false;
		}
		if (!IEELGIJIDAL.FLLNDMIMMII)
		{
			return FBDAJJHBKAD.NLFLAAAOCOJ(fixV4, IEELGIJIDAL.BMPKMJAHGJB);
		}
		return FBDAJJHBKAD.NLICEAIDEDE(FBDAJJHBKAD.DECAHODEMEC, IEELGIJIDAL.EAAJCAGDKEI);
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		CECHECEMGFI();
		return COPDHIACDBJ(JDNMKPCKAOB);
	}

	private int JKPKDGJLEKP()
	{
		return Math.Max(0, JEDFIHGIPFB);
	}

	private void CECHECEMGFI()
	{
		if (!LFALGOCKIMK)
		{
			uint num = OJMGDPAPKNL.FLCFDOHLMAL();
			NJEJKCJLGKA dataById = LKPKEOCIFAI.BBOECKPEKNI.GetDataById(num);
			if (dataById != null && dataById.IMNDMHLAIHM.Count > 1 && dataById.LDCMIIHGPFC.Count > 1 && dataById.ELJAPKJGCEB.Count > 1)
			{
				JEDFIHGIPFB = UnityEngine.Random.Range((int)dataById.IMNDMHLAIHM[0], (int)dataById.IMNDMHLAIHM[1]);
				NJGCLBLMPOD = UnityEngine.Random.Range((int)dataById.LDCMIIHGPFC[0], (int)dataById.LDCMIIHGPFC[1]);
				HCECACGBFEA = UnityEngine.Random.Range((int)dataById.ELJAPKJGCEB[0], (int)dataById.ELJAPKJGCEB[1]);
			}
			LFALGOCKIMK = true;
		}
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | phase=").Append(DAJKJCGPHMJ).Append(" phaseStart=")
			.Append(AIOKFFHALEI)
			.Append(" aimMs=")
			.Append(JEDFIHGIPFB)
			.Append(" fireMs=")
			.Append(NJGCLBLMPOD)
			.Append(" restMs=")
			.Append(HCECACGBFEA)
			.Append(" aimWaitStarted=")
			.Append(JIFBDBPFCOG)
			.Append(" fireArmed=")
			.Append(KOBHNJPKBMK);
	}

	private KJDPLLNIBGE COPDHIACDBJ(ENDHLKKDEPG JDNMKPCKAOB)
	{
		EECGILIAIAN oJMGDPAPKNL = OJMGDPAPKNL;
		if (oJMGDPAPKNL == null)
		{
			ENIHPNNPKOH();
			return KJDPLLNIBGE.FAIL;
		}
		if (!oJMGDPAPKNL.DILAKKJBCFN())
		{
			ENIHPNNPKOH();
			return KJDPLLNIBGE.FAIL;
		}
		if (!AJDMEJFJFGD.OCKEEMGEBEL(JDNMKPCKAOB, oJMGDPAPKNL, out var IEELGIJIDAL))
		{
			FFHOIDNKHCD("失败：没有有效战斗目标");
			oJMGDPAPKNL.ABKCJDKNAAP();
			ENIHPNNPKOH();
			oJMGDPAPKNL.BMIHLKDEJDB();
			return KJDPLLNIBGE.FAIL;
		}
		if (IEELGIJIDAL.FLLNDMIMMII)
		{
			oJMGDPAPKNL.KIEMJALFEBJ(IEELGIJIDAL.EAAJCAGDKEI);
		}
		else
		{
			oJMGDPAPKNL.EBPMDEMCLCP(IEELGIJIDAL.BMPKMJAHGJB);
		}
		if (!oJMGDPAPKNL.LHCFKNEOEBI)
		{
			FFHOIDNKHCD("失败：移动状态禁止注视，退出锁定并停火");
			ENIHPNNPKOH();
			return KJDPLLNIBGE.FAIL;
		}
		oJMGDPAPKNL.AOECCINBPJE();
		return JOJOCBGLNFC(oJMGDPAPKNL, IEELGIJIDAL);
	}

	private bool JNEMECKAAMO(int JMFBHFILGKD, long NPCCFMGCDCI)
	{
		return FMIMAAIHGHJ(JMFBHFILGKD, NPCCFMGCDCI, AIOKFFHALEI);
	}

	private static bool FMIMAAIHGHJ(int JMFBHFILGKD, long NPCCFMGCDCI, long HCILMBKAGJO)
	{
		if (JMFBHFILGKD <= 0)
		{
			return true;
		}
		return (NPCCFMGCDCI - HCILMBKAGJO) * 1000 >= JMFBHFILGKD * OMHIICNDGBA.OGFJJJNPFAM;
	}

	public AAFFNCNILBB(EECGILIAIAN FBDAJJHBKAD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-78 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}
