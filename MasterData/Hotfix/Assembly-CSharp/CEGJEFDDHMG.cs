using System;
using System.Collections.Generic;
using IWanna;
using UnityEngine;

public class CEGJEFDDHMG
{
	public static CEGJEFDDHMG IMEHFOJFKKB;

	private HashSet<TriggerBase> FBMIJKJFNFB = new HashSet<TriggerBase>();

	private HashSet<TriggerBase> JKOANMELCAI = new HashSet<TriggerBase>();

	private Dictionary<uint, TriggerBase> NBEPPLFBPJE = new Dictionary<uint, TriggerBase>();

	private Dictionary<uint, OEPMKELCIPP> GFOEDMDCOFD = new Dictionary<uint, OEPMKELCIPP>();

	private Dictionary<uint, OEPMKELCIPP> LGLICACIPKP = new Dictionary<uint, OEPMKELCIPP>();

	private bool MPPODPFAKAE;

	public bool BJOCDONIKOC
	{
		get
		{
			if (!MPPODPFAKAE && !IWannaPauseMask.GHPELHCOMMC)
			{
				return HHOCJFLHOLM.CMKHHKKCLCF();
			}
			return true;
		}
	}

	public void FANBMNGPLKC(bool KCILNKKMMAA)
	{
		MPPODPFAKAE = KCILNKKMMAA;
	}

	public void LPGHBBNLIFA()
	{
		FANBMNGPLKC(KCILNKKMMAA: false);
		IMEHFOJFKKB = this;
	}

	public void IKGHMDCJEMH(uint IHCHOJFOAAJ)
	{
		if (GFOEDMDCOFD.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.Invoke();
		}
	}

	public void OKLKJLAPMGP()
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		JKOANMELCAI.Clear();
		foreach (TriggerBase item in FBMIJKJFNFB)
		{
			JKOANMELCAI.Add(item);
		}
		foreach (TriggerBase item2 in JKOANMELCAI)
		{
			if (item2 == null)
			{
				continue;
			}
			if (item2.KELAGKMBLLE())
			{
				item2.IBNGOMEDHEE();
				if (!item2.GFFJNBAPCPI())
				{
					item2.JKJBCNLGGBC();
				}
			}
			else
			{
				item2.DGFCIHCNDKP();
			}
		}
		JKOANMELCAI.Clear();
	}

	public void LCFMEIBNKCB(uint IHCHOJFOAAJ, OEPMKELCIPP BKAAJALFCPE)
	{
		if (GFOEDMDCOFD.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			GFOEDMDCOFD.set_Item(IHCHOJFOAAJ, (OEPMKELCIPP)Delegate.Combine(value, BKAAJALFCPE));
		}
		else
		{
			GFOEDMDCOFD.set_Item(IHCHOJFOAAJ, BKAAJALFCPE);
		}
	}

	public void FKBEHNIDJED()
	{
		IMEHFOJFKKB = null;
		JKOANMELCAI.Clear();
		FBMIJKJFNFB.Clear();
	}

	public void IAJGGHJLMAD()
	{
		foreach (TriggerBase item in FBMIJKJFNFB)
		{
			item?.FKBEHNIDJED();
		}
		JKOANMELCAI.Clear();
		FBMIJKJFNFB.Clear();
		NBEPPLFBPJE.Clear();
		GFOEDMDCOFD.Clear();
		LGLICACIPKP.Clear();
	}

	public void OCCGLOIMNGF(uint IHCHOJFOAAJ, OEPMKELCIPP BKAAJALFCPE)
	{
		if (GFOEDMDCOFD.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			OEPMKELCIPP oEPMKELCIPP = (OEPMKELCIPP)Delegate.Remove(value, BKAAJALFCPE);
			if (oEPMKELCIPP == null)
			{
				GFOEDMDCOFD.Remove(IHCHOJFOAAJ);
			}
			else
			{
				GFOEDMDCOFD.set_Item(IHCHOJFOAAJ, oEPMKELCIPP);
			}
		}
	}

	public void NNHDFHAEKPG(uint IHCHOJFOAAJ)
	{
		if (LGLICACIPKP.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.Invoke();
		}
	}

	public void EHMDJBPDNHP(FMPIGAPOJOH KLHDINCPIIE)
	{
		foreach (TriggerBase item in FBMIJKJFNFB)
		{
			if (KLHDINCPIIE(item))
			{
				item.CNMIIGPMJFL();
			}
		}
	}

	public bool IHCJCGLANHC(TriggerBase MGECHKNIMJO)
	{
		return FBMIJKJFNFB.Contains(MGECHKNIMJO);
	}

	public void NDCBCMJKPEF(uint IHCHOJFOAAJ, OEPMKELCIPP BKAAJALFCPE)
	{
		if (LGLICACIPKP.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			LGLICACIPKP.set_Item(IHCHOJFOAAJ, (OEPMKELCIPP)Delegate.Combine(value, BKAAJALFCPE));
		}
		else
		{
			LGLICACIPKP.set_Item(IHCHOJFOAAJ, BKAAJALFCPE);
		}
	}

	public void FHLKNGOMDDH(uint IHCHOJFOAAJ, OEPMKELCIPP BKAAJALFCPE)
	{
		if (LGLICACIPKP.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			OEPMKELCIPP oEPMKELCIPP = (OEPMKELCIPP)Delegate.Remove(value, BKAAJALFCPE);
			if (oEPMKELCIPP == null)
			{
				LGLICACIPKP.Remove(IHCHOJFOAAJ);
			}
			else
			{
				LGLICACIPKP.set_Item(IHCHOJFOAAJ, oEPMKELCIPP);
			}
		}
	}

	public static TriggerMono HLLPEHODNOI(uint NBLKKEKGAGC)
	{
		TriggerMono[] array = UnityEngine.Object.FindObjectsOfType<TriggerMono>();
		foreach (TriggerMono triggerMono in array)
		{
			if (triggerMono.trigger.Id == NBLKKEKGAGC)
			{
				return triggerMono;
			}
		}
		return null;
	}

	public static TriggerBase JMKKFPFHDNP(uint NBLKKEKGAGC)
	{
		if (Application.isPlaying)
		{
			if (IMEHFOJFKKB.NBEPPLFBPJE.TryGetValue(NBLKKEKGAGC, out var value))
			{
				return value;
			}
			return null;
		}
		return HLLPEHODNOI(NBLKKEKGAGC).trigger;
	}

	public void HDJFEEPDHCA(TriggerBase MGECHKNIMJO)
	{
		FBMIJKJFNFB.Add(MGECHKNIMJO);
		NBEPPLFBPJE.Add(MGECHKNIMJO.Id, MGECHKNIMJO);
	}

	public void CFBAEDLDFMF(TriggerBase MGECHKNIMJO)
	{
		FBMIJKJFNFB.Remove(MGECHKNIMJO);
		NBEPPLFBPJE.Remove(MGECHKNIMJO.Id);
	}
}
