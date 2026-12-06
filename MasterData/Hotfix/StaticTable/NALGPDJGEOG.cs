using System;
using System.Collections.Generic;
using System.Reflection;
using GF2.Data;
using Google.Protobuf.Reflection;

public static class NALGPDJGEOG
{
	private static DevelopProperty[] DNIKBECIBIL;

	private static DevelopProperty[] LBAGEIPEOPE;

	private const string HEOIJLADMFM = "Percent";

	private const string MMBCBBLBJCF = "develop_property_";

	public const string ENONLBNOKOF = "Max";

	private static Dictionary<PJMGLJMCBAL, Type> HHADDFEIONI;

	private static Dictionary<CEHLJPFLKEE, Type> KGFHNCOCNCC;

	private static Dictionary<string, DevelopProperty> JNKICLMEHJL;

	private static Dictionary<DevelopProperty, string> LFHJMLFGMGE;

	private static Dictionary<DevelopProperty, DevelopProperty> KKIIDJDPBIC;

	private static Dictionary<DevelopProperty, DevelopProperty> KHHADLEFGKP;

	private static Dictionary<string, DevelopProperty> CAJPPCBCJCI;

	private static Dictionary<DevelopProperty, string> JOJFMGBBPKH;

	private static Dictionary<string, PFFAKNLBFMI> GIIMKKAAAKH;

	private static Dictionary<DevelopProperty, string> LFAIAEDNHOF;

	private static DevelopProperty[] PHFPHHPMLMC;

	private static DevelopProperty[] LLGEAIHBILN;

	private static readonly int[] BFONDLHPIIP;

	private static bool OCDLPBCDEOM;

	public static DevelopProperty[] OPFBNANPLAJ
	{
		get
		{
			if (DNIKBECIBIL == null)
			{
				OFBJPGFMJCN();
			}
			return DNIKBECIBIL;
		}
	}

	public static IReadOnlyList<DevelopProperty> PEKIFAEDCJA => PHFPHHPMLMC;

	public static string MCKNADGBMFK(this DevelopProperty EFKLPICPEEE)
	{
		if (!LFAIAEDNHOF.TryGetValue(EFKLPICPEEE, out var value))
		{
			return EFKLPICPEEE.ToString();
		}
		return value;
	}

