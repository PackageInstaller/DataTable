using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
[AddComponentMenu("UI/Extensions/Page Scroll")]
public class PageScroll : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	[Tooltip("The gameobject that contains toggles which suggest pagination. (optional)")]
	public GameObject Pagination;

	[Tooltip("Button to go to the next page. (optional)")]
	public GameObject NextButton;

	[Tooltip("Button to go to the previous page. (optional)")]
	public GameObject PrevButton;

	public bool UseFastSwipe = true;

	public int FastSwipeThreshold = 100;

	public int ItemGap = 10;

	public bool IsItemConstant;

	protected int HOPFKFMFIGA = -1;

	protected HEMOFEBKPBA GFOJBFCMBGD;

	protected bool HMDAIODFPPD = true;

	protected int LHNPGDJFNOK;

	protected Vector3 GJNCJJNJENN = Vector3.zero;

	protected bool ABNAFADPBNK;

	protected float ILDACFJHPJL = -1f;

	protected float MOGALLFLEOH = -1f;

	protected float GAFBILLOAPB = 0.5f;

	private Transform CKIIEMLFCJL;

	private int FIEBCNEFFCF = 1;

	private int HCIKCEHJDNE;

	private Vector2 IKAAIGDKJHH;

	private bool OFLBJCFOGHE;

	private int GPPHAGILJDI;

	private int NKOEMKEGMCM = 30;

	private List<Vector3> HKIGPDBLOOI;

	private ScrollRect PCHIJDPGCKE;

	private Vector3 JFEHAOPMILD;

	private bool LHAOPKJJNGB;

	private bool DKNINLPFJOP = true;

	private Vector3 MNMONHALFDI;

	private int IFALHAODGLP;

	private bool GMGNJJGHHNM;

	private Vector3 OJNPLGODKFF(Vector3 CONEILLICCH, List<Vector3> OGJPBPCGEEF)
	{
		Vector3 result = Vector3.zero;
		float num = float.PositiveInfinity;
		foreach (Vector3 item in HKIGPDBLOOI)
		{
			if (Vector3.Distance(CONEILLICCH, item) < num)
			{
				num = Vector3.Distance(CONEILLICCH, item);
				result = item;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void AGKIJJPIGLK()
	{
		MPMCCPKHCHH();
	}

	private void MIEKONLNKBH()
	{
		int itemGap = ItemGap;
		int num = 0;
		int num2 = 0;
		int num3 = (int)((HMDAIODFPPD ? IKAAIGDKJHH.x : IKAAIGDKJHH.y) / 2f);
		int childCount = CKIIEMLFCJL.transform.childCount;
		if (HMDAIODFPPD)
		{
			PCHIJDPGCKE.horizontalNormalizedPosition = 0f;
		}
		else
		{
			PCHIJDPGCKE.verticalNormalizedPosition = 0f;
		}
		int i;
		for (i = 0; i < childCount; i++)
		{
			RectTransform rectTransform = CKIIEMLFCJL.transform.GetChild(i) as RectTransform;
			if (!rectTransform.gameObject.activeSelf)
			{
				break;
			}
			num2 = num3 + i * (itemGap + (int)(HMDAIODFPPD ? IKAAIGDKJHH.x : IKAAIGDKJHH.y));
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, IKAAIGDKJHH.x);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, IKAAIGDKJHH.y);
			rectTransform.anchoredPosition = (HMDAIODFPPD ? new Vector2(num2, 0f) : new Vector2(0f, num2));
		}
		int num4 = ((LHNPGDJFNOK >= 0) ? Math.Min(i, LHNPGDJFNOK) : 0);
		FIEBCNEFFCF = i - num4;
		num = (HCIKCEHJDNE = num2 - num3 * (1 + 2 * LHNPGDJFNOK));
		CKIIEMLFCJL.GetComponent<RectTransform>().offsetMax = (HMDAIODFPPD ? new Vector2(num, 0f) : new Vector2(0f, num));
		if (!Pagination)
		{
			return;
		}
		int childCount2 = Pagination.transform.childCount;
		if (childCount2 < 1)
		{
			return;
		}
		Transform transform = Pagination.transform;
		Transform child = Pagination.transform.GetChild(0);
		child.name = "page_0";
		for (i = 0; i < Math.Max(childCount2, FIEBCNEFFCF); i++)
		{
			Transform transform2 = ((i < childCount2) ? transform.GetChild(i) : null);
			if (i < FIEBCNEFFCF)
			{
				if (!transform2)
				{
					transform2 = Object.Instantiate(child.gameObject).transform;
					transform2.name = "page_" + i;
					transform2.SetParent(transform, worldPositionStays: false);
				}
				transform2.gameObject.SetActive(value: true);
			}
			else if ((bool)transform2)
			{
				transform2.gameObject.SetActive(value: false);
			}
		}
	}

	private void JCBDJLPJJHE()
	{
		LHAOPKJJNGB = true;
		if (IFALHAODGLP < FIEBCNEFFCF - 1)
		{
			JFEHAOPMILD = HKIGPDBLOOI.get_Item(IFALHAODGLP + 1);
			ICMDIBFIAIC(IFALHAODGLP + 1);
		}
		if (FIEBCNEFFCF == 1)
		{
			LHAOPKJJNGB = false;
		}
	}

	private void IIKGCJCELBH()
	{
		LHAOPKJJNGB = true;
		if (IFALHAODGLP > 0)
		{
			JFEHAOPMILD = HKIGPDBLOOI.get_Item(IFALHAODGLP - 1);
			ICMDIBFIAIC(IFALHAODGLP - 1);
		}
		if (FIEBCNEFFCF == 1)
		{
			LHAOPKJJNGB = false;
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		DKNINLPFJOP = true;
		float num = (HMDAIODFPPD ? (MNMONHALFDI.x - CKIIEMLFCJL.localPosition.x) : (MNMONHALFDI.y - CKIIEMLFCJL.localPosition.y));
		float num2 = (HMDAIODFPPD ? IKAAIGDKJHH.x : IKAAIGDKJHH.y);
		int num3 = -1;
		if (UseFastSwipe)
		{
			GMGNJJGHHNM = false;
			OFLBJCFOGHE = false;
			if (GPPHAGILJDI <= NKOEMKEGMCM && Math.Abs(num) > (float)FastSwipeThreshold && num < num2)
			{
				GMGNJJGHHNM = true;
			}
			if (GMGNJJGHHNM)
			{
				if (num > 0f)
				{
					JCBDJLPJJHE();
					if (LHAOPKJJNGB && IFALHAODGLP < FIEBCNEFFCF - 1)
					{
						num3 = IFALHAODGLP + 1;
					}
				}
				else
				{
					IIKGCJCELBH();
					if (LHAOPKJJNGB && IFALHAODGLP > 0)
					{
						num3 = IFALHAODGLP - 1;
					}
				}
			}
			else
			{
				LHAOPKJJNGB = true;
				num3 = DLCKEDKMFLH();
				JFEHAOPMILD = HKIGPDBLOOI.get_Item(num3);
			}
		}
		else
		{
			LHAOPKJJNGB = true;
			num3 = DLCKEDKMFLH();
			JFEHAOPMILD = HKIGPDBLOOI.get_Item(num3);
		}
		if (!IsItemConstant && num3 != -1)
		{
			EIJGIEDIKNC(num3 + 1, BAPMBEOFPLN: true);
		}
	}

	private int DLCKEDKMFLH()
	{
		Vector2 offsetMin = CKIIEMLFCJL.gameObject.GetComponent<RectTransform>().offsetMin;
		return Mathf.Clamp((int)(Mathf.Clamp(HMDAIODFPPD ? Math.Abs(offsetMin.x) : Math.Abs(offsetMin.y), 1f, HCIKCEHJDNE - 1) / (float)HCIKCEHJDNE * (float)FIEBCNEFFCF), 0, FIEBCNEFFCF);
	}

	private void Awake()
	{
		EMAMOKJELGK();
		PEFPIKNIMCM();
	}

	public void KLJHMBCOBIA(float HPCFMDOFCAN)
	{
		ABNAFADPBNK = true;
		ILDACFJHPJL = HPCFMDOFCAN;
	}

	private void ICMDIBFIAIC(int BCODKENGGFI)
	{
		if ((bool)Pagination)
		{
			for (int i = 0; i < FIEBCNEFFCF; i++)
			{
				Pagination.transform.GetChild(i).GetComponent<Toggle>().isOn = ((BCODKENGGFI == i) ? true : false);
			}
		}
	}

	[CompilerGenerated]
	private void DMKOBCJPKLI()
	{
		KEJMCOJMKGH();
	}

	public void EMAMOKJELGK()
	{
		PCHIJDPGCKE = gameObject.GetComponent<ScrollRect>();
		CKIIEMLFCJL = PCHIJDPGCKE.content;
		HKIGPDBLOOI = new List<Vector3>();
		if ((bool)NextButton)
		{
			NextButton.GetComponent<Button>().onClick.AddListener(() =>
			{
				MPMCCPKHCHH();
			});
		}
		if ((bool)PrevButton)
		{
			PrevButton.GetComponent<Button>().onClick.AddListener(() =>
			{
				KEJMCOJMKGH();
			});
		}
	}

	private void KEJMCOJMKGH()
	{
		int num = DLCKEDKMFLH();
		int num2;
		if (num > 0)
		{
			num2 = num - 1;
		}
		else
		{
			num2 = (ABNAFADPBNK ? (FIEBCNEFFCF - 1) : num);
		}
		if (num != num2)
		{
			LHAOPKJJNGB = true;
			JFEHAOPMILD = HKIGPDBLOOI.get_Item(num2);
			ICMDIBFIAIC(num2);
			MOGALLFLEOH = 0f;
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		MNMONHALFDI = CKIIEMLFCJL.localPosition;
		GPPHAGILJDI = 0;
		OFLBJCFOGHE = true;
		IFALHAODGLP = DLCKEDKMFLH();
	}

	private void MPMCCPKHCHH()
	{
		int num = DLCKEDKMFLH();
		int num2 = ((num < FIEBCNEFFCF - 1) ? (num + 1) : ((!ABNAFADPBNK) ? num : 0));
		if (num != num2)
		{
			LHAOPKJJNGB = true;
			JFEHAOPMILD = HKIGPDBLOOI.get_Item(num2);
			ICMDIBFIAIC(num2);
			MOGALLFLEOH = 0f;
		}
	}

	private void JGPGHIFKKII(int NPIKBOHEJED)
	{
		string text = EventSystem.current.currentSelectedGameObject.name;
		int index = int.Parse(text.Substring(text.LastIndexOf("_") + 1));
		LHAOPKJJNGB = true;
		JFEHAOPMILD = HKIGPDBLOOI.get_Item(index);
		ICMDIBFIAIC(NPIKBOHEJED);
		MOGALLFLEOH = 0f;
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		LHAOPKJJNGB = false;
		if (DKNINLPFJOP)
		{
			OnBeginDrag(IKDKPBFGCLO);
			DKNINLPFJOP = false;
		}
		if (!IsItemConstant)
		{
			EIJGIEDIKNC();
		}
	}

	public void OAOKGLNHIEC(HEMOFEBKPBA JJKNCOLEFOO, float LKMCJHBGKHM = 0f)
	{
		if (JJKNCOLEFOO != null && JJKNCOLEFOO != GFOJBFCMBGD)
		{
			if (LKMCJHBGKHM != 0f)
			{
				GAFBILLOAPB = LKMCJHBGKHM;
			}
			GFOJBFCMBGD = JJKNCOLEFOO;
		}
	}

	private void EIJGIEDIKNC(int MAAAEGGLGON = -1, bool BAPMBEOFPLN = false)
	{
		int num = ((MAAAEGGLGON != -1) ? (MAAAEGGLGON - 1) : DLCKEDKMFLH());
		int fIEBCNEFFCF = FIEBCNEFFCF;
		if (fIEBCNEFFCF <= 1)
		{
			return;
		}
		for (int i = 0; i < fIEBCNEFFCF; i++)
		{
			float num3;
			if (Math.Abs(num - i) <= 1)
			{
				float num2 = ((!HMDAIODFPPD) ? (Math.Abs(HKIGPDBLOOI.get_Item(i).y - CKIIEMLFCJL.localPosition.y) / IKAAIGDKJHH.y) : (Math.Abs(HKIGPDBLOOI.get_Item(i).x - CKIIEMLFCJL.localPosition.x) / IKAAIGDKJHH.x));
				num3 = Mathf.Lerp(0.8f, 1f, Mathf.Clamp(1f - num2, 0f, 1f));
				if (BAPMBEOFPLN && i != num)
				{
					num3 = 0.8f;
				}
			}
			else
			{
				num3 = 0.8f;
			}
			GJNCJJNJENN.Set(num3, num3, num3);
			CKIIEMLFCJL.GetChild(i).localScale = GJNCJJNJENN;
		}
	}

	public void PEFPIKNIMCM(int INLLLLLKLDA = 1, int BJOPOOJHNNM = 0)
	{
		LHNPGDJFNOK = BJOPOOJHNNM;
		HMDAIODFPPD = PCHIJDPGCKE.horizontal;
		IKAAIGDKJHH = gameObject.GetComponent<RectTransform>().rect.size;
		MIEKONLNKBH();
		HOPFKFMFIGA = -1;
		LHAOPKJJNGB = false;
		HKIGPDBLOOI.Clear();
		if (FIEBCNEFFCF > 0)
		{
			for (int i = 0; i < FIEBCNEFFCF; i++)
			{
				if (HMDAIODFPPD)
				{
					PCHIJDPGCKE.horizontalNormalizedPosition = (float)i / (float)(FIEBCNEFFCF - 1);
				}
				else
				{
					PCHIJDPGCKE.verticalNormalizedPosition = (float)i / (float)(FIEBCNEFFCF - 1);
				}
				HKIGPDBLOOI.Add(CKIIEMLFCJL.localPosition);
			}
		}
		if (HMDAIODFPPD)
		{
			PCHIJDPGCKE.horizontalNormalizedPosition = (float)(INLLLLLKLDA - 1) / (float)(FIEBCNEFFCF - 1);
		}
		else
		{
			PCHIJDPGCKE.verticalNormalizedPosition = (float)(INLLLLLKLDA - 1) / (float)(FIEBCNEFFCF - 1);
		}
		if (!IsItemConstant)
		{
			EIJGIEDIKNC(INLLLLLKLDA);
		}
		if (GFOJBFCMBGD != null)
		{
			GFOJBFCMBGD.NBEIDALGGAH(INLLLLLKLDA);
		}
		ICMDIBFIAIC(DLCKEDKMFLH());
	}

	private void Update()
	{
		if (LHAOPKJJNGB)
		{
			CKIIEMLFCJL.localPosition = Vector3.Lerp(CKIIEMLFCJL.localPosition, JFEHAOPMILD, GAFBILLOAPB);
			if (Vector3.Distance(CKIIEMLFCJL.localPosition, JFEHAOPMILD) < 0.01f)
			{
				LHAOPKJJNGB = false;
				int num = DLCKEDKMFLH() + 1;
				if (FIEBCNEFFCF == 1)
				{
					return;
				}
				if (HOPFKFMFIGA != num && GFOJBFCMBGD != null)
				{
					GFOJBFCMBGD.NBEIDALGGAH(num);
				}
				HOPFKFMFIGA = num;
			}
			if (Vector3.Distance(CKIIEMLFCJL.localPosition, JFEHAOPMILD) < 10f)
			{
				ICMDIBFIAIC(DLCKEDKMFLH());
			}
		}
		if (OFLBJCFOGHE)
		{
			GPPHAGILJDI++;
		}
		if (ABNAFADPBNK)
		{
			MOGALLFLEOH += Time.deltaTime;
			if (!DKNINLPFJOP)
			{
				MOGALLFLEOH = 0f;
			}
			if (MOGALLFLEOH >= ILDACFJHPJL)
			{
				MPMCCPKHCHH();
				MOGALLFLEOH = 0f;
			}
		}
	}
}
