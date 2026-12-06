using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using MiniGames.TpsShoot;
using UnityEngine;

public class MGNGELDIAPD : DIDHDFKLOEP
{
	public class FDNBMIPBPGF
	{
		public float DFHBHLEEKLC = float.MinValue;

		public uint CMIJCFHPPEM;

		public OLCNDMMCEFB NDPOONIEMHK;

		public int HFJDIJMJKPO;

		public bool JEJANLOMNAH;

		public FDNBMIPBPGF(uint CMIJCFHPPEM, int JFDBEBMJNEE)
		{
			this.CMIJCFHPPEM = CMIJCFHPPEM;
			HFJDIJMJKPO = JFDBEBMJNEE;
			NDPOONIEMHK = LKPKEOCIFAI.GBIGCOAJBGH.GetDataById(CMIJCFHPPEM);
		}
	}

	public FDNBMIPBPGF GJFMJHMNBMH;

	public List<FDNBMIPBPGF> MFLGKHJPBGN = new List<FDNBMIPBPGF>();

	public FDNBMIPBPGF FHIDNLFIBEJ()
	{
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		for (uint num = 0u; num < MFLGKHJPBGN.Count; num++)
		{
			FDNBMIPBPGF fDNBMIPBPGF = MFLGKHJPBGN.get_Item((int)num);
			if (fDNBMIPBPGF.NDPOONIEMHK.DJDIEELCCBG + (double)fDNBMIPBPGF.DFHBHLEEKLC <= (double)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(num);
			}
		}
		if (IGPFNNLGMIN.GLKMFILFADO.Count > 0)
		{
			uint index = IGPFNNLGMIN.GLKMFILFADO.get_Item(Random.Range(0, IGPFNNLGMIN.GLKMFILFADO.Count));
			return MFLGKHJPBGN.get_Item((int)index);
		}
		return null;
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnDie)
		{
			GJFMJHMNBMH = null;
		}
	}

	public void FKAKPNKCKJO(FDNBMIPBPGF PAICNDDONKG)
	{
		GJFMJHMNBMH = PAICNDDONKG;
		PAICNDDONKG.JEJANLOMNAH = false;
		OOGADIEIEOC("boss开始放技能" + PAICNDDONKG.CMIJCFHPPEM);
		GJFMJHMNBMH.DFHBHLEEKLC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		foreach (uint item in GJFMJHMNBMH.NDPOONIEMHK.PLDNADKNAIA)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LIMIAENPJNA(AGFOOEIJDHF, item);
		}
		AGFOOEIJDHF.IGGPAILHDAB(DEDEPKJMNDP.OnSkillStart, PAICNDDONKG.HFJDIJMJKPO);
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnBossSkill, null, GJFMJHMNBMH);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GJFMJHMNBMH != null)
		{
			double num = GJFMJHMNBMH.NDPOONIEMHK.BEEMCABLIIG;
			if (num == 0.0)
			{
				num = 3.0;
			}
			if (!GJFMJHMNBMH.JEJANLOMNAH && (double)GJFMJHMNBMH.DFHBHLEEKLC + num <= (double)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime)
			{
				GJFMJHMNBMH.JEJANLOMNAH = true;
				OOGADIEIEOC("boss结束放技能中" + GJFMJHMNBMH.CMIJCFHPPEM);
				AGFOOEIJDHF.IGGPAILHDAB(DEDEPKJMNDP.OnSkillEnding);
			}
			if ((double)GJFMJHMNBMH.DFHBHLEEKLC + num + GJFMJHMNBMH.NDPOONIEMHK.GINCOJIAGKC <= (double)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime)
			{
				OOGADIEIEOC("boss结束放技能" + GJFMJHMNBMH.CMIJCFHPPEM);
				GJFMJHMNBMH = null;
				AGFOOEIJDHF.IGGPAILHDAB(DEDEPKJMNDP.OnSkillEnd);
			}
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public override void FAGHHFMMNLH()
	{
		RepeatedField<uint> repeatedField = MHOMGIADNBB.PAICNDDONKG;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			MFLGKHJPBGN.Add(new FDNBMIPBPGF(repeatedField[i], i + 1));
		}
	}
}
