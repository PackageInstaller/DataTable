using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class HFGMIJCBDME : PNIJFNJEHDI
{
	public uint INMLAMKHJGI;

	public Transform CDAJKAKDJLP;

	public INFPEFNEJMB JCOMFDOMCBJ
	{
		get
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
				{
					return Singleton<ELCLECKEIGP>.Instance.FFFKEHBDACI;
				}
				return Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				return Singleton<BNCAOIBMLMO>.Instance.JGDDGEHGAFD;
			}
			return null;
		}
	}

	public AOCNCHBALPK GOIMCNGCGPJ
	{
		get
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
				{
					return Singleton<ELCLECKEIGP>.Instance.JIKPDDCMFCP;
				}
				return Singleton<ELCLECKEIGP>.Instance.GOIMCNGCGPJ;
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				return Singleton<BNCAOIBMLMO>.Instance.AOAENLOMIHA;
			}
			return null;
		}
	}

	public List<KGMCKCGNLHH> KBCNPIGHKIF
	{
		get
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
				{
					return Singleton<ELCLECKEIGP>.Instance.DNMKIFPEHNP;
				}
				return Singleton<ELCLECKEIGP>.Instance.GGDBNCELPPI;
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				return Singleton<BNCAOIBMLMO>.Instance.KCMKCHNBNOJ;
			}
			return null;
		}
	}

	public override void HIMGLOBHPPI()
	{
		NECAMHMIGDB();
		MAOFFNNGEJF();
	}

	public List<KGMCKCGNLHH> BJEIKPKFIPD()
	{
		if (KBCNPIGHKIF == null)
		{
			return null;
		}
		if (KBCNPIGHKIF.Count > 0)
		{
			return KBCNPIGHKIF;
		}
		List<KGMCKCGNLHH> list = new List<KGMCKCGNLHH>();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
			{
				if (GOIMCNGCGPJ == null)
				{
					return null;
				}
				{
					foreach (KGMCKCGNLHH value in GOIMCNGCGPJ.NCMEIHFIDKA.Values)
					{
						if (value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed && value.JBEKNFMMCIM)
						{
							list.Add(value);
						}
					}
					return list;
				}
			}
			uint num = 0u;
			foreach (uint item in Singleton<ELCLECKEIGP>.Instance.KGNOAIGGEHO)
			{
				if (item > num)
				{
					num = item;
				}
			}
			if (num == 0 || JCOMFDOMCBJ == null)
			{
				return null;
			}
			if (!JCOMFDOMCBJ.PIONPJLJMGI.ContainsKey(num))
			{
				return null;
			}
			{
				foreach (KGMCKCGNLHH value2 in JCOMFDOMCBJ.PIONPJLJMGI.get_Item(num).NCMEIHFIDKA.Values)
				{
					if (value2.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed && value2.JBEKNFMMCIM)
					{
						list.Add(value2);
					}
				}
				return list;
			}
		}
		return null;
	}

	private void NECAMHMIGDB()
	{
		List<KGMCKCGNLHH> list = KBCNPIGHKIF;
		if (list == null)
		{
			return;
		}
		foreach (KGMCKCGNLHH item in list)
		{
			item?.LHKHOGACALG();
		}
	}

	private void MAOFFNNGEJF()
	{
		if (KBCNPIGHKIF == null)
		{
			return;
		}
		foreach (KGMCKCGNLHH item in KBCNPIGHKIF)
		{
			if (item.PMIMGMNDPCG != null)
			{
				item.PMIMGMNDPCG.Update();
			}
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		GameObject gameObject = new GameObject("[LobbyPartAvgRoot]");
		CDAJKAKDJLP = gameObject.transform;
		CDAJKAKDJLP.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
	}
}
