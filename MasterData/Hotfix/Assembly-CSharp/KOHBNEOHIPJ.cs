using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class KOHBNEOHIPJ : KNENPGBDCJE
{
	public class APDDHANMPEF
	{
		public uint CMIJCFHPPEM;

		public float DFHBHLEEKLC;

		public MIDCHPOCOAJ AGFOOEIJDHF;

		public KOHBNEOHIPJ EIKBPCDDPBM;

		public EEDMAIKFGPE BDGFOHHAONG;

		public BMGBLAKBGPL PGHIOPLDGKB()
		{
			if (BDGFOHHAONG == EEDMAIKFGPE.Attack)
			{
				return BMGBLAKBGPL.Attack;
			}
			if (BDGFOHHAONG == EEDMAIKFGPE.Skill_1)
			{
				return BMGBLAKBGPL.Skill_1;
			}
			if (BDGFOHHAONG == EEDMAIKFGPE.Skill_2)
			{
				return BMGBLAKBGPL.Skill_2;
			}
			return BMGBLAKBGPL.Idle;
		}

		public double BEKHOMNAEMO()
		{
			return Math.Max(0.0, PHHBKPLOMIB() - (double)Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK);
		}

		public AIDOIOPOLOD FAMPFDMHIFL()
		{
			uint num = CMFKNPKNIGO().IKJKIJCIPIJ;
			OHNFGCMDGCN dataById = LKPKEOCIFAI.LIICHHLNFOP.GetDataById(num);
			if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
			{
				LoggerHelper.Error("技能配置有误," + CMIJCFHPPEM + "技能缺少基础函数");
				return null;
			}
			uint num2 = dataById.BJHIGAPDGBP[0];
			return LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(num2);
		}

		public void AAHLMJMJLOG(MIDCHPOCOAJ IEELGIJIDAL)
		{
			EIKBPCDDPBM.FKAKPNKCKJO(this, IEELGIJIDAL);
		}

		public APDDHANMPEF()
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

		public KACFPMJMCIL DFHBJFMABCE()
		{
			uint num = FAMPFDMHIFL().PLDNADKNAIA[0];
			return LKPKEOCIFAI.HGAFFOBCBML.GetDataById(num);
		}

		public LJBNAAILHEL CMFKNPKNIGO()
		{
			return LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(CMIJCFHPPEM);
		}

		public string LDGPGDOLLCJ()
		{
			if (BDGFOHHAONG == EEDMAIKFGPE.Attack)
			{
				return "battle_skill_attack1";
			}
			if (BDGFOHHAONG == EEDMAIKFGPE.Skill_1)
			{
				return "battle_skill1";
			}
			if (BDGFOHHAONG == EEDMAIKFGPE.Skill_2)
			{
				return "battle_skill2";
			}
			return "";
		}

		public bool HDGHMAOGEDP()
		{
			return (double)Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK >= PHHBKPLOMIB();
		}

		public double DFFCPEGLCKA()
		{
			double num = 1.0;
			num = ((BDGFOHHAONG != EEDMAIKFGPE.Attack) ? ((double)AGFOOEIJDHF.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Skill_CD)) : ((double)AGFOOEIJDHF.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Attack_CD)));
			return CMFKNPKNIGO().DJDIEELCCBG * (1.0 - num);
		}

		public double PHHBKPLOMIB()
		{
			return DFFCPEGLCKA() + (double)DFHBHLEEKLC;
		}
	}

	private Dictionary<EEDMAIKFGPE, APDDHANMPEF> MFLGKHJPBGN = new Dictionary<EEDMAIKFGPE, APDDHANMPEF>();

	private float NGACBFIGMKB;

	private uint IDLONEHHLDM;

	public uint HLAOPOMLMFN => IDLONEHHLDM;

	public bool EPDAFFJOOPF()
	{
		return (HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.Prohibit_Attack) ?? 0f) > 0f;
	}

	public override void FAGHHFMMNLH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFF*/;
	}

	public void EGADOOBAOPG()
	{
		LoggerHelper.Info(IIHMKDNGOAA.name + " - 技能释放结束");
		IGGPAILHDAB(ACKOOLJKGCD.OnEndSkill);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnGunSkillCastEnd, AGFOOEIJDHF, null);
		NGACBFIGMKB = 0f;
		KAFDBHLPPGI();
	}

	public void EFBMDPLJHIO(EEDMAIKFGPE BDGFOHHAONG)
	{
		uint num;
		switch (BDGFOHHAONG)
		{
		case EEDMAIKFGPE.Attack:
			return;
		default:
			num = (AGFOOEIJDHF as EGAEFMHBKFJ).INPCDELNIBI().NLEDEMNNOGJ;
			break;
		case EEDMAIKFGPE.Skill_1:
			num = (AGFOOEIJDHF as EGAEFMHBKFJ).INPCDELNIBI().EDOPELMMMDO;
			break;
		}
		uint cMIJCFHPPEM = num;
		MFLGKHJPBGN.Remove(EEDMAIKFGPE.Skill_1);
		MFLGKHJPBGN.Remove(EEDMAIKFGPE.Skill_2);
		APDDHANMPEF value = new APDDHANMPEF
		{
			CMIJCFHPPEM = cMIJCFHPPEM,
			DFHBHLEEKLC = 0f,
			BDGFOHHAONG = BDGFOHHAONG,
			AGFOOEIJDHF = (MIDCHPOCOAJ)AGFOOEIJDHF,
			EIKBPCDDPBM = this
		};
		MFLGKHJPBGN.Add(BDGFOHHAONG, value);
		IGGPAILHDAB(ACKOOLJKGCD.OnSkillAdd);
		(AGFOOEIJDHF as MIDCHPOCOAJ)?.EHKHDKBIIGH.Clear();
	}

	public Dictionary<EEDMAIKFGPE, APDDHANMPEF> GOAGGEKDGLB()
	{
		return MFLGKHJPBGN;
	}

	private void KAFDBHLPPGI()
	{
		if (IDLONEHHLDM != 0)
		{
			HFDJAMHIMAA<KOLKCGIIHIP>()?.FFIPGFDMAAD();
		}
		IDLONEHHLDM = 0u;
	}

	public override void PPDFDNHBAIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFF*/;
	}

	public override void ALFEAOLLACP()
	{
		foreach (KeyValuePair<EEDMAIKFGPE, APDDHANMPEF> item in MFLGKHJPBGN)
		{
			APDDHANMPEF value = item.Value;
			if (value.BDGFOHHAONG == EEDMAIKFGPE.Attack)
			{
				value.DFHBHLEEKLC = float.MinValue;
			}
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		base.ODMOPHHJKIN(PHLIBECGKMO);
		if (((NGACBFIGMKB != 0f && Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK > NGACBFIGMKB) || KFNJFGGPNCE.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die) && KFNJFGGPNCE.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Dash)
		{
			EGADOOBAOPG();
		}
	}

	public void FKAKPNKCKJO(APDDHANMPEF PAICNDDONKG, MIDCHPOCOAJ IEELGIJIDAL = null)
	{
		if (NGACBFIGMKB == 0f)
		{
			NICAAEKOAJN nICAAEKOAJN = HFDJAMHIMAA<NICAAEKOAJN>();
			if (nICAAEKOAJN == null || !nICAAEKOAJN.AJKKOGIDBFC)
			{
				if ((HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.Skill_forbid) ?? 0f) > 0f)
				{
					LoggerHelper.Info("技能因禁用而释放失败");
				}
				else
				{
					if (PAICNDDONKG == null)
					{
						return;
					}
					if (EPDAFFJOOPF() && PAICNDDONKG.BDGFOHHAONG == EEDMAIKFGPE.Attack)
					{
						LoggerHelper.Info("普攻因禁用而释放失败");
						return;
					}
					Animator animator = HFDJAMHIMAA<HPKFHINNGDB>()?.JODIKCJCEIP;
					if (animator == null || animator.runtimeAnimatorController == null)
					{
						return;
					}
					AnimationClip animationClip = null;
					AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
					foreach (AnimationClip animationClip2 in animationClips)
					{
						if (animationClip2.name == PAICNDDONKG.LDGPGDOLLCJ())
						{
							animationClip = animationClip2;
							break;
						}
					}
					if (!(animationClip != null))
					{
						return;
					}
					AIDOIOPOLOD aIDOIOPOLOD = PAICNDDONKG.FAMPFDMHIFL();
					uint num = 0u;
					float num2 = 0f;
					if ((aIDOIOPOLOD?.PLNHIIHPGPD ?? 0) == 1)
					{
						num = CCIBFPNNJGO.HDAMPFCBLDP();
						foreach (uint item in aIDOIOPOLOD.PLDNADKNAIA)
						{
							KACFPMJMCIL dataById = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(item);
							if (dataById != null && dataById.FNFLKLCEFGA != 0.0 && dataById.FNFLKLCEFGA > (double)num2)
							{
								num2 = (float)dataById.FNFLKLCEFGA;
							}
						}
						IDLONEHHLDM = num;
					}
					NGACBFIGMKB = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + animationClip.length;
					if (num != 0 && num2 > 0f)
					{
						NGACBFIGMKB = Math.Max(NGACBFIGMKB, Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + num2 + 0.2f);
					}
					List<uint> list = new List<uint>();
					List<uint> list2 = new List<uint>();
					foreach (KeyValuePair<Type, KNENPGBDCJE> item2 in AGFOOEIJDHF.DEOEEOELGGA())
					{
						KNENPGBDCJE value = item2.Value;
						if (value is HPHNBPBDAKM)
						{
							((HPHNBPBDAKM)value).LGIBIAHONFE(PAICNDDONKG.CMIJCFHPPEM, list, list2);
						}
					}
					RepeatedField<uint> repeatedField = aIDOIOPOLOD.PLDNADKNAIA;
					KACFPMJMCIL kACFPMJMCIL = PAICNDDONKG.DFHBJFMABCE();
					OFDDBOLHJPB fJOHFBDLKDH = new OFDDBOLHJPB
					{
						FOGGPDJOKBP = (MIDCHPOCOAJ)AGFOOEIJDHF,
						KKGEHCPMFDC = IEELGIJIDAL,
						GDCJCGOHAHK = (uint)kACFPMJMCIL.BJHIGAPDGBP,
						BJADPACOOND = list2,
						LPLLFOCGIBE = CJAFAHLOKHE(PAICNDDONKG.BDGFOHHAONG),
						MBJFHPPMFHA = true,
						BBDOHCJJNOP = num
					};
					Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(fJOHFBDLKDH);
					for (int j = 1; j < repeatedField.Count; j++)
					{
						OFDDBOLHJPB fJOHFBDLKDH2 = new OFDDBOLHJPB
						{
							FOGGPDJOKBP = (MIDCHPOCOAJ)AGFOOEIJDHF,
							KKGEHCPMFDC = Singleton<CCIBFPNNJGO>.Instance.DDDIEPGEELJ(KFNJFGGPNCE, repeatedField[j]),
							GDCJCGOHAHK = repeatedField[j],
							BJADPACOOND = list2,
							LPLLFOCGIBE = new HashSet<LDFCDLCBJGF>
							{
								(PAICNDDONKG.BDGFOHHAONG != EEDMAIKFGPE.Attack) ? LDFCDLCBJGF.Skill : LDFCDLCBJGF.Attack,
								LDFCDLCBJGF.Active
							},
							MBJFHPPMFHA = true,
							BBDOHCJJNOP = num
						};
						Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(fJOHFBDLKDH2);
					}
					foreach (uint item3 in list)
					{
						OFDDBOLHJPB fJOHFBDLKDH3 = new OFDDBOLHJPB
						{
							FOGGPDJOKBP = (MIDCHPOCOAJ)AGFOOEIJDHF,
							KKGEHCPMFDC = Singleton<CCIBFPNNJGO>.Instance.DDDIEPGEELJ(KFNJFGGPNCE, item3),
							GDCJCGOHAHK = item3,
							BJADPACOOND = list2,
							LPLLFOCGIBE = new HashSet<LDFCDLCBJGF>
							{
								(PAICNDDONKG.BDGFOHHAONG != EEDMAIKFGPE.Attack) ? LDFCDLCBJGF.Skill : LDFCDLCBJGF.Attack,
								LDFCDLCBJGF.Active
							},
							MBJFHPPMFHA = true,
							BBDOHCJJNOP = num
						};
						Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(fJOHFBDLKDH3);
					}
					LoggerHelper.Info($"{IIHMKDNGOAA.name} - {PAICNDDONKG.CMIJCFHPPEM}技能释放 目标{IEELGIJIDAL.IIHMKDNGOAA.name} anim持续{animationClip.length} 引导{num2}");
					if (KFNJFGGPNCE.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.StartDash)
					{
						IGGPAILHDAB(ACKOOLJKGCD.OnStartSkill, PAICNDDONKG);
					}
					PAICNDDONKG.DFHBHLEEKLC = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
					Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnGunSkillCastStart, AGFOOEIJDHF, PAICNDDONKG);
				}
				return;
			}
		}
		LoggerHelper.Info("已有技能在释放");
	}

	public APDDHANMPEF KOOOJJNOIMJ(EEDMAIKFGPE GIANBBJADPH)
	{
		if (MFLGKHJPBGN.ContainsKey(GIANBBJADPH))
		{
			return MFLGKHJPBGN.get_Item(GIANBBJADPH);
		}
		return null;
	}

	public void FCODPFAGICJ()
	{
		NGACBFIGMKB = 0f;
		KAFDBHLPPGI();
	}

	private HashSet<LDFCDLCBJGF> CJAFAHLOKHE(EEDMAIKFGPE BDGFOHHAONG)
	{
		HashSet<LDFCDLCBJGF> hashSet = new HashSet<LDFCDLCBJGF> { LDFCDLCBJGF.Active };
		switch (BDGFOHHAONG)
		{
		case EEDMAIKFGPE.Attack:
			hashSet.Add(LDFCDLCBJGF.Attack);
			break;
		case EEDMAIKFGPE.Skill_1:
			hashSet.Add(LDFCDLCBJGF.Skill);
			hashSet.Add(LDFCDLCBJGF.Skill_1);
			break;
		case EEDMAIKFGPE.Skill_2:
			hashSet.Add(LDFCDLCBJGF.Skill);
			hashSet.Add(LDFCDLCBJGF.Skill_2);
			break;
		}
		return hashSet;
	}

	public void FGKABIJDGJI()
	{
		MFLGKHJPBGN.Clear();
		NGACBFIGMKB = 0f;
		IDLONEHHLDM = 0u;
	}

	public void KLGLDCMIGNL(uint CMIJCFHPPEM, EEDMAIKFGPE BDGFOHHAONG)
	{
		if (CMIJCFHPPEM != 0)
		{
			APDDHANMPEF value = new APDDHANMPEF
			{
				CMIJCFHPPEM = CMIJCFHPPEM,
				DFHBHLEEKLC = 0f,
				BDGFOHHAONG = BDGFOHHAONG,
				AGFOOEIJDHF = (MIDCHPOCOAJ)AGFOOEIJDHF,
				EIKBPCDDPBM = this
			};
			MFLGKHJPBGN.Add(BDGFOHHAONG, value);
			IGGPAILHDAB(ACKOOLJKGCD.OnSkillAdd);
		}
	}
}
