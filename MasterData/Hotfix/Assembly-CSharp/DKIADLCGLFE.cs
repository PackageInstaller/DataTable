using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class DKIADLCGLFE : FMABEJIKOKB, DAOMBDEIFKC, HAPEOMFIIPA, GEPNBLDKMLJ
{
	private readonly Dictionary<int, CBIIGOGMDED> CEGECBNNKDK = new Dictionary<int, CBIIGOGMDED>();

	private readonly KFHKLGCNNLF NEEBPPIPBBP;

	private readonly BDMBBEEBBJP DNCPDCJEAIG;

	private List<int> EBAKDKMOJOD = new List<int>();

	private ALBICHKPEMC LENIENJBKKJ => DNCPDCJEAIG.EDOGJFBNOGG;

	public NAAGPBHAIKK FHDAGNCLMFK(uint BOEJKPDMCBH)
	{
		return NEEBPPIPBBP.JOKJKBCBJAG(BOEJKPDMCBH);
	}

	public bool AFFJFIKMNJI(int EOIAINIEBGG)
	{
		if (NDHFFNMGFFL(EOIAINIEBGG, out var MBAFEMAKGLC))
		{
			MBAFEMAKGLC?.FANBMNGPLKC();
			return true;
		}
		return false;
	}

	public float LLBHNAACICM(uint CMIJCFHPPEM)
	{
		return NLEMNGLDOCE(CMIJCFHPPEM).GBOHLPCGNHA;
	}

	private void ONIOCHBDGJL(CBIIGOGMDED MBAFEMAKGLC)
	{
		EBAKDKMOJOD.Add(MBAFEMAKGLC.PLGCKIBKJHK);
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		foreach (KeyValuePair<int, CBIIGOGMDED> item in CEGECBNNKDK)
		{
			CBIIGOGMDED value = item.Value;
			if (value.GKJGOAPAIOC == EHNJPJKLDBN.Playing)
			{
				value.DEOLKPJOOIJ();
			}
		}
	}

	public DKIADLCGLFE(BDMBBEEBBJP OCHMPGDOKHO)
		: base(OCHMPGDOKHO)
	{
		DNCPDCJEAIG = OCHMPGDOKHO;
		NEEBPPIPBBP = new KFHKLGCNNLF(DNCPDCJEAIG);
		DNCPDCJEAIG.JOHAFKBDFPB.FEFCMDCNIAL(9, NEEBPPIPBBP);
	}

	private void ABCAMINBMKG()
	{
		LENIENJBKKJ.HMLECCJMMJN();
		foreach (NAAGPBHAIKK value in NEEBPPIPBBP.OJHOAKPDAHK.Values)
		{
			foreach (KeyValuePair<uint, uint> item in value.ILIBOAFOOKD)
			{
				LENIENJBKKJ.INAFBJKNNGD(item.Key, item.Value);
			}
		}
	}

	public async void LAAEGJNIHHH(uint CMIJCFHPPEM, BDMBBEEBBJP IEELGIJIDAL, List<OKFDNLAHEJO> JPNKHDOIHPA = null)
	{
		await CKABOMNFOLJ.JANNMPJFNPP(GIHKAGKCKEL, IEELGIJIDAL);
		NIBLELJNBMD aPPPNBFMJHG = PLPFJHHHODC.OHLNEHAFAEH(DNCPDCJEAIG, IEELGIJIDAL, CMIJCFHPPEM);
		if (LAAEGJNIHHH(aPPPNBFMJHG, JPNKHDOIHPA))
		{
			GIHKAGKCKEL.LJLGPNJMHOH.LPPAJJGAGKC(32u, KEPKGPJDHAP.FromPerform);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(2000060u, null);
		}
	}

	public override void Destroy()
	{
		foreach (KeyValuePair<int, CBIIGOGMDED> item in CEGECBNNKDK)
		{
			item.Value.NALMLFBHNBK();
		}
		CEGECBNNKDK.Clear();
	}

	private bool NIJLGGLAHCI(uint CMIJCFHPPEM)
	{
		return NEEBPPIPBBP.OJHOAKPDAHK.ContainsKey(CMIJCFHPPEM);
	}

	private CBIIGOGMDED NLEMNGLDOCE(uint CMIJCFHPPEM)
	{
		if (NIJLGGLAHCI(CMIJCFHPPEM))
		{
			CBIIGOGMDED cBIIGOGMDED = DMAIBPDOCDD.DABDNJPPGPF.NLEMNGLDOCE(NEEBPPIPBBP.JOKJKBCBJAG(CMIJCFHPPEM));
			CEGECBNNKDK.Add(cBIIGOGMDED.PLGCKIBKJHK, cBIIGOGMDED);
			return cBIIGOGMDED;
		}
		ICGIBJMKKJL.JDBICMFCDPD("[DzSkill]{0}不存在对应的技能id{1}", GIHKAGKCKEL, CMIJCFHPPEM);
		return null;
	}

	public override void Init()
	{
		ABCAMINBMKG();
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	private bool NDHFFNMGFFL(int PLGCKIBKJHK, out CBIIGOGMDED MBAFEMAKGLC)
	{
		MBAFEMAKGLC = null;
		if (CEGECBNNKDK.TryGetValue(PLGCKIBKJHK, out var value) && PLGCKIBKJHK == value.PLGCKIBKJHK && value.GKJGOAPAIOC != EHNJPJKLDBN.Recycle)
		{
			MBAFEMAKGLC = value;
			return true;
		}
		return false;
	}

	public bool KKNCELNHENH(int EOIAINIEBGG)
	{
		if (NDHFFNMGFFL(EOIAINIEBGG, out var MBAFEMAKGLC))
		{
			MBAFEMAKGLC?.EKELMLFAEFL();
			return true;
		}
		return false;
	}

	public bool GAAOABOKAPM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(2000060u, null);
		return true;
	}

	public void FOILFIGDNKA(uint OKGKBFHAJIE, uint JGLKDGCIIFO)
	{
		if (DNCPDCJEAIG.EOOGFICNNAN == CCPAMCMKACC.Character)
		{
			NEEBPPIPBBP.BFGDLCJNHGK(DNCPDCJEAIG);
			ABCAMINBMKG();
		}
	}

	public uint BJDANCMPFBH()
	{
		return NEEBPPIPBBP.FMKNCMIFGEG(DNCPDCJEAIG);
	}

	public bool OPPBJMELAHF(int EOIAINIEBGG)
	{
		if (NDHFFNMGFFL(EOIAINIEBGG, out var MBAFEMAKGLC))
		{
			MBAFEMAKGLC?.DEOLKPJOOIJ();
			return true;
		}
		return false;
	}

	public bool LAAEGJNIHHH(NIBLELJNBMD APPPNBFMJHG, List<OKFDNLAHEJO> JPNKHDOIHPA = null)
	{
		CBIIGOGMDED cBIIGOGMDED = NLEMNGLDOCE(APPPNBFMJHG.BOEJKPDMCBH);
		if (cBIIGOGMDED == null)
		{
			return false;
		}
		APPPNBFMJHG.AOGFJJLNIOD = cBIIGOGMDED.PLGCKIBKJHK;
		if (cBIIGOGMDED.GKJGOAPAIOC == EHNJPJKLDBN.Ready)
		{
			try
			{
				return cBIIGOGMDED.PADJHECFOCO(APPPNBFMJHG, JPNKHDOIHPA, ONIOCHBDGJL);
			}
			catch (Exception aJHOHMNKFJH)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DzSkill]技能释放报错{0}", aJHOHMNKFJH);
				return false;
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC("[DzSkill]技能还未准备好{0}", APPPNBFMJHG.BOEJKPDMCBH);
		return false;
	}

	public NAAGPBHAIKK FGIFBGMKINL()
	{
		return NEEBPPIPBBP.JOKJKBCBJAG(NEEBPPIPBBP.AOPJBDOMKPA(DNCPDCJEAIG));
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		foreach (KeyValuePair<int, CBIIGOGMDED> item in CEGECBNNKDK)
		{
			CBIIGOGMDED value = item.Value;
			if (value.GKJGOAPAIOC == EHNJPJKLDBN.Playing)
			{
				value.BFAONBCJNCE(PHLIBECGKMO);
			}
		}
		for (int num = EBAKDKMOJOD.Count - 1; num >= 0; num--)
		{
			CEGECBNNKDK.Remove(EBAKDKMOJOD.get_Item(num));
			EBAKDKMOJOD.RemoveAt(num);
		}
	}
}
