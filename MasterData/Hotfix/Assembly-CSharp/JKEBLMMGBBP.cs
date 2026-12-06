using System.Collections.Generic;
using CommonFrameWork;
using Minigame.PlatformJump;
using UnityEngine;

public class JKEBLMMGBBP : Singleton<JKEBLMMGBBP>
{
	public enum HABBLIJGFLB
	{
		immunity = 1,
		attack,
		sensation,
		dispel,
		magnet,
		trap,
		random
	}

	private Dictionary<int, DOFLDDFAMIH> KNJLNKPKGAB = new Dictionary<int, DOFLDDFAMIH>();

	private Dictionary<string, DOFLDDFAMIH> IKHPPNJGONP = new Dictionary<string, DOFLDDFAMIH>();

	private List<string> PFIAMJLJOFM = new List<string>();

	public Dictionary<string, DOFLDDFAMIH> AKFMJCKCLIM => IKHPPNJGONP;

	public DOFLDDFAMIH JLDFADONOKJ(string EBNPONDAACC)
	{
		if (!GBBEGEEJPOA(EBNPONDAACC))
		{
			return null;
		}
		return IKHPPNJGONP.get_Item(EBNPONDAACC);
	}

	public void LKOLLIOIEBI()
	{
		foreach (KeyValuePair<string, DOFLDDFAMIH> item in IKHPPNJGONP)
		{
			DOFLDDFAMIH value = item.Value;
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
		foreach (KeyValuePair<string, DOFLDDFAMIH> item3 in IKHPPNJGONP)
		{
			int num2 = item3.Value.MCECGOJNAPA;
			num |= 1 << num2;
		}
		MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.HEHEHDDODAP(IKHPPNJGONP, num);
	}

	public bool GBBEGEEJPOA(string EBNPONDAACC)
	{
		return IKHPPNJGONP.ContainsKey(EBNPONDAACC);
	}

	public void COLOLCODGED()
	{
		foreach (KeyValuePair<string, DOFLDDFAMIH> item in IKHPPNJGONP)
		{
			item.Value.BPHECINOEEH();
		}
		IKHPPNJGONP.Clear();
	}

	public void MGENFCLAJHM(PlatformJumpItemData OIAPNLFMIFI, PlatformJumpPlayerController IEELGIJIDAL)
	{
		int buffId = OIAPNLFMIFI.buffId;
		if (!KNJLNKPKGAB.ContainsKey(buffId))
		{
			switch (buffId)
			{
			case 1:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new BADKKIJEIMI(OIAPNLFMIFI));
				break;
			case 2:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new BJOIDMBNGKE(OIAPNLFMIFI));
				break;
			case 3:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new JGAPFFFKHEJ(OIAPNLFMIFI));
				break;
			case 4:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new PKJBAGOGKKC(OIAPNLFMIFI));
				break;
			case 5:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new BDIIBIJCAFH(OIAPNLFMIFI));
				break;
			case 6:
				KNJLNKPKGAB.set_Item(buffId, (DOFLDDFAMIH)new AHJFMNPBGAM(OIAPNLFMIFI));
				break;
			}
		}
		if (!KNJLNKPKGAB.ContainsKey(buffId))
		{
			return;
		}
		DOFLDDFAMIH dOFLDDFAMIH = KNJLNKPKGAB.get_Item(buffId);
		IKHPPNJGONP.set_Item(dOFLDDFAMIH.MOLMKCBPIAH, dOFLDDFAMIH);
		dOFLDDFAMIH.KHHAIAPMDAF(IEELGIJIDAL);
		int num = 0;
		foreach (KeyValuePair<string, DOFLDDFAMIH> item in IKHPPNJGONP)
		{
			buffId = item.Value.MCECGOJNAPA;
			num |= 1 << buffId;
		}
		MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.HEHEHDDODAP(IKHPPNJGONP, num);
	}
}