	public static bool HBAABMLKOPM(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.AOETeammateCenterGrid) != 0;
	}

	public static void JOGOBIJDBDF(DevelopProperty PDEEOEDOEGA, string CKDEHPPKOEB)
	{
		LFAIAEDNHOF.set_Item(PDEEOEDOEGA, CKDEHPPKOEB);
	}

	public static bool GABGIFCILBG(this DevelopProperty EFKLPICPEEE)
	{
		if (EFKLPICPEEE >= DevelopProperty.GuardPow)
		{
			return EFKLPICPEEE <= DevelopProperty.SuppressShieldArmor1;
		}
		return false;
	}

	public static bool NMEHPIPMAIK(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.AOEEnemyCenterGrid) != 0;
	}

	public static Type FLIKIMLLHLO(CEHLJPFLKEE PAPJDGEPNMB)
	{
		if (KGFHNCOCNCC.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool IMGLOMBBKPB(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.AOEEnemy) != 0;
	}

	public static void NPDMGKJOMDO()
	{
		if (!OCDLPBCDEOM)
		{
			OCDLPBCDEOM = true;
			OFBJPGFMJCN();
		}
	}

	public static Type JNHNCOGFDFJ(PJMGLJMCBAL PAPJDGEPNMB)
	{
		if (HHADDFEIONI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool LPDKENDEJAO(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.CoverMagicField) != 0;
	}

	public static bool JCDANKGLFGO(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.SelfOutofRange) != 0;
	}

	public static DevelopProperty FGGNFGFHFCG(this string EFKLPICPEEE)
	{
		if (JNKICLMEHJL.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		if (CAJPPCBCJCI.TryGetValue(EFKLPICPEEE, out var value2))
		{
			return value2;
		}
		return DevelopProperty.None;
	}

	public static bool FOAONKGEGFK(this string JPFGAJLCEOK, out DevelopProperty EFKLPICPEEE)
	{
		if (string.IsNullOrEmpty(JPFGAJLCEOK))
		{
			EFKLPICPEEE = DevelopProperty.None;
			return false;
		}
		if (JNKICLMEHJL.TryGetValue(JPFGAJLCEOK, out EFKLPICPEEE))
		{
			return true;
		}
		if (CAJPPCBCJCI.TryGetValue(JPFGAJLCEOK, out EFKLPICPEEE))
		{
			return true;
		}
		EFKLPICPEEE = DevelopProperty.None;
		return false;
	}

	public static DevelopProperty KNNEDIMFAJN(this int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE > 0 && JFDBEBMJNEE < LLGEAIHBILN.Length)
		{
			return LLGEAIHBILN[JFDBEBMJNEE];
		}
		return DevelopProperty.None;
	}

	private static void OFBJPGFMJCN()
	{
		Type typeFromHandle = typeof(DevelopProperty);
		for (int i = 0; i < BFONDLHPIIP.Length; i++)
		{
			BFONDLHPIIP[i] = -1;
		}
		int num = 1;
		string[] names = Enum.GetNames(typeFromHandle);
		List<DevelopProperty> list = global::CBJBMMNFNCJ<List<DevelopProperty>>.BPNNBLKPKGL();
		list.Capacity = Math.Max(names.Length, list.Capacity);
		foreach (string text in names)
		{
			if (!Enum.TryParse<DevelopProperty>(text, out var result) || !result.ODMCIJPMCAJ())
			{
				continue;
			}
			OriginalNameAttribute originalNameAttribute = (OriginalNameAttribute)typeFromHandle.GetMember(text)[0].GetCustomAttribute(typeof(OriginalNameAttribute));
			if (originalNameAttribute != null)
			{
				string text2 = originalNameAttribute.Name.Replace("develop_property_", "");
				if (!CAJPPCBCJCI.ContainsKey(text2))
				{
					CAJPPCBCJCI.Add(text2, result);
				}
				if (!JOJFMGBBPKH.ContainsKey(result))
				{
					JOJFMGBBPKH.Add(result, text2);
				}
			}
			list.Add(result);
			if (!JNKICLMEHJL.ContainsKey(text))
			{
				JNKICLMEHJL.Add(text, result);
			}
			if (!LFHJMLFGMGE.ContainsKey(result))
			{
				LFHJMLFGMGE.Add(result, text);
			}
			if (!result.KOBBIDEODMJ() && !result.GABGIFCILBG())
			{
				BFONDLHPIIP[(int)result] = num;
				num++;
			}
			if (result > DevelopProperty.End && result < DevelopProperty.AllEnd)
			{
				if (Enum.TryParse<DevelopProperty>("Max" + text, out var result2) && !KKIIDJDPBIC.ContainsKey(result))
				{
					KKIIDJDPBIC.Add(result, result2);
				}
				if (Enum.TryParse<DevelopProperty>("Start" + text, out var result3) && !KHHADLEFGKP.ContainsKey(result))
				{
					KHHADLEFGKP.Add(result, result3);
				}
			}
		}
		typeFromHandle = typeof(PFFAKNLBFMI);
		string[] names2 = Enum.GetNames(typeFromHandle);
		foreach (string text3 in names2)
		{
			if (Enum.TryParse<PFFAKNLBFMI>(text3, out var result4) && !GIIMKKAAAKH.ContainsKey(text3))
			{
				GIIMKKAAAKH.Add(text3, result4);
			}
		}
		List<DevelopProperty> list2 = global::CBJBMMNFNCJ<List<DevelopProperty>>.BPNNBLKPKGL();
		list2.Clear();
		list2.Add(DevelopProperty.None);
		for (int l = 1; l < BFONDLHPIIP.Length; l++)
		{
			int num2 = BFONDLHPIIP[l];
			if (num2 >= 1)
			{
				list2.Add((DevelopProperty)l);
				if (list2.Count != num2 + 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("DevelopProperty Initialize failed, don't match");
				}
			}
		}
		LLGEAIHBILN = list2.ToArray();
		list2.RemoveAt(0);
		PHFPHHPMLMC = list2.ToArray();
		DNIKBECIBIL = list.ToArray();
		JNIOMFNJBID.EJCOJJOOHFG(list2);
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	public static bool LGFDPAOGCJG(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.CoverInAOE) != 0;
	}

	private static void MBDPEJOIMOA(PropertyInfo DOIGCMCAHHE, BOMJLJFMICM POMNGENAMOM)
	{
		if (Convert.ToInt64(DOIGCMCAHHE.GetValue(POMNGENAMOM, null)) == 0L)
		{
			throw new Exception("参数" + DOIGCMCAHHE.Name + "不能为0！");
		}
	}

	public static int FOCKKMGANLH(this DevelopProperty EFKLPICPEEE)
	{
		int num = BFONDLHPIIP[(int)EFKLPICPEEE];
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	static NALGPDJGEOG()
	{
		HHADDFEIONI = new Dictionary<PJMGLJMCBAL, Type>();
		KGFHNCOCNCC = new Dictionary<CEHLJPFLKEE, Type>();
		JNKICLMEHJL = new Dictionary<string, DevelopProperty>();
		LFHJMLFGMGE = new Dictionary<DevelopProperty, string>();
		KKIIDJDPBIC = new Dictionary<DevelopProperty, DevelopProperty>();
		KHHADLEFGKP = new Dictionary<DevelopProperty, DevelopProperty>();
		CAJPPCBCJCI = new Dictionary<string, DevelopProperty>();
		JOJFMGBBPKH = new Dictionary<DevelopProperty, string>();
		GIIMKKAAAKH = new Dictionary<string, PFFAKNLBFMI>();
		LFAIAEDNHOF = new Dictionary<DevelopProperty, string>();
		BFONDLHPIIP = new int[1001];
		HHADDFEIONI.Add(PJMGLJMCBAL.Hurt, typeof(FONOIPNMBCA));
		HHADDFEIONI.Add(PJMGLJMCBAL.Suppress, typeof(AEFDNGDEHLH));
		HHADDFEIONI.Add(PJMGLJMCBAL.Heal, typeof(PLMPNNKLCAJ));
		HHADDFEIONI.Add(PJMGLJMCBAL.WillRecover, typeof(LAICBNPNIJG));
		HHADDFEIONI.Add(PJMGLJMCBAL.Buff, typeof(AIHCEBGNFBA));
		HHADDFEIONI.Add(PJMGLJMCBAL.BuffDispel, typeof(GCBNCPCJGMP));
		HHADDFEIONI.Add(PJMGLJMCBAL.Potential, typeof(HIBKLNGGABF));
		HHADDFEIONI.Add(PJMGLJMCBAL.CdUsage, typeof(FDCFHMODGIA));
		HHADDFEIONI.Add(PJMGLJMCBAL.Movement, typeof(EMIHOGEMPHD));
		HHADDFEIONI.Add(PJMGLJMCBAL.Summon, typeof(FOFEAMNDHNO));
		HHADDFEIONI.Add(PJMGLJMCBAL.SunmmonRemove, typeof(ODEIDOCMCHC));
		HHADDFEIONI.Add(PJMGLJMCBAL.MagicField, typeof(IDPJJMLMJPO));
		HHADDFEIONI.Add(PJMGLJMCBAL.SelfTransmit, typeof(NDCBOPJBCDP));
		HHADDFEIONI.Add(PJMGLJMCBAL.MassTransmit, typeof(IDBJLPEMAIH));
		HHADDFEIONI.Add(PJMGLJMCBAL.Charge, typeof(AIPLDKPAMHN));
		HHADDFEIONI.Add(PJMGLJMCBAL.SummonCover, typeof(IKOLPMBCINA));
		HHADDFEIONI.Add(PJMGLJMCBAL.ExAction, typeof(PECJFCLPNBP));
		HHADDFEIONI.Add(PJMGLJMCBAL.BuffTransmit, typeof(DOOBNCGLGPD));
		HHADDFEIONI.Add(PJMGLJMCBAL.RandomBuff, typeof(KDIJCPBBHPB));
		HHADDFEIONI.Add(PJMGLJMCBAL.MagicFieldClear, typeof(PDOIOEKIPLI));
		HHADDFEIONI.Add(PJMGLJMCBAL.RemoveBuffShield, typeof(ANBHFGGHNAK));
		HHADDFEIONI.Add(PJMGLJMCBAL.Mirage, typeof(JCKDCPAHKCH));
		HHADDFEIONI.Add(PJMGLJMCBAL.TriggerVar2Buff, typeof(PCPEPCJBHNK));
		HHADDFEIONI.Add(PJMGLJMCBAL.GetGroupBuff, typeof(DAGLMGBFNMC));
		HHADDFEIONI.Add(PJMGLJMCBAL.PartCastSkill, typeof(FFACNANPELG));
		HHADDFEIONI.Add(PJMGLJMCBAL.Roll, typeof(FOIMMABNMMC));
		HHADDFEIONI.Add(PJMGLJMCBAL.BuffNewLifetime, typeof(PLPJIBMFCBP));
		HHADDFEIONI.Add(PJMGLJMCBAL.BuffOnceMore, typeof(MGBNNCELDBG));
		HHADDFEIONI.Add(PJMGLJMCBAL.NormalAttack, typeof(BDMJNABHKMO));
		HHADDFEIONI.Add(PJMGLJMCBAL.CoverHpRestore, typeof(EJFDJPBPKLL));
		HHADDFEIONI.Add(PJMGLJMCBAL.PropModify, typeof(DMEOPEMLHMK));
		HHADDFEIONI.Add(PJMGLJMCBAL.Feature, typeof(CHIHOKLAMCJ));
		HHADDFEIONI.Add(PJMGLJMCBAL.Forbidden, typeof(FHCDFJLIBBP));
		HHADDFEIONI.Add(PJMGLJMCBAL.ImmunityHurt, typeof(PBPJMBBPAPM));
		HHADDFEIONI.Add(PJMGLJMCBAL.ImmunityBuff, typeof(HAFHLDCAIKB));
		HHADDFEIONI.Add(PJMGLJMCBAL.Shield, typeof(LADGMBJNGJN));
		HHADDFEIONI.Add(PJMGLJMCBAL.Aura, typeof(HLHELEMFOAA));
		HHADDFEIONI.Add(PJMGLJMCBAL.StageChange, typeof(DDILOEMKOPL));
		HHADDFEIONI.Add(PJMGLJMCBAL.EntityChange, typeof(JEOLPEFGMKN));
		HHADDFEIONI.Add(PJMGLJMCBAL.RangeChange, typeof(DNNFNDKFNKN));
		HHADDFEIONI.Add(PJMGLJMCBAL.CoverMutate, typeof(FIJMDCFEPCF));
		HHADDFEIONI.Add(PJMGLJMCBAL.WeakElementTag, typeof(PJFGEFNDEIA));
		HHADDFEIONI.Add(PJMGLJMCBAL.WeakWeaponTag, typeof(LIHNLAFBBBC));
		HHADDFEIONI.Add(PJMGLJMCBAL.MagicFieldAura, typeof(MEDFHPKCJMD));
		HHADDFEIONI.Add(PJMGLJMCBAL.ChangeElement, typeof(JIOPAIKNLAI));
		HHADDFEIONI.Add(PJMGLJMCBAL.PotentialAdditionalCost, typeof(APPJPDLDDGP));
		HHADDFEIONI.Add(PJMGLJMCBAL.PropModifyOnce, typeof(PKNPJIMHGDC));
		HHADDFEIONI.Add(PJMGLJMCBAL.Interaction, typeof(IHDEBMKLEPF));
		HHADDFEIONI.Add(PJMGLJMCBAL.Rotate, typeof(JEJFDBGEPFP));
		HHADDFEIONI.Add(PJMGLJMCBAL.ImmunityMagicField, typeof(EFJDOPPPMJO));
		HHADDFEIONI.Add(PJMGLJMCBAL.MaxHurt, typeof(GKIOKAPKJAD));
		HHADDFEIONI.Add(PJMGLJMCBAL.TransmitWithTarget, typeof(HJJNILKKJLJ));
		HHADDFEIONI.Add(PJMGLJMCBAL.NewImmunityHurt, typeof(MLENBKJFICL));
		HHADDFEIONI.Add(PJMGLJMCBAL.ImmunitySuppress, typeof(NEHPKDJLELE));
		HHADDFEIONI.Add(PJMGLJMCBAL.BatchResult, typeof(LIFFJBHMKBK));
		HHADDFEIONI.Add(PJMGLJMCBAL.DivideDamage, typeof(KKGBDLIDHNC));
		HHADDFEIONI.Add(PJMGLJMCBAL.DynamicAttrLimitation, typeof(JIIFCMNCMGF));
		HHADDFEIONI.Add(PJMGLJMCBAL.ModifyAbilityCastCount, typeof(HJMCKHENJGM));
		HHADDFEIONI.Add(PJMGLJMCBAL.DamageDeflection, typeof(DFFLMLHIGMN));
		HHADDFEIONI.Add(PJMGLJMCBAL.NumberStorage, typeof(IAHPCBANNGB));
		HHADDFEIONI.Add(PJMGLJMCBAL.DeductProperty, typeof(MLBAFMGFKOP));
		HHADDFEIONI.Add(PJMGLJMCBAL.SpreadDamage, typeof(CNNIFFDPLOP));
		HHADDFEIONI.Add(PJMGLJMCBAL.SpreadHeal, typeof(BCCCJOBHJAE));
		HHADDFEIONI.Add(PJMGLJMCBAL.NegativeDefenseDamage, typeof(BMHBCCEFNOA));
		HHADDFEIONI.Add(PJMGLJMCBAL.RangeCheckEntityCount, typeof(CBOEACBNENL));
		HHADDFEIONI.Add(PJMGLJMCBAL.ProtectAroundCover, typeof(BFPAFJIKANG));
		HHADDFEIONI.Add(PJMGLJMCBAL.SpecifyUseOnlySkills, typeof(CIPCGCNHLHF));
		HHADDFEIONI.Add(PJMGLJMCBAL.HandleTargetBuffResult, typeof(IAIJNCPCEOE));
		HHADDFEIONI.Add(PJMGLJMCBAL.InsteadOfBuffDispel, typeof(HLCNGOEDPIL));
		HHADDFEIONI.Add(PJMGLJMCBAL.ApplyBuffReplace, typeof(EKFJFFIKBPK));
		HHADDFEIONI.Add(PJMGLJMCBAL.RelativeDamageAttributes, typeof(ILDPFOKLJJO));
		HHADDFEIONI.Add(PJMGLJMCBAL.RelativeDamageImmunity, typeof(OFCBJOCBGCB));
		HHADDFEIONI.Add(PJMGLJMCBAL.EnergyAdjustment, typeof(FDBBHPHIPLN));
		HHADDFEIONI.Add(PJMGLJMCBAL.DummyCastSkill, typeof(EDGGLFEJMBM));
		HHADDFEIONI.Add(PJMGLJMCBAL.AdditiveBuffLifetime, typeof(PIAOBCMJDFL));
		HHADDFEIONI.Add(PJMGLJMCBAL.RandomWeakness, typeof(KLJIMPAOKLF));
		HHADDFEIONI.Add(PJMGLJMCBAL.RestrainOrDmgChange, typeof(DDDNFEMODBF));
		HHADDFEIONI.Add(PJMGLJMCBAL.DisplacementChange, typeof(JKEPDHJMGKE));
		HHADDFEIONI.Add(PJMGLJMCBAL.KillTarget, typeof(HCJBDCOCNMO));
		HHADDFEIONI.Add(PJMGLJMCBAL.OnImmunityNegativeMagicField, typeof(POEBMPFPLLB));
		HHADDFEIONI.Add(PJMGLJMCBAL.RewindForSingleObject, typeof(KOHPCKKDJLN));
		HHADDFEIONI.Add(PJMGLJMCBAL.AddDymAttr, typeof(MFOCMCAJKKE));
		HHADDFEIONI.Add(PJMGLJMCBAL.Betray, typeof(ONIMDBCAOLI));
		HHADDFEIONI.Add(PJMGLJMCBAL.TeleportOther, typeof(KBIFHFAKGBE));
		HHADDFEIONI.Add(PJMGLJMCBAL.EnergyBounce, typeof(NCIMLOLOHGC));
		HHADDFEIONI.Add(PJMGLJMCBAL.PreDamagePropModify, typeof(JPFFMJCOJHO));
		HHADDFEIONI.Add(PJMGLJMCBAL.ObjTypeSign, typeof(PJOOKAMHHPE));
		HHADDFEIONI.Add(PJMGLJMCBAL.AddTag, typeof(GGMGDNEHGHH));
		HHADDFEIONI.Add(PJMGLJMCBAL.DispelTag, typeof(IFOIEJLGMGA));
		HHADDFEIONI.Add(PJMGLJMCBAL.SupportSkillRangeExtension, typeof(HDIAHDHDEAE));
		HHADDFEIONI.Add(PJMGLJMCBAL.Aboard, typeof(KCBGKGAINJM));
		HHADDFEIONI.Add(PJMGLJMCBAL.AttributeInvalidate, typeof(BMFGOGHJDPL));
		HHADDFEIONI.Add(PJMGLJMCBAL.ModifyWeaponTag, typeof(EEICGIMKPJI));
		HHADDFEIONI.Add(PJMGLJMCBAL.RefreshBuffFormula, typeof(IJJBKMFNIPL));
		HHADDFEIONI.Add(PJMGLJMCBAL.SpecialRecovery, typeof(KHIJBNLIAAL));
		HHADDFEIONI.Add(PJMGLJMCBAL.DelaySuppressRecover, typeof(JBNKMOMENJD));
		HHADDFEIONI.Add(PJMGLJMCBAL.SpecialEnergyRecover, typeof(JPFKPDOGPBC));
		HHADDFEIONI.Add(PJMGLJMCBAL.AddEnemyBattleType, typeof(JOIBEOKDHBC));
		HHADDFEIONI.Add(PJMGLJMCBAL.StayStageCell, typeof(KFHECLBJDFD));
		HHADDFEIONI.Add(PJMGLJMCBAL.Salvo, typeof(IEEPJCKMJIE));
		HHADDFEIONI.Add(PJMGLJMCBAL.BuffPropertyImprove, typeof(EMLCLLOHEPF));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OwnerRoundStart, typeof(BNKBMLHCFKI));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OwnerRoundEnd, typeof(DEKHKJBPKJG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AnyStageRoundStart, typeof(PLEMMPGGDLL));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AnyStageRoundEnd, typeof(EDGIBCADEEE));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BuffSelfBorn, typeof(LPGJODBDPLG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BuffSelfDead, typeof(FEOMHNNMICI));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.MoveStart, typeof(HDLFNGLPHPM));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.MoveEnd, typeof(DHNLGEGOIMJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.PropChange, typeof(FIAKFCJLLCG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AfterPlayerStandy, typeof(OANEEOOIAON));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.RoleBorn, typeof(HNKMDDCIICJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.RoleActionDone, typeof(AKKKLADCGGP));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.RoundEndStayState, typeof(ILLHKDCPGLE));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.EachBuffBirth, typeof(GJOMKCDEHHP));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.EachBuffDead, typeof(NOKLFOJLFGA));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AbilityUseBefore, typeof(IAHHBJIKOKL));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AbilityUseAfter, typeof(ALDJMBKGKOP));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.CoverDestruction, typeof(PCPIAFCLGEO));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleSuppress, typeof(CCMKMFDIDAL));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.RoleDeadBefore, typeof(BJJNBDMAPEA));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.RoleDeadAfter, typeof(FEPBGHONADD));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.HpSegmentConsumed, typeof(NKPNGMLBKNI));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleHurt, typeof(JCHFCPNMFOK));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AbilityUseAfterOnce, typeof(OKDAANBNHGC));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BuffDispel, typeof(NJFOLNJLMFJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleWillHurt, typeof(AAJKBIKLIKC));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleHeal, typeof(JPBACKILLCG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleWillHeal, typeof(AAACIKOABNG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AbilityUseBeforeOnce, typeof(GNECKMABFIO));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.AbilityUseBeforeOnceNew, typeof(PEAHNNNNMHH));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnEnterBattleState, typeof(OFNPJIEBDKC));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleRoundOver, typeof(BNGNDMLPBAO));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnElementRestraint, typeof(OAMICBNLMEK));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.EachBuffDeadAfter, typeof(ABDHAPNNNON));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.PartDestructBefore, typeof(PEEMIKBHBMK));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.PartDestructAfter, typeof(IAHKNCHDPDJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.WillHurtBefore, typeof(CPFPIBMFJPA));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnTranslateApply, typeof(JALJDPMNOOE));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnTranslateSucceed, typeof(AHHCPKLIDON));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnBuffTransmit, typeof(ILAMHHGJLCK));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.HurtBefore, typeof(EOCNFEBJHKF));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnWeaponElementRestraint, typeof(FLLPHJONCKO));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BuffAddBefore, typeof(HOEAHMMJPOL));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnTranslateDistance, typeof(KEHFDJGJKHC));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnDeadlyHurt, typeof(KBIODIMJCEC));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnRoleHurtImmunity, typeof(FKPOLNFMOHP));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnShieldDestroy, typeof(BDMJOJDOFIB));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnReAction, typeof(LJMMGOJPAPN));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BeforeRoleRoundOver, typeof(PHMIJCBAMCE));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BeforeRoleStay, typeof(JMHCLODIGII));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.BeforeRoleRoundOverState, typeof(AFDCAEONJPA));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnMagicFieldClear, typeof(JICHDDGDLPN));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.PropChangeOverflow, typeof(BHMCPJPDMKP));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.ProcessSpecifyBuff, typeof(PLLLEGPMKCI));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnTranslateCollision, typeof(DMHCKGPGMDG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.HealBefore, typeof(JPBACKILLCG));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.EntityBornEventAfter, typeof(HNKMDDCIICJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnMagicFieldCover, typeof(EMIACFMKPOJ));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.CompleteBuffDispel, typeof(ANMNMKHEGEH));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.OnMagicFieldCreated, typeof(HNNJHJLAJGA));
		KGFHNCOCNCC.Add(CEHLJPFLKEE.HurtBeforeBefore, typeof(LPHLLEJOEDH));
	}

	public static bool EFPLBPNHJGG(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.ShapeGridsWithoutOccupy) != 0;
	}

	public static bool KOBBIDEODMJ(this DevelopProperty EFKLPICPEEE)
	{
		DHBOADAMEPN dataById = LKPKEOCIFAI.JOAPJHAPEFF.GetDataById((long)EFKLPICPEEE);
		if (dataById == null)
		{
			return true;
		}
		return !dataById.EPDAAMPCFFF;
	}

	public static DevelopProperty HLGMFMIOKEB(this DevelopProperty EFKLPICPEEE)
	{
		if (LFHJMLFGMGE.TryGetValue(EFKLPICPEEE, out var value) && value.DMILCPDEDKK("Max"))
		{
			string key = value.Replace("Max", "");
			if (JNKICLMEHJL.TryGetValue(key, out var value2))
			{
				return value2;
			}
		}
		return DevelopProperty.None;
	}

	private static void DPKCMNNAIHN(BOMJLJFMICM BJNGHCLFJAL)
	{
	}

	public static string HOLCJGMMEEL(this DevelopProperty EFKLPICPEEE)
	{
		if (LFHJMLFGMGE.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static void JKPFFMJHGPH(PropertyInfo DOIGCMCAHHE, BOMJLJFMICM BJNGHCLFJAL)
	{
		ACGJOAONLBN customAttribute = DOIGCMCAHHE.GetCustomAttribute<ACGJOAONLBN>();
		if (customAttribute != null && DOIGCMCAHHE.CanRead && (customAttribute.EAMDFCIPDLC & EAMDFCIPDLC.ValueCannotBeZero) != EAMDFCIPDLC.None)
		{
			MBDPEJOIMOA(DOIGCMCAHHE, BJNGHCLFJAL);
		}
	}

	public static DevelopProperty EOAAEMDGJDP(this DevelopProperty EFKLPICPEEE)
	{
		if (KKIIDJDPBIC.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		return DevelopProperty.None;
	}

	public static bool AJLIMIOCPGD(this BOMJLJFMICM[] GMOODOBNCEI, PJMGLJMCBAL DPGPDCIMDHA)
	{
		for (int i = 0; i < GMOODOBNCEI.Length; i++)
		{
			if (GMOODOBNCEI[i].NLCEOGLCJCH == DPGPDCIMDHA)
			{
				return true;
			}
		}
		return false;
	}

	public static PFFAKNLBFMI AENKFOPPAGP(this string EFKLPICPEEE)
	{
		if (GIIMKKAAAKH.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		return PFFAKNLBFMI.Dynamic_None;
	}

	public static DevelopProperty FCEMKNNKLKL(this DevelopProperty EFKLPICPEEE)
	{
		if (KHHADLEFGKP.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		return DevelopProperty.None;
	}

	public static CDOCGMCGJEP BIGKCEADFJC(string[] FCMKJABEDAA, DKKCLPNLJGG FJPEDDJOIPP)
	{
		CEHLJPFLKEE cEHLJPFLKEE = FCMKJABEDAA[0].CDDOOMEOCPC<CEHLJPFLKEE>();
		Type type = FLIKIMLLHLO(cEHLJPFLKEE);
		if (type != null)
		{
			CDOCGMCGJEP cDOCGMCGJEP = (CDOCGMCGJEP)Activator.CreateInstance(type);
			cDOCGMCGJEP.MHNDHHHNDFB(FCMKJABEDAA, FJPEDDJOIPP);
			return cDOCGMCGJEP;
		}
		LIFNLDBAHLB lIFNLDBAHLB = new LIFNLDBAHLB(cEHLJPFLKEE);
		lIFNLDBAHLB.MHNDHHHNDFB(FCMKJABEDAA, FJPEDDJOIPP);
		return lIFNLDBAHLB;
	}

	public static bool ODMCIJPMCAJ(this DevelopProperty EFKLPICPEEE)
	{
		if (EFKLPICPEEE != DevelopProperty.None && EFKLPICPEEE != DevelopProperty.End)
		{
			return EFKLPICPEEE != DevelopProperty.AllEnd;
		}
		return false;
	}

	public static BOMJLJFMICM OMMNPNLBGMC(PJMGLJMCBAL PAPJDGEPNMB, string[] FCMKJABEDAA, int BELBFACBIAH = 1000)
	{
		Type type = JNHNCOGFDFJ(PAPJDGEPNMB);
		if (type != null)
		{
			BOMJLJFMICM bOMJLJFMICM = (BOMJLJFMICM)Activator.CreateInstance(type);
			try
			{
				bOMJLJFMICM.MHNDHHHNDFB(FCMKJABEDAA, BELBFACBIAH);
				return bOMJLJFMICM;
			}
			catch (Exception arg)
			{
				throw new Exception($"{arg}【{FCMKJABEDAA} ----- result参数或程序解析错误，该类型为：{PAPJDGEPNMB}】");
			}
		}
		return null;
	}

	public static bool AJLIMIOCPGD<T>(this BOMJLJFMICM[] GMOODOBNCEI, out T CHLOOJCBMLD) where T : BOMJLJFMICM
	{
		for (int i = 0; i < GMOODOBNCEI.Length; i++)
		{
			if (GMOODOBNCEI[i].GetType() == typeof(T))
			{
				CHLOOJCBMLD = GMOODOBNCEI[i].HBGDDDDEKAJ<T>();
				return true;
			}
		}
		CHLOOJCBMLD = default;
		return false;
	}

	public static string OCIGKCMKFJN(this DevelopProperty EFKLPICPEEE)
	{
		if (JOJFMGBBPKH.TryGetValue(EFKLPICPEEE, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static bool LBDFNPGMHDP(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.AOETeammate) != 0;
	}

	public static bool GLHKCKDKLBA(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.ChoosedTarget) != 0;
	}

	public static bool KIHOKGOCNKK(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.SelfInRange) != 0;
	}

	public static void GCOIBHGFMOC()
	{
		if (OCDLPBCDEOM)
		{
			OCDLPBCDEOM = false;
			CAJPPCBCJCI.Clear();
			JOJFMGBBPKH.Clear();
			JNKICLMEHJL.Clear();
			LFHJMLFGMGE.Clear();
			KKIIDJDPBIC.Clear();
			KHHADLEFGKP.Clear();
			GIIMKKAAAKH.Clear();
		}
	}

	public static bool CHNHMJAEIFP(this MBNEAAPCKOE PAPJDGEPNMB)
	{
		return (PAPJDGEPNMB & MBNEAAPCKOE.CoverInThrough) != 0;
	}
}
