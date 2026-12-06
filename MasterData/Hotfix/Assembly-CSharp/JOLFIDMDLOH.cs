using System.Collections.Generic;
using CommonFrameWork;
using MiniGames.TpsShoot;

public class JOLFIDMDLOH : DIDHDFKLOEP, NIAAFHGOMDK
{
	public class IGDOBLIBPND
	{
		public JOLFIDMDLOH AGFOOEIJDHF;

		public uint JDIOPLGDMBD;

		public JJOLILAMJBD NDPOONIEMHK;

		public float BKAHDCCPEHL;

		public float OHAAPFJNKMC;

		public float LALMPFPIOHJ;

		public void BHJJHABHLIL()
		{
			foreach (int item in NDPOONIEMHK.PLDNADKNAIA)
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LIMIAENPJNA(AGFOOEIJDHF.AGFOOEIJDHF, (uint)item);
			}
		}

		public void LKOLLIOIEBI()
		{
			if ((long)NDPOONIEMHK.MGECHKNIMJO == 3 && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime >= LALMPFPIOHJ + float.Parse(NDPOONIEMHK.FKDELIJPIEH))
			{
				LALMPFPIOHJ += float.Parse(NDPOONIEMHK.FKDELIJPIEH);
				BHJJHABHLIL();
			}
		}

		public IGDOBLIBPND(uint IHCHOJFOAAJ)
		{
			JDIOPLGDMBD = IHCHOJFOAAJ;
			NDPOONIEMHK = LKPKEOCIFAI.KHAOCPHNHGG.GetDataById(JDIOPLGDMBD);
		}
	}

	private Dictionary<uint, IGDOBLIBPND> BCIFOJOMEGP = new Dictionary<uint, IGDOBLIBPND>();

	public override void FAGHHFMMNLH()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/>> (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE7*/;
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnShieldBreak)
		{
			foreach (KeyValuePair<uint, IGDOBLIBPND> item in BCIFOJOMEGP)
			{
				if ((long)item.Value.NDPOONIEMHK.MGECHKNIMJO == 1)
				{
					item.Value.BHJJHABHLIL();
				}
			}
		}
		if (ILCDDLDDHCM != DEDEPKJMNDP.OnFoibleHit)
		{
			return;
		}
		foreach (KeyValuePair<uint, IGDOBLIBPND> item2 in BCIFOJOMEGP)
		{
			if ((long)item2.Value.NDPOONIEMHK.MGECHKNIMJO == 2)
			{
				item2.Value.BHJJHABHLIL();
			}
		}
	}

	public void IMJDPLAPONH(Dictionary<uint, float> EEKIPHJHNOP)
	{
		foreach (IGDOBLIBPND value in BCIFOJOMEGP.Values)
		{
			foreach (KeyValuePair<int, int> item in value.NDPOONIEMHK.BEMKALNIKBP)
			{
				EEKIPHJHNOP.get_Item((uint)item.Key) += item.Value;
			}
		}
	}

	public override void PPDFDNHBAIB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/>> (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE7*/;
	}

	public override void HEDCNIKFCDC()
	{
		uint num = MHOMGIADNBB.MFKCLFLNIFI;
		if (num == 0)
		{
			return;
		}
		foreach (uint item in LKPKEOCIFAI.GBIGCOAJBGH.GetDataById(num).OOBNPDNAHPA)
		{
			MGENFCLAJHM(item, 9999f);
		}
	}

	public void DAGLDBPNGFP(uint IHCHOJFOAAJ)
	{
		if (!BCIFOJOMEGP.ContainsKey(IHCHOJFOAAJ))
		{
			return;
		}
		foreach (int item in BCIFOJOMEGP.get_Item(IHCHOJFOAAJ).NDPOONIEMHK.AOILIMPLLND)
		{
			AEDFHHMOFEA<PJOKHBJKBIC>().BEFKIFECBIF((uint)item);
		}
		BCIFOJOMEGP.Remove(IHCHOJFOAAJ);
		IGGPAILHDAB(DEDEPKJMNDP.OnBuffChanged);
	}

	public void MGENFCLAJHM(uint IHCHOJFOAAJ, float LMPKNNDBFFF)
	{
		OOGADIEIEOC("实体添加buff" + IHCHOJFOAAJ + " " + LMPKNNDBFFF);
		if (BCIFOJOMEGP.ContainsKey(IHCHOJFOAAJ))
		{
			BCIFOJOMEGP.get_Item(IHCHOJFOAAJ).OHAAPFJNKMC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime + LMPKNNDBFFF;
		}
		else
		{
			BCIFOJOMEGP.Add(IHCHOJFOAAJ, new IGDOBLIBPND(IHCHOJFOAAJ)
			{
				AGFOOEIJDHF = this,
				BKAHDCCPEHL = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime,
				LALMPFPIOHJ = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime,
				OHAAPFJNKMC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime + LMPKNNDBFFF
			});
		}
		if (BCIFOJOMEGP.get_Item(IHCHOJFOAAJ).NDPOONIEMHK.MGECHKNIMJO == 4)
		{
			BCIFOJOMEGP.get_Item(IHCHOJFOAAJ).BHJJHABHLIL();
		}
		foreach (int item in BCIFOJOMEGP.get_Item(IHCHOJFOAAJ).NDPOONIEMHK.AOILIMPLLND)
		{
			AEDFHHMOFEA<PJOKHBJKBIC>().KPCBIGPMEIM((uint)item);
		}
		IGGPAILHDAB(DEDEPKJMNDP.OnBuffChanged);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		foreach (KeyValuePair<uint, IGDOBLIBPND> item in BCIFOJOMEGP)
		{
			if (item.Value.OHAAPFJNKMC <= MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(item.Key);
			}
		}
		foreach (uint item2 in IGPFNNLGMIN.GLKMFILFADO)
		{
			OOGADIEIEOC("实体buff过期" + item2);
			foreach (int item3 in BCIFOJOMEGP.get_Item(item2).NDPOONIEMHK.AOILIMPLLND)
			{
				AEDFHHMOFEA<PJOKHBJKBIC>().BEFKIFECBIF((uint)item3);
			}
			BCIFOJOMEGP.Remove(item2);
			IGGPAILHDAB(DEDEPKJMNDP.OnBuffChanged);
		}
		foreach (KeyValuePair<uint, IGDOBLIBPND> item4 in BCIFOJOMEGP)
		{
			item4.Value.LKOLLIOIEBI();
		}
	}
}
