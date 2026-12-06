using System.Collections.Generic;
using CommonFrameWork;
using LobbyMinigame.PlatformJump;
using UnityEngine;

public class FLBKGAJOIPH : Singleton<FLBKGAJOIPH>
{
	public enum GHJODFCEAMH
	{
		immunity = 1,
		attack,
		sensation,
		dispel,
		magnet,
		trap,
		random
	}

	private Dictionary<int, FLDAPMKMGAD> KNJLNKPKGAB = new Dictionary<int, FLDAPMKMGAD>();

	private Dictionary<string, FLDAPMKMGAD> IKHPPNJGONP = new Dictionary<string, FLDAPMKMGAD>();

	private List<string> PFIAMJLJOFM = new List<string>();

	public Dictionary<string, FLDAPMKMGAD> AKFMJCKCLIM => IKHPPNJGONP;

	public bool GBBEGEEJPOA(string EBNPONDAACC)
	{
		return IKHPPNJGONP.ContainsKey(EBNPONDAACC);
	}

	public void LKOLLIOIEBI()
	{
		foreach (KeyValuePair<string, FLDAPMKMGAD> item in IKHPPNJGONP)
		{
			FLDAPMKMGAD value = item.Value;
			value.Update(Time.deltaTime);
			if (value.COICNIOPOCG())
			{
				PFIAMJLJOFM.Add(item.Key);
			}
		}
		foreach (string item2 in PFIAMJLJOFM)
		{
			if (IKHPPNJGONP.ContainsKey(item2))
			{
				IKHPPNJGONP.get_Item(item2).BPHECINOEEH();
				IKHPPNJGONP.Remove(item2);
			}
		}
		PFIAMJLJOFM.Clear();
		int num = 0;
		foreach (KeyValuePair<string, FLDAPMKMGAD> item3 in IKHPPNJGONP)
		{
			int num2 = item3.Value.MCECGOJNAPA;
			num |= 1 << num2;
		}
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.HEHEHDDODAP(IKHPPNJGONP, num);
	}

	public void COLOLCODGED()
	{
		foreach (KeyValuePair<string, FLDAPMKMGAD> item in IKHPPNJGONP)
		{
			item.Value.BPHECINOEEH();
		}
		IKHPPNJGONP.Clear();
	}

	public FLDAPMKMGAD JLDFADONOKJ(string EBNPONDAACC)
	{
		if (!GBBEGEEJPOA(EBNPONDAACC))
		{
			return null;
		}
		return IKHPPNJGONP.get_Item(EBNPONDAACC);
	}

	public void MGENFCLAJHM(LobbyPlatformJumpItemData OIAPNLFMIFI, LobbyPlatformJumpPlayerController IEELGIJIDAL)
	{
		int buffId = OIAPNLFMIFI.buffId;
		if (!KNJLNKPKGAB.ContainsKey(buffId))
		{
			switch (buffId)
			{
			case 1:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new PNENOOOKGBK(OIAPNLFMIFI));
				break;
			case 2:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new MCAEHEFDFOD(OIAPNLFMIFI));
				break;
			case 3:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new NBPCIIEFLDH(OIAPNLFMIFI));
				break;
			case 4:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new KOFHDCMCGBM(OIAPNLFMIFI));
				break;
			case 5:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new CGIMPEOKNKO(OIAPNLFMIFI));
				break;
			case 6:
				KNJLNKPKGAB.set_Item(buffId, (FLDAPMKMGAD)new OOBOEGLFAPN(OIAPNLFMIFI));
				break;
			}
		}
		if (!KNJLNKPKGAB.ContainsKey(buffId))
		{
			return;
		}
		FLDAPMKMGAD fLDAPMKMGAD = KNJLNKPKGAB.get_Item(buffId);
		IKHPPNJGONP.set_Item(fLDAPMKMGAD.MOLMKCBPIAH, fLDAPMKMGAD);
		fLDAPMKMGAD.KHHAIAPMDAF(IEELGIJIDAL);
		int num = 0;
		foreach (KeyValuePair<string, FLDAPMKMGAD> item in IKHPPNJGONP)
		{
			buffId = item.Value.MCECGOJNAPA;
			num |= 1 << buffId;
		}
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.HEHEHDDODAP(IKHPPNJGONP, num);
	}
}
