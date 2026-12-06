using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using Utage;

public class AVGChatLoopList : UguiListView
{
	private class CIKOOGGOCHP
	{
		public int JGHOMMNALCB;

		public Rect KLHFEKGGHDN;

		public Vector2 OCIPEFDNGOB => new Vector2(KLHFEKGGHDN.width, KLHFEKGGHDN.height);

		public CIKOOGGOCHP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[SerializeField]
	private AdvEngine advEngine;

	[SerializeField]
	private AVGChatLoopItem sample;

	private Action<GameObject, int> HICIHKPOJAE;

	private List<CIKOOGGOCHP> COPGNHIBFDJ = new List<CIKOOGGOCHP>(32);

	private HashSet<CIKOOGGOCHP> IIEGOFLLEDA;

	private Queue<AVGChatLoopItem> BIDAOKJLHHC = new Queue<AVGChatLoopItem>(8);

	private Vector2 FLIBELLHGDP;

	private HashSet<int> HBLHKLGOKAM = new HashSet<int>();

	private Dictionary<int, AVGChatLoopItem> KKKILHFMBJB = new Dictionary<int, AVGChatLoopItem>(8);

	private void IEJNHIHECKI(AVGChatLoopItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.gameObject.SetActive(value: false);
		BIDAOKJLHHC.Enqueue(OIAPNLFMIFI);
	}

	private void GMKCMMLOLDO()
	{
		if (advEngine == null)
		{
			Transform parent = transform.parent;
			advEngine = parent.GetComponent<AdvEngine>();
			while (advEngine == null && !(parent.parent == null))
			{
				parent = parent.parent;
				advEngine = parent.GetComponent<AdvEngine>();
			}
		}
	}

	private void HANFMEFLAJP()
	{
		FLIBELLHGDP.x = 0f - Content.anchoredPosition.y - ScrollRect.viewport.rect.height;
		FLIBELLHGDP.y = 0f - Content.anchoredPosition.y;
		foreach (CIKOOGGOCHP iIEGOFLLEDum in IIEGOFLLEDA)
		{
			if (iIEGOFLLEDum.KLHFEKGGHDN.y > FLIBELLHGDP.x && iIEGOFLLEDum.KLHFEKGGHDN.y - iIEGOFLLEDum.KLHFEKGGHDN.height < FLIBELLHGDP.y)
			{
				if (!HBLHKLGOKAM.Contains(iIEGOFLLEDum.JGHOMMNALCB))
				{
					AVGChatLoopItem aVGChatLoopItem = HECIANNKDEB();
					aVGChatLoopItem.FEFCMDCNIAL(iIEGOFLLEDum.KLHFEKGGHDN);
					aVGChatLoopItem.Index = iIEGOFLLEDum.JGHOMMNALCB;
					HBLHKLGOKAM.Add(iIEGOFLLEDum.JGHOMMNALCB);
					KKKILHFMBJB.Add(iIEGOFLLEDum.JGHOMMNALCB, aVGChatLoopItem);
					HICIHKPOJAE?.Invoke(aVGChatLoopItem.gameObject, iIEGOFLLEDum.JGHOMMNALCB);
				}
			}
			else if (HBLHKLGOKAM.Contains(iIEGOFLLEDum.JGHOMMNALCB))
			{
				if (KKKILHFMBJB.TryGetValue(iIEGOFLLEDum.JGHOMMNALCB, out var value))
				{
					KKKILHFMBJB.Remove(iIEGOFLLEDum.JGHOMMNALCB);
					value.Index = -1;
					IEJNHIHECKI(value);
				}
				HBLHKLGOKAM.Remove(iIEGOFLLEDum.JGHOMMNALCB);
			}
		}
	}

	private void Awake()
	{
		if (advEngine != null)
		{
			Content.GetComponent<VerticalLayoutGroup>().enabled = false;
			Content.GetComponent<ContentSizeFitter>().enabled = false;
		}
		if (sample == null)
		{
			NJBNENLKOPO();
		}
	}

