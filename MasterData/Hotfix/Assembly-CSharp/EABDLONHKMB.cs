using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public abstract class EABDLONHKMB
{
	public Button OOCJHDHMJIJ;

	protected bool PKHEJOMKKDI;

	protected bool DNJKHODJANO;

	public PKHHCCFIGGL FLECDLKDAFF;

	public Vector2 FAAHLNHOJPG()
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		return new Vector2(rectTransform.anchoredPosition.x + rectTransform.rect.width / 2f, rectTransform.anchoredPosition.y - rectTransform.rect.height / 2f - 18f);
	}

	public void GEGNNMEHKKM(bool BLHNJHGKCPH)
	{
		PKHEJOMKKDI = BLHNJHGKCPH;
		IGPGPFPFPKL().KJKHOEOBEPE(!PKHEJOMKKDI);
	}

	public abstract RectTransform IGPGPFPFPKL();

	public Vector2 NDFAIFNOBMP()
	{
		return IGPGPFPFPKL().anchoredPosition;
	}

	public void GENIPNPOEML()
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		rectTransform.anchorMin = new Vector2(0f, 0.5f);
		rectTransform.anchorMax = new Vector2(0f, 0.5f);
		rectTransform.pivot = new Vector2(0f, 0.5f);
		NPNKGFPCEAM(0f, 0f);
	}

	public bool PGFBCNEONGP()
	{
		return PKHEJOMKKDI;
	}

	public virtual void ENJCKPGOGKH()
	{
		OOCJHDHMJIJ = IGPGPFPFPKL().GetComponentInChildren<Button>();
		if (!(OOCJHDHMJIJ != null))
		{
			return;
		}
		ButtonEventTriggerListener.GMBACJEEACH(OOCJHDHMJIJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (FLECDLKDAFF.AKFBPHIKGDJ == null)
			{
				LoggerHelper.Error($"[GuildWar] 纪事节点设置数据为空: id:{FLECDLKDAFF?.BJHIGAPDGBP ?? 0} data:{FLECDLKDAFF}");
			}
			else if (FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 6 && !Singleton<DJPFBGFCPHG>.Instance.KDOMFABEJCI(FLECDLKDAFF.BJHIGAPDGBP))
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				long num2 = FLECDLKDAFF.AKFBPHIKGDJ?.ACFFDNHHDGH ?? 0;
				if (num <= num2)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399420), NJLJGIPKOMP.DPNHHMCGAOC(num2)));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(FLECDLKDAFF.AKFBPHIKGDJ?.CLHHKJKNECJ?.EFBNCCHMFCE ?? "");
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarEventDetailsDialog, new AFNHDHGBDFO.GEGHPENBINN
				{
					NLCEOGLCJCH = AFNHDHGBDFO.DJPFHICCKCH.SingleStory,
					ADIKDFEAKNF = new List<uint> { FLECDLKDAFF.BJHIGAPDGBP },
					HHDHJNNDNHM = DNJKHODJANO
				});
			}
		};
	}

	public float OIHEOPDMIIO()
	{
		return IGPGPFPFPKL().rect.width;
	}

	public virtual void OCKAMIOKFFH(PKHHCCFIGGL NMHIDLMLBHE)
	{
		FLECDLKDAFF = NMHIDLMLBHE;
	}

	public EABDLONHKMB(bool ECPOKAPOICN)
	{
		DNJKHODJANO = ECPOKAPOICN;
	}

	public void NPNKGFPCEAM(float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		IGPGPFPFPKL().anchoredPosition = new Vector2(MDLJCPCEJCM, JNMGEKPDOCF);
	}

	public void OINEFCMHPIM(string LOFOELMBDBM)
	{
		IGPGPFPFPKL().gameObject.name = LOFOELMBDBM;
	}

	public float LMMECNLGAOD()
	{
		return IGPGPFPFPKL().rect.height;
	}

	public Vector2 LKAPPOEELPJ()
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		return new Vector2(rectTransform.anchoredPosition.x + rectTransform.rect.width / 2f, rectTransform.anchoredPosition.y + rectTransform.rect.height / 2f + 18f);
	}

	public Vector2 FDOFNBMDOGB()
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		return new Vector2(rectTransform.anchoredPosition.x + rectTransform.rect.width + 16f, rectTransform.anchoredPosition.y);
	}

	public Vector2 NOKFKFEIMJH(out Vector2 AOFIBJHNADB)
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		AOFIBJHNADB = new Vector2(rectTransform.anchoredPosition.x - 16f, rectTransform.anchoredPosition.y);
		if (this is DJDLCODPFDH dJDLCODPFDH && dJDLCODPFDH.BPMILOLIPAA() == LIDBLMAGPEI.Invalid)
		{
			return new Vector2(rectTransform.anchoredPosition.x - 60f, rectTransform.anchoredPosition.y);
		}
		return AOFIBJHNADB;
	}

	public virtual void MHEEICBDOEE()
	{
		RectTransform rectTransform = IGPGPFPFPKL();
		if (rectTransform != null)
		{
			Object.Destroy(rectTransform.gameObject);
		}
	}

	[CompilerGenerated]
	private void LOPMKBIENLC(GameObject BPHHALPPCME)
	{
		if (FLECDLKDAFF.AKFBPHIKGDJ == null)
		{
			LoggerHelper.Error($"[GuildWar] 纪事节点设置数据为空: id:{FLECDLKDAFF?.BJHIGAPDGBP ?? 0} data:{FLECDLKDAFF}");
		}
		else if (FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 6 && !Singleton<DJPFBGFCPHG>.Instance.KDOMFABEJCI(FLECDLKDAFF.BJHIGAPDGBP))
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num2 = FLECDLKDAFF.AKFBPHIKGDJ?.ACFFDNHHDGH ?? 0;
			if (num <= num2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399420), NJLJGIPKOMP.DPNHHMCGAOC(num2)));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(FLECDLKDAFF.AKFBPHIKGDJ?.CLHHKJKNECJ?.EFBNCCHMFCE ?? "");
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarEventDetailsDialog, new AFNHDHGBDFO.GEGHPENBINN
			{
				NLCEOGLCJCH = AFNHDHGBDFO.DJPFHICCKCH.SingleStory,
				ADIKDFEAKNF = new List<uint> { FLECDLKDAFF.BJHIGAPDGBP },
				HHDHJNNDNHM = DNJKHODJANO
			});
		}
	}
}
