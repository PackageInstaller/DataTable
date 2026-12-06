using System.Collections.Generic;
using CommonFrameWork;
using GF2.Battle;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class ODJKOBGEKIN : MHENBDMLMAE
{
	private NKHLABCOKNA GMCJPNICEKL;

	private DDKMEIPCKIA HCLLACJOLEF;

	private readonly List<MHBCEFDFAKJ> PDFJOIMPNLD = new List<MHBCEFDFAKJ>();

	private readonly List<MHBCEFDFAKJ> JJMLFLFGCHN = new List<MHBCEFDFAKJ>();

	private readonly List<MHBCEFDFAKJ> JENDLJIKDAG = new List<MHBCEFDFAKJ>();

	private IJEMFHANPMA NAEMNLDOIFC;

	private Dictionary<string, bool> DBMFIMHCPMK = new Dictionary<string, bool>();

	private List<string> ABECJHMNJDK = new List<string>();

	public bool CHBHOPHEGHL => NAEMNLDOIFC == IJEMFHANPMA.AllDone;

	private bool AAILDOENKPK(int DBCHCFJJJJO)
	{
		AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(DBCHCFJJJJO);
		if (aMOLJFDNBBA == null)
		{
			return false;
		}
		if (aMOLJFDNBBA.BKFCBAEFEAI != 0)
		{
			APCFNMEIDEM.EDNEPIAHFOO(aMOLJFDNBBA.LOKLNIFDLHI);
		}
		List<string> list = new List<string>();
		bool result = false;
		foreach (AMOLJFDNBBA.MAOGKMCLGNL item in aMOLJFDNBBA.CKDDHNBDPGN)
		{
			foreach (AMOLJFDNBBA.EPPNNPLCEAH item2 in item.GCIKAEAEKGE)
			{
				if (!string.IsNullOrEmpty(item2.OPGMMCKPDLJ))
				{
					result = true;
					list.Add(item2.OPGMMCKPDLJ);
				}
			}
		}
		Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<CJNHBNIKHAO>(list, GGECAGCMKDE);
		return result;
	}

	public void Clear()
	{
		NAEMNLDOIFC = IJEMFHANPMA.Start;
		PDFJOIMPNLD.Clear();
		JENDLJIKDAG.Clear();
		DBMFIMHCPMK.Clear();
	}

	private void MPDKINIGAGH(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError($"加载{GMCJPNICEKL.HNOBDDMAMNP.IHCHOJFOAAJ}对应的大招演出Timeline失败！请相关策划检查一下！");
		}
		NAEMNLDOIFC |= IJEMFHANPMA.SpeicalSkill;
	}

	private void OOJLDLOFJHM()
	{
		if (GMCJPNICEKL?.HNOBDDMAMNP != null && GMCJPNICEKL.HNOBDDMAMNP.AEGDNCGFHCD)
		{
			APCFNMEIDEM.FJJMIHIFIEA(GMCJPNICEKL.HNOBDDMAMNP.HJANMMINPGN);
		}
	}

	private void KAONIIJKCML()
	{
		if (IFONOONFFFM.DHJHGPKPPKI() || DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode) || DummyVFXMarker.JEKKLONAJKK)
		{
			NLOCADNMAPI();
			return;
		}
		bool flag = false;
		List<string> list = new List<string>();
		foreach (GCENHIFKCIF item in GMCJPNICEKL.JHGFEKCKHJJ.IHFKPLBOKOJ())
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.AddMagicField)
			{
				flag = true;
				uint num = item.CAFAFMICHCI.FDGBMNHFJAL;
				LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(num);
				if (dataById != null && !string.IsNullOrEmpty(dataById.FBIKMFNNANL))
				{
					list.Add(dataById.FBIKMFNNANL);
				}
			}
		}
		if (!flag)
		{
			NLOCADNMAPI();
		}
		else
		{
			Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<EFHAFGNGNDK>(list, NLOCADNMAPI);
		}
	}

	public void DHNKPLADNJB()
	{
		OOJLDLOFJHM();
		FMGNBILNDMM();
		KJJNPCBNFNB();
		MOLNLCEKFDO();
		KAONIIJKCML();
		DKFOMOFLIGH();
	}

	private void FMGNBILNDMM()
	{
		List<int> hLFONGBPJAN = new List<int>();
		int eHJDLFBMGFM = ((GMCJPNICEKL.HNOBDDMAMNP.IJIKJPIEEGG != BNHJPKNHGOC.VolleyFire) ? 1 : (GMCJPNICEKL.BJAKBBCDHGF?.Count ?? 0));
		Singleton<BPKKMBMFOFD>.Instance.MDCPOHNCABJ(GMCJPNICEKL.HNOBDDMAMNP, HCLLACJOLEF, NMADJKDAEGD, DBMFIMHCPMK, hLFONGBPJAN, GMCJPNICEKL.GADMABPMALH.KAGALAAMAIN(), eHJDLFBMGFM);
		bool flag = false;
		foreach (KeyValuePair<string, bool> item in DBMFIMHCPMK)
		{
			if (item.Value)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			NAEMNLDOIFC |= IJEMFHANPMA.Timeline;
			NAEMNLDOIFC |= IJEMFHANPMA.TimelineEffects;
		}
	}

	private void NMADJKDAEGD(string LPDEJPJJGNE, GameObject LLJMDMEOLKJ)
	{
		if (IFONOONFFFM.DHJHGPKPPKI() || DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode) || DummyVFXMarker.JEKKLONAJKK)
		{
			NAEMNLDOIFC |= IJEMFHANPMA.TimelineEffects;
			NAEMNLDOIFC |= IJEMFHANPMA.Timeline;
		}
		else
		{
			if (!(LLJMDMEOLKJ != null))
			{
				return;
			}
			SkillTimelineBehaviour component = LLJMDMEOLKJ.GetComponent<SkillTimelineBehaviour>();
			TimelineAsset timelineAsset = (TimelineAsset)component.gameObject.GetComponent<PlayableDirector>().playableAsset;
			if (timelineAsset == null)
			{
				Debug.LogError(component.gameObject.name + "节点上的PlayableDirector组件的Playable为空！请相关策划检查一下！");
			}
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				List<string> list = new List<string>();
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (!(clip.asset is GGKONDPPILA gGKONDPPILA))
					{
						continue;
					}
					foreach (string effect in gGKONDPPILA.JEPNCEMPIPJ)
					{
						list.Add(effect);
					}
				}
				Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<CJNHBNIKHAO>(list, KFLBBNFJFEJ);
				if (!(outputTrack is CameraLoadTrack))
				{
					continue;
				}
				foreach (IMarker marker in outputTrack.GetMarkers())
				{
					if (marker is CameraLoadMarker cameraLoadMarker)
					{
						if (cameraLoadMarker.CameraId > 0)
						{
							APGPNMKLKHB dataById = LKPKEOCIFAI.EHNKCMGGJDG.GetDataById(cameraLoadMarker.CameraId);
							Singleton<KOLEMNJJNGK>.Instance.JPHJMIGCFAM(dataById, HCLLACJOLEF.NLCJHAFHLMG);
						}
						else if (string.IsNullOrWhiteSpace(cameraLoadMarker.CustomAutoCamera))
						{
							Debug.LogError(string.Format("{0}相机轨道上配置了一个id = {1}且无自动模式相机的{2}", LLJMDMEOLKJ.name, cameraLoadMarker.CameraId, "CameraLoadMarker"));
						}
					}
				}
			}
			if (DBMFIMHCPMK.ContainsKey(LPDEJPJJGNE))
			{
				DBMFIMHCPMK.Remove(LPDEJPJJGNE);
				if (JJMLFLFGCHN.Count == 0)
				{
					NAEMNLDOIFC |= IJEMFHANPMA.TimelineEffects;
				}
				else
				{
					NAEMNLDOIFC &= ~IJEMFHANPMA.TimelineEffects;
				}
			}
			if (DBMFIMHCPMK.Count == 0)
			{
				NAEMNLDOIFC |= IJEMFHANPMA.Timeline;
			}
		}
	}

	public void BIKGDNIGOHG(NKHLABCOKNA BBCGNFJABGH, DDKMEIPCKIA ENFKLCDPDNE)
	{
		HCLLACJOLEF = ENFKLCDPDNE;
		GMCJPNICEKL = BBCGNFJABGH;
	}

	private void MOLNLCEKFDO()
	{
		if (IFONOONFFFM.DHJHGPKPPKI() || DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode) || DummyVFXMarker.JEKKLONAJKK)
		{
			GGECAGCMKDE();
			return;
		}
		bool flag = false;
		foreach (GCENHIFKCIF item in GMCJPNICEKL.JHGFEKCKHJJ.IHFKPLBOKOJ())
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.AddBuff && AAILDOENKPK(item.MGENFCLAJHM.MCECGOJNAPA))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			GGECAGCMKDE();
		}
	}

	private void ABJEBCPMPJI(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError($"加载{GMCJPNICEKL.HNOBDDMAMNP.IHCHOJFOAAJ}对应的大招演出Timeline失败！请相关策划检查一下！");
		}
		NAEMNLDOIFC |= IJEMFHANPMA.UltraSkill;
	}

	private void DKFOMOFLIGH()
	{
		if (!string.IsNullOrEmpty(GMCJPNICEKL.HNOBDDMAMNP.GEGFPOOFMCO?.BNBFJHFOLPG) && !JJIHCAPFEHO.DIIHFBKGBKE(HCLLACJOLEF.KLJHMGFHEJD))
		{
			Singleton<BPKKMBMFOFD>.Instance.DKFOMOFLIGH(HCLLACJOLEF, GMCJPNICEKL.HNOBDDMAMNP.GEGFPOOFMCO.BNBFJHFOLPG, MPDKINIGAGH);
		}
		else
		{
			NAEMNLDOIFC |= IJEMFHANPMA.SpeicalSkill;
		}
	}

	private void NLOCADNMAPI()
	{
		NAEMNLDOIFC |= IJEMFHANPMA.MagicField;
	}

	private void KJJNPCBNFNB()
	{
		if (GMCJPNICEKL.HNOBDDMAMNP.MIGCFPLDOCP)
		{
			IReadOnlyList<GGIAAFEAFKI> kPNNJHPPGMJ = ((GMCJPNICEKL.HNOBDDMAMNP.IJIKJPIEEGG == BNHJPKNHGOC.VolleyFire) ? GMCJPNICEKL.BJAKBBCDHGF : null);
			Singleton<BPKKMBMFOFD>.Instance.KJJNPCBNFNB(HCLLACJOLEF, kPNNJHPPGMJ, ABJEBCPMPJI);
		}
		else
		{
			NAEMNLDOIFC |= IJEMFHANPMA.UltraSkill;
		}
	}

	private void KFLBBNFJFEJ()
	{
		NAEMNLDOIFC |= IJEMFHANPMA.TimelineEffects;
	}

	private void GGECAGCMKDE()
	{
		NAEMNLDOIFC |= IJEMFHANPMA.BuffEffects;
	}
}
