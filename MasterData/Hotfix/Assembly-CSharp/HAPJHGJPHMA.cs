using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class HAPJHGJPHMA : global::FKNEGCCBBKM<HAPJHGJPHMA>
{
	private Dictionary<uint, HIKBIPGBMCJ> EHBEPDIFOPH = new Dictionary<uint, HIKBIPGBMCJ>(5);

	private Dictionary<uint, List<uint>> IAEHLDCEKEA = new Dictionary<uint, List<uint>>();

	private List<uint> BMLBHCFCHBN = new List<uint>();

	private List<HIKBIPGBMCJ> ECGIAOCILLA = new List<HIKBIPGBMCJ>(5);

	public List<HIKBIPGBMCJ> PNFIFMJGEMJ()
	{
		List<HIKBIPGBMCJ> list = new List<HIKBIPGBMCJ>();
		foreach (KeyValuePair<uint, HIKBIPGBMCJ> item in EHBEPDIFOPH)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public HIKBIPGBMCJ IOOEPIHMDFP(uint DKBAHJHEPDI, string KABMNOLANPI)
	{
		if (EHBEPDIFOPH.ContainsKey(DKBAHJHEPDI))
		{
			JPEAOPCAEDK.MLMGJKIELBH($"[RichMan]创建角色失败, 角色已存在, id:{DKBAHJHEPDI} name:{KABMNOLANPI}");
			return EHBEPDIFOPH.get_Item(DKBAHJHEPDI);
		}
		HIKBIPGBMCJ hIKBIPGBMCJ = new HIKBIPGBMCJ(DKBAHJHEPDI, KABMNOLANPI, Singleton<JPEAOPCAEDK>.Instance.KHGHIINIPLL.transform);
		EHBEPDIFOPH.Add(DKBAHJHEPDI, hIKBIPGBMCJ);
		Vector3 lLKOLAIIBDB = new Vector3(38f, 30f, 0f);
		hIKBIPGBMCJ.LDDAGPILMGO(lLKOLAIIBDB);
		return hIKBIPGBMCJ;
	}

	public HIKBIPGBMCJ PLLACMJHICP()
	{
		return PJOPLFMLOPC(0u);
	}

	public HIKBIPGBMCJ PJOPLFMLOPC(uint DKBAHJHEPDI)
	{
		if (!EHBEPDIFOPH.TryGetValue(DKBAHJHEPDI, out var value))
		{
			return null;
		}
		return value;
	}

	public void FFJJFPHHKED(bool BLCGFJCPEGH = true)
	{
		ECGIAOCILLA.Clear();
		EHBEPDIFOPH.LNJEJBKEGJC(ECGIAOCILLA);
		foreach (HIKBIPGBMCJ item in ECGIAOCILLA)
		{
			JNIKCEBGAHE(item, BLCGFJCPEGH);
		}
		ECGIAOCILLA.Clear();
	}

	public void MPHEOAJBPKB(uint ADGAEJOCILH, Action JJKNCOLEFOO = null)
	{
		for (int i = 0; i < Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.Count; i++)
		{
			if (Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(i).HEOOJPLCFJB)
			{
				continue;
			}
			for (int j = i + 1; j < Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.Count; j++)
			{
				if (!Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(j).HEOOJPLCFJB && Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(i).GCIBEMFJJKI == Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(j).GCIBEMFJJKI && !IAEHLDCEKEA.ContainsKey(Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(i).GCIBEMFJJKI))
				{
					IAEHLDCEKEA.Add(Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(i).GCIBEMFJJKI, new List<uint>
					{
						Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(i).HCCEKGHIDPL,
						Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(j).HCCEKGHIDPL
					});
				}
			}
		}
		if (ADGAEJOCILH == 0 && IAEHLDCEKEA.Count > 0)
		{
			foreach (KeyValuePair<uint, List<uint>> item in IAEHLDCEKEA)
			{
				if (item.Value.Count == 2)
				{
					HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC(item.Value.get_Item(0));
					HIKBIPGBMCJ hIKBIPGBMCJ2 = PJOPLFMLOPC(item.Value.get_Item(1));
					if (hIKBIPGBMCJ != null && hIKBIPGBMCJ2 != null)
					{
						hIKBIPGBMCJ.KMBNOFIDIHP(-1);
						hIKBIPGBMCJ2.KMBNOFIDIHP(1, JJKNCOLEFOO);
						return;
					}
				}
			}
		}
		else if (IAEHLDCEKEA.ContainsKey(ADGAEJOCILH))
		{
			List<uint> list = IAEHLDCEKEA.get_Item(ADGAEJOCILH);
			if (list.Count == 2)
			{
				HIKBIPGBMCJ hIKBIPGBMCJ3 = PJOPLFMLOPC(list.get_Item(0));
				HIKBIPGBMCJ hIKBIPGBMCJ4 = PJOPLFMLOPC(list.get_Item(1));
				if (hIKBIPGBMCJ3 != null && hIKBIPGBMCJ4 != null)
				{
					hIKBIPGBMCJ3.KMBNOFIDIHP(-1);
					hIKBIPGBMCJ4.KMBNOFIDIHP(1, JJKNCOLEFOO);
					return;
				}
			}
		}
		JJKNCOLEFOO?.Invoke();
	}

	public HIKBIPGBMCJ KJNGJNPHEMI(uint DKBAHJHEPDI, uint ADGAEJOCILH, uint LEPIKPKDFOB)
	{
		string text = "";
		if (DKBAHJHEPDI == 0)
		{
			text = BPEABJHNNOE.NPEBKAIHMNJ();
		}
		else
		{
			LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(DKBAHJHEPDI);
			if (dataById == null)
			{
				JPEAOPCAEDK.MLMGJKIELBH($"没有找到gun_spine对应id={DKBAHJHEPDI}的数据");
				return null;
			}
			text = dataById.ENLMGGLOEFO;
		}
		HIKBIPGBMCJ hIKBIPGBMCJ = IOOEPIHMDFP(DKBAHJHEPDI, text);
		hIKBIPGBMCJ.NMJBENFMHEF(Math.Max(0.1f, (float)Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.OBAFGIFHONA));
		if (DKBAHJHEPDI == 0 && LEPIKPKDFOB != 0)
		{
			Singleton<KMLMIFNHHKP>.Instance.FONKDPBJGFO(DKBFNEIIAOE: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnDiceNumUpdate, null, null);
			hIKBIPGBMCJ.BEPDNMEENHG(LEPIKPKDFOB);
		}
		else
		{
			hIKBIPGBMCJ.BEPDNMEENHG(ADGAEJOCILH);
		}
		return hIKBIPGBMCJ;
	}

	protected override void MHEEICBDOEE()
	{
		foreach (KeyValuePair<uint, HIKBIPGBMCJ> item in EHBEPDIFOPH)
		{
			item.Value.BGEOHDGJPOC(BLCGFJCPEGH: false);
		}
		EHBEPDIFOPH.Clear();
		EHBEPDIFOPH = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveExitGrid, HFEFAPHPDEF);
	}

	public void LNHFJOLMMGG()
	{
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (!item.HEOOJPLCFJB)
			{
				KJNGJNPHEMI(item.HCCEKGHIDPL, item.GCIBEMFJJKI, item.BNMIMODLHDJ?.GCIBEMFJJKI ?? 0);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorCreateComplete, null, null);
	}

	protected override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveExitGrid, HFEFAPHPDEF);
	}

	public void GGEEOPKHDJI(uint MDLHFMFOMDH, uint ADGAEJOCILH)
	{
		BMLBHCFCHBN.Clear();
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (item.HCCEKGHIDPL != MDLHFMFOMDH && item.GCIBEMFJJKI == ADGAEJOCILH && !item.HEOOJPLCFJB)
			{
				BMLBHCFCHBN.Add(item.HCCEKGHIDPL);
			}
		}
		if (BMLBHCFCHBN.Count <= 0)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, MDLHFMFOMDH, KNEIEALBCIK.LECPLDOLIBO.Pass);
		foreach (uint item2 in BMLBHCFCHBN)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, item2, KNEIEALBCIK.LECPLDOLIBO.Passed);
			PJOPLFMLOPC(item2)?.DGGKOILCEBJ(0.5f);
		}
	}

	private void HFEFAPHPDEF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = (HIKBIPGBMCJ)DKMPBDOFJNA.PGLIFEADPLM;
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 0 && hIKBIPGBMCJ != null && IAEHLDCEKEA.ContainsKey(num) && IAEHLDCEKEA.get_Item(num).Contains(hIKBIPGBMCJ.IHCHOJFOAAJ))
		{
			foreach (uint item in IAEHLDCEKEA.get_Item(num))
			{
				PJOPLFMLOPC(item)?.KMBNOFIDIHP(0);
			}
			IAEHLDCEKEA.Remove(num);
		}
		if (BMLBHCFCHBN.Count <= 0)
		{
			return;
		}
		foreach (uint item2 in BMLBHCFCHBN)
		{
			PJOPLFMLOPC(item2)?.DGGKOILCEBJ(1f);
		}
		BMLBHCFCHBN.Clear();
	}

	public HIKBIPGBMCJ MCGOKAAOOGO(uint HBHJPAJAFIH)
	{
		foreach (KeyValuePair<uint, HIKBIPGBMCJ> item in EHBEPDIFOPH)
		{
			EKKKHKMDFCI eKKKHKMDFCI = item.Value.OCGEABOCHDJ;
			if (eKKKHKMDFCI != null && eKKKHKMDFCI.BJHIGAPDGBP == HBHJPAJAFIH)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void JNIKCEBGAHE(HIKBIPGBMCJ HLENOEFFOKD, bool BLCGFJCPEGH = true)
	{
		EHBEPDIFOPH.Remove(HLENOEFFOKD.IHCHOJFOAAJ);
		HLENOEFFOKD.BGEOHDGJPOC(BLCGFJCPEGH);
	}

	public void JNIKCEBGAHE(uint IHCHOJFOAAJ)
	{
		if (EHBEPDIFOPH.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			JNIKCEBGAHE(value);
		}
	}
}