	private void NJBNENLKOPO()
	{
		sample = HECIANNKDEB();
		sample.transform.SetParent(ScrollRect.viewport);
		CanvasGroup canvasGroup = sample.gameObject.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = sample.gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		canvasGroup.interactable = false;
		canvasGroup.blocksRaycasts = false;
		sample.textMeshProCharacterName.TextMeshPro.text = " ";
		sample.textMeshProLogText.TextMeshPro.text = " ";
		sample.GetComponent<HorizontalOrVerticalLayoutGroup>().CalculateLayoutInputVertical();
	}

	private void Update()
	{
		if (IIEGOFLLEDA != null && IIEGOFLLEDA.Count > 0)
		{
			HANFMEFLAJP();
		}
		RefreshArrow();
	}

	private AVGChatLoopItem HECIANNKDEB()
	{
		AVGChatLoopItem aVGChatLoopItem;
		if (BIDAOKJLHHC.Count > 0)
		{
			aVGChatLoopItem = BIDAOKJLHHC.Dequeue();
			if (aVGChatLoopItem != null)
			{
				aVGChatLoopItem.gameObject.SetActive(value: true);
				aVGChatLoopItem.ANIMGFNGEAE();
				return aVGChatLoopItem;
			}
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("AVG/" + ItemPrefab.name + ".prefab");
		gameObject.transform.SetParent(Content);
		gameObject.transform.localScale = Vector3.one;
		aVGChatLoopItem = gameObject.GetComponent<AVGChatLoopItem>();
		if (aVGChatLoopItem == null)
		{
			Debug.LogError("Prefab没有挂载AVGChatLoopItem，请检查！");
		}
		else
		{
			aVGChatLoopItem.ANIMGFNGEAE();
		}
		return aVGChatLoopItem;
	}

	public override void CreateItems(int KKNJLNOCKJM, Action<GameObject, int> DFPAOCPLPGP)
	{
		if (advEngine == null)
		{
			base.CreateItems(KKNJLNOCKJM, DFPAOCPLPGP);
			return;
		}
		HICIHKPOJAE = DFPAOCPLPGP;
		try
		{
			VerticalLayoutGroup component = Content.GetComponent<VerticalLayoutGroup>();
			GEHJGFDABCI();
			ClearItems();
			COPGNHIBFDJ.Clear();
			Vector2 vector = new Vector2(component.padding.left, -component.padding.top);
			float num = Content.rect.width - (float)component.padding.left - (float)component.padding.right;
			for (int i = 0; i < KKNJLNOCKJM; i++)
			{
				Vector2 vector2;
				if (i < advEngine.BacklogManager.Backlogs.Count)
				{
					AdvBacklog advBacklog = advEngine.BacklogManager.Backlogs.get_Item(i);
					vector2 = sample.KLEJAIANGKL(advBacklog.MainCharacterNameText, advBacklog.Text, num);
					CIKOOGGOCHP cIKOOGGOCHP = new CIKOOGGOCHP();
					cIKOOGGOCHP.JGHOMMNALCB = i;
					cIKOOGGOCHP.KLHFEKGGHDN = new Rect(vector.x, vector.y, num, vector2.y);
					COPGNHIBFDJ.Add(cIKOOGGOCHP);
				}
				else
				{
					vector2 = sample.KLEJAIANGKL("", "......", num);
					AVGChatLoopItem aVGChatLoopItem = HECIANNKDEB();
					aVGChatLoopItem.FEFCMDCNIAL(new Rect(vector.x, vector.y, num, vector2.y));
					HICIHKPOJAE?.Invoke(aVGChatLoopItem.gameObject, i);
				}
				vector += Vector2.down * (vector2.y + component.spacing);
			}
			IIEGOFLLEDA = new HashSet<CIKOOGGOCHP>(COPGNHIBFDJ);
			Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Abs(vector.y));
			Reposition();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	private void GEHJGFDABCI()
	{
		BIDAOKJLHHC.Clear();
		HBLHKLGOKAM.Clear();
		KKKILHFMBJB.Clear();
	}
}
