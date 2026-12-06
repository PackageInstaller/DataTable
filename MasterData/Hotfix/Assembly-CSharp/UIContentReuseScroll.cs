using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UIContentReuseScroll : MonoBehaviour
{
	private GridLayoutGroup GOGLFGEMNCH;

	private ContentSizeFitter MIICIIKAGCJ;

	private ScrollRect LCKAGMLAJID;

	private RectTransform HMOCFBFMIBO;

	private bool EBIJOMFBNKF;

	private RectTransform AJCPPGBMDJO;

	private float EDKFLBJHOEB;

	private int BJCDJIBFNNB;

	private float DEFOAMHMDLH;

	private float NBDBHJLBLMB;

	private int FBOAAFOGDFF = -1;

	private int JKGKBGCPPDN;

	private int CIEAIGMKDMH;

	private OCPEICHLIKI HJFMGDJPBIN;

	private List<RectTransform> ELGGJDIKKBE = new List<RectTransform>();

	private List<Vector2> CHFCEIBCJLK = new List<Vector2>();

	private Vector2 CHCLIDLJDAJ = Vector2.zero;

	private List<string> HFHPACOLOKP = new List<string>();

	private void NJDFOMMNMDG(int MCDAKDBJJPP)
	{
		JKGKBGCPPDN = MCDAKDBJJPP;
		int constraintCount = GOGLFGEMNCH.constraintCount;
		CIEAIGMKDMH = MCDAKDBJJPP / GOGLFGEMNCH.constraintCount;
		if ((float)MCDAKDBJJPP * 1f / (float)GOGLFGEMNCH.constraintCount * 1f - (float)CIEAIGMKDMH > 0f)
		{
			CIEAIGMKDMH++;
		}
		if (EBIJOMFBNKF)
		{
			AJCPPGBMDJO.sizeDelta = new Vector2((GOGLFGEMNCH.cellSize.x + GOGLFGEMNCH.spacing.x) * (float)CIEAIGMKDMH, AJCPPGBMDJO.sizeDelta.y);
			EDKFLBJHOEB = (int)(HMOCFBFMIBO.sizeDelta.x / (GOGLFGEMNCH.cellSize.x + GOGLFGEMNCH.spacing.x)) + 3;
			BJCDJIBFNNB = (int)EDKFLBJHOEB * constraintCount;
		}
		else
		{
			AJCPPGBMDJO.sizeDelta = new Vector2(AJCPPGBMDJO.sizeDelta.x, (GOGLFGEMNCH.cellSize.y + GOGLFGEMNCH.spacing.y) * (float)CIEAIGMKDMH);
			EDKFLBJHOEB = (int)(HMOCFBFMIBO.sizeDelta.y / (GOGLFGEMNCH.cellSize.y + GOGLFGEMNCH.spacing.y)) + 3;
			BJCDJIBFNNB = (int)EDKFLBJHOEB * constraintCount;
		}
		GameObject gameObject = transform.GetChild(0).gameObject;
		gameObject.SetActive(value: true);
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		CHFCEIBCJLK.Clear();
		if (MCDAKDBJJPP < ELGGJDIKKBE.Count)
		{
			for (int num4 = ELGGJDIKKBE.Count - 1; num4 >= MCDAKDBJJPP; num4--)
			{
				Object.Destroy(ELGGJDIKKBE.get_Item(num4).gameObject);
				ELGGJDIKKBE.RemoveAt(num4);
			}
		}
		for (int i = 0; i < CIEAIGMKDMH; i++)
		{
			if (EBIJOMFBNKF)
			{
				num2 = 0f;
			}
			else
			{
				num = 0f;
			}
			for (int j = 0; j < constraintCount; j++)
			{
				Vector2 vector = new Vector2(num, num2);
				if (num3 < BJCDJIBFNNB && ELGGJDIKKBE.Count < num3 + 1)
				{
					RectTransform component = Object.Instantiate(gameObject, transform, worldPositionStays: false).GetComponent<RectTransform>();
					component.anchorMin = Vector2.up;
					component.anchorMax = Vector2.up;
					component.pivot = Vector2.up;
					component.sizeDelta = GOGLFGEMNCH.cellSize;
					component.anchoredPosition = vector;
					ELGGJDIKKBE.Add(component);
				}
				CHFCEIBCJLK.Add(vector);
				if (EBIJOMFBNKF)
				{
					num2 -= GOGLFGEMNCH.cellSize.y + GOGLFGEMNCH.spacing.y;
				}
				else
				{
					num += GOGLFGEMNCH.cellSize.x + GOGLFGEMNCH.spacing.x;
				}
				num3++;
			}
			if (EBIJOMFBNKF)
			{
				num += GOGLFGEMNCH.cellSize.x + GOGLFGEMNCH.spacing.x;
			}
			else
			{
				num2 -= GOGLFGEMNCH.cellSize.y + GOGLFGEMNCH.spacing.y;
			}
		}
		gameObject.SetActive(value: false);
	}

	public void KPBPIBMCGFG()
	{
		NJHPHKDCFDE(1000000, (RectTransform rect, int currentIndex) =>
		{
			rect.GetChild(0).GetComponent<Text>().text = currentIndex.ToString();
		});
	}

	public void JPPMBELNEDB(int MCDAKDBJJPP, OCPEICHLIKI LDHFDCPKLGM)
	{
		if (AJCPPGBMDJO == null)
		{
			Start();
		}
		HJFMGDJPBIN = null;
		HJFMGDJPBIN = LDHFDCPKLGM;
		EBIJOMFBNKF = LCKAGMLAJID.horizontal;
		AJCPPGBMDJO.anchoredPosition = Vector2.zero;
		FBOAAFOGDFF = -1;
		NJDFOMMNMDG(MCDAKDBJJPP);
		if (EBIJOMFBNKF)
		{
			OOBMAFNFHCM(Vector2.zero);
		}
		else
		{
			OOBMAFNFHCM(Vector2.one);
		}
	}

	private void Start()
	{
		AJCPPGBMDJO = GetComponent<RectTransform>();
		LCKAGMLAJID = transform.parent.parent.GetComponent<ScrollRect>();
		EBIJOMFBNKF = LCKAGMLAJID.horizontal;
		AJCPPGBMDJO.anchoredPosition = Vector2.zero;
		GOGLFGEMNCH = GetComponent<GridLayoutGroup>();
		MIICIIKAGCJ = GetComponent<ContentSizeFitter>();
		if (GOGLFGEMNCH != null)
		{
			GOGLFGEMNCH.enabled = false;
		}
		if (MIICIIKAGCJ != null)
		{
			MIICIIKAGCJ.enabled = false;
		}
		HMOCFBFMIBO = LCKAGMLAJID.transform.GetComponent<RectTransform>();
		LCKAGMLAJID.onValueChanged.RemoveAllListeners();
		LCKAGMLAJID.onValueChanged.AddListener(OOBMAFNFHCM);
	}

	public void NJHPHKDCFDE(int MCDAKDBJJPP, OCPEICHLIKI LDHFDCPKLGM)
	{
		if (AJCPPGBMDJO == null)
		{
			Start();
		}
		HJFMGDJPBIN = null;
		HJFMGDJPBIN = LDHFDCPKLGM;
		FBOAAFOGDFF = -1;
		NJDFOMMNMDG(MCDAKDBJJPP);
		if (CHCLIDLJDAJ != Vector2.zero)
		{
			OOBMAFNFHCM(CHCLIDLJDAJ);
		}
		else if (EBIJOMFBNKF)
		{
			OOBMAFNFHCM(Vector2.zero);
		}
		else
		{
			OOBMAFNFHCM(Vector2.one);
		}
	}

	public void OOBMAFNFHCM(Vector2 MPAEEPBKAFK)
	{
		CHCLIDLJDAJ = MPAEEPBKAFK;
		if (EBIJOMFBNKF)
		{
			NBDBHJLBLMB = (GOGLFGEMNCH.cellSize.x + GOGLFGEMNCH.spacing.x) / AJCPPGBMDJO.sizeDelta.x;
			DEFOAMHMDLH = MPAEEPBKAFK.x;
		}
		else
		{
			NBDBHJLBLMB = (GOGLFGEMNCH.cellSize.y + GOGLFGEMNCH.spacing.y) / AJCPPGBMDJO.sizeDelta.y;
			DEFOAMHMDLH = 1f - MPAEEPBKAFK.y;
		}
		if (DEFOAMHMDLH > 1f)
		{
			DEFOAMHMDLH = 1f;
		}
		if (DEFOAMHMDLH < 0f)
		{
			DEFOAMHMDLH = 0f;
		}
		int num = (int)(DEFOAMHMDLH / NBDBHJLBLMB - (EDKFLBJHOEB - 1.5f) * DEFOAMHMDLH);
		if (num < 0)
		{
			num = 0;
		}
		if (FBOAAFOGDFF == num)
		{
			return;
		}
		FBOAAFOGDFF = num;
		int num2 = FBOAAFOGDFF * GOGLFGEMNCH.constraintCount;
		for (int i = 0; i < ELGGJDIKKBE.Count; i++)
		{
			int num3 = num2 + i;
			if (num3 < CHFCEIBCJLK.Count)
			{
				Vector2 anchoredPosition = CHFCEIBCJLK.get_Item(num3);
				RectTransform rectTransform = ELGGJDIKKBE.get_Item(i);
				rectTransform.gameObject.name = num3.ToString();
				rectTransform.anchoredPosition = anchoredPosition;
				rectTransform.gameObject.SetActive(num3 < JKGKBGCPPDN);
				if (HJFMGDJPBIN != null && num3 < JKGKBGCPPDN)
				{
					HJFMGDJPBIN(rectTransform, num3);
				}
			}
		}
	}

	public void JGEDNLAJPDP()
	{
		NJHPHKDCFDE(10, (RectTransform rect, int currentIndex) =>
		{
			rect.GetChild(0).GetComponent<Text>().text = currentIndex.ToString();
		});
	}

	[CompilerGenerated]
	private void IAJLINIJBAN(RectTransform ODKMBEEDKME, int AFAIAHOHDHJ)
	{
		ODKMBEEDKME.GetChild(0).GetComponent<Text>().text = HFHPACOLOKP.get_Item(AFAIAHOHDHJ);
	}

	public void ELODIHDEOPG()
	{
		NJHPHKDCFDE(10000, (RectTransform rect, int currentIndex) =>
		{
			rect.GetChild(0).GetComponent<Text>().text = currentIndex.ToString();
		});
	}

	public void MJBGKLAKAFO()
	{
		NJHPHKDCFDE(250000, (RectTransform rect, int currentIndex) =>
		{
			rect.GetChild(0).GetComponent<Text>().text = currentIndex.ToString();
		});
	}

	public void BNHFINDIBMC()
	{
		for (int i = 0; i < 301; i++)
		{
			HFHPACOLOKP.Add("W:" + i);
		}
		NJHPHKDCFDE(HFHPACOLOKP.Count, (RectTransform ODKMBEEDKME, int AFAIAHOHDHJ) =>
		{
			ODKMBEEDKME.GetChild(0).GetComponent<Text>().text = HFHPACOLOKP.get_Item(AFAIAHOHDHJ);
		});
	}

	public void KMIFCOJOPEH()
	{
		NJHPHKDCFDE(100000, (RectTransform rect, int currentIndex) =>
		{
			rect.GetChild(0).GetComponent<Text>().text = currentIndex.ToString();
		});
	}
}
