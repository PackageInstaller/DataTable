using System;
using System.Collections.Generic;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class MFOJJCADFLK
{
	public static void JICNEMENKGI(this ScrollRect DGDEAALIDFK, int GGJHPICOAOI)
	{
		if (DGDEAALIDFK == null)
		{
			Debug.LogError("ScrollRect未分配！");
			return;
		}
		RectTransform content = DGDEAALIDFK.content;
		int childCount = content.childCount;
		if (GGJHPICOAOI < 0 || GGJHPICOAOI >= childCount)
		{
			Debug.LogWarning($"无效的索引{GGJHPICOAOI}，有效范围0-{childCount - 1}");
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		float num = 0f;
		VerticalLayoutGroup component = content.GetComponent<VerticalLayoutGroup>();
		if (component != null)
		{
			num = component.spacing;
		}
		float num2 = 0f;
		for (int i = 0; i < GGJHPICOAOI; i++)
		{
			RectTransform rectTransform = content.GetChild(i) as RectTransform;
			num2 += rectTransform.rect.height;
			if (i < GGJHPICOAOI - 1)
			{
				num2 += num;
			}
		}
		float height = DGDEAALIDFK.viewport.rect.height;
		float height2 = content.rect.height;
		float b = Mathf.Max(0f, height2 - height);
		float y = Mathf.Min(num2, b);
		content.anchoredPosition = new Vector2(content.anchoredPosition.x, y);
	}

	public static void KIAGHBJLGBJ(this ScrollRect DGDEAALIDFK, int JFDBEBMJNEE, float MKLGCENPBKL = 0f)
	{
		if (DGDEAALIDFK == null)
		{
			Debug.LogError("ScrollRect未分配！");
		}
		else if (!(DGDEAALIDFK == null) && !(DGDEAALIDFK.content == null) && DGDEAALIDFK.content.childCount > JFDBEBMJNEE)
		{
			RectTransform content = DGDEAALIDFK.content;
			RectTransform rectTransform = content.GetChild(JFDBEBMJNEE) as RectTransform;
			float width = content.rect.width;
			float width2 = DGDEAALIDFK.viewport.rect.width;
			float num = Mathf.Clamp01((Mathf.Abs(rectTransform.localPosition.x) - width2 / 2f + rectTransform.rect.width / 2f) / (width - width2));
			DGDEAALIDFK.DOKill();
			if (MKLGCENPBKL <= 0f)
			{
				DGDEAALIDFK.horizontalNormalizedPosition = num;
			}
			else
			{
				DGDEAALIDFK.DOHorizontalNormalizedPos(num, MKLGCENPBKL).SetEase(Ease.OutCubic);
			}
		}
	}

	public static void HNHNMLLJGOI(this Component AAKDAINNPBB, ButtonEventTriggerListener.KLCLKGNOJHB FAPMMFAGJFE, uint FIKGBNBAOAI = 0u)
	{
		if (!(AAKDAINNPBB == null))
		{
			ButtonEventTriggerListener buttonEventTriggerListener = ButtonEventTriggerListener.GMBACJEEACH(AAKDAINNPBB);
			if (!(buttonEventTriggerListener == null))
			{
				buttonEventTriggerListener.onClick = FAPMMFAGJFE;
			}
		}
	}

	public static void HEBCLOINAKO<T1, T2, T3>(ref Action<T1, T2, T3> EKKHGACDHMG, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			Action<T1, T2, T3> obj = EKKHGACDHMG;
			EKKHGACDHMG = null;
			obj(CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB);
		}
		catch (Exception ex)
		{
			Debug.LogError("Invoke Action  Error:" + ex);
		}
	}

	public static void IMOPKEPAJEB(this Transform NMMILDIJDLE, GameObject CHBEHMCJIID, int CCFNJIAIHMB, Action<int, Transform> HKANOMANPEP)
	{
		if (CHBEHMCJIID == null || NMMILDIJDLE == null)
		{
			return;
		}
		int childCount = NMMILDIJDLE.childCount;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			Transform transform = null;
			transform = ((i >= childCount) ? UnityEngine.Object.Instantiate(CHBEHMCJIID, NMMILDIJDLE, worldPositionStays: false).transform : NMMILDIJDLE.transform.GetChild(i));
			transform.gameObject.SetActive(value: true);
			HKANOMANPEP.OIGDDKFNLFK(i, transform);
		}
		childCount = NMMILDIJDLE.childCount;
		for (int j = CCFNJIAIHMB; j < childCount; j++)
		{
			Transform child = NMMILDIJDLE.transform.GetChild(j);
			if (child != null)
			{
				child.gameObject.SetActive(value: false);
			}
		}
	}

	public static void HCCEIMCDAIO(this Transform NMMILDIJDLE, GameObject CHBEHMCJIID, int CCFNJIAIHMB, Action<int, Transform> PEOIGDDEBED)
	{
		if (!(CHBEHMCJIID == null) && !(NMMILDIJDLE == null))
		{
			for (int i = 0; i < CCFNJIAIHMB; i++)
			{
				Transform transform = UnityEngine.Object.Instantiate(CHBEHMCJIID, NMMILDIJDLE, worldPositionStays: false).transform;
				transform.gameObject.SetActive(value: true);
				PEOIGDDEBED(i, transform);
			}
		}
	}

	public static void KJKHOEOBEPE(this Component AAKDAINNPBB, bool JLDANEKNAAH)
	{
		if (!(AAKDAINNPBB == null) && !(AAKDAINNPBB.gameObject == null))
		{
			AAKDAINNPBB.gameObject.JMHGAPHAOEO(JLDANEKNAAH);
		}
	}

	public static void LNJEJBKEGJC<TKey, TValue>(this Dictionary<TKey, TValue> CFFDCACHDKM, ICollection<TValue> PLDNADKNAIA)
	{
		if (CFFDCACHDKM == null || PLDNADKNAIA == null)
		{
			return;
		}
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<TKey, TValue> item in CFFDCACHDKM)
		{
			PLDNADKNAIA.Add(item.Value);
		}
	}

	public static void HEBCLOINAKO<T>(ref Action<T> EKKHGACDHMG, T FEEFMPNHIOM)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			Action<T> obj = EKKHGACDHMG;
			EKKHGACDHMG = null;
			obj(FEEFMPNHIOM);
		}
		catch (Exception ex)
		{
			Debug.LogError("Invoke Action  Error:" + ex);
		}
	}

	public static void MDGLELAGDMB<TKey, TValue>(this Dictionary<TKey, TValue> CFFDCACHDKM, ICollection<TKey> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<TKey, TValue> item in CFFDCACHDKM)
		{
			PLDNADKNAIA.Add(item.Key);
		}
	}

	public static void IADCEMBKBHK(this Text AAKDAINNPBB, string FCMKJABEDAA)
	{
		if (!(AAKDAINNPBB == null) && FCMKJABEDAA != null)
		{
			AAKDAINNPBB.text = FCMKJABEDAA;
		}
	}

	public static void HEBCLOINAKO<T1, T2>(ref Action<T1, T2> EKKHGACDHMG, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			Action<T1, T2> obj = EKKHGACDHMG;
			EKKHGACDHMG = null;
			obj(CBEPKGCGNMF, AEGNOJDEGMA);
		}
		catch (Exception ex)
		{
			Debug.LogError("Invoke Action  Error:" + ex);
		}
	}

	public static T GGIKAPJFCNL<T>(this Transform OFMMBJAKPIN) where T : Component
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xF0*/;
	}

	public static bool FNGCCMMKDEK(this string EFBNCCHMFCE)
	{
		return string.IsNullOrEmpty(EFBNCCHMFCE);
	}

	public static void OIGDDKFNLFK<T1, T2>(this Action<T1, T2> EKKHGACDHMG, T1 BGHNGDJOPPC, T2 MLFAICGELIL)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG(BGHNGDJOPPC, MLFAICGELIL);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4]
			{
				"Invoke Action",
				EKKHGACDHMG.GetType(),
				" Error:",
				ex
			}));
		}
	}

	public static void KJKHOEOBEPE(this GameObject PJIBLJBPEAO, bool JLDANEKNAAH)
	{
		if (!(PJIBLJBPEAO == null))
		{
			PJIBLJBPEAO.JMHGAPHAOEO(JLDANEKNAAH);
		}
	}

	public static void OIGDDKFNLFK(this Action EKKHGACDHMG)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG();
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4]
			{
				"Invoke Action",
				EKKHGACDHMG.GetType(),
				" Error:",
				ex
			}));
		}
	}

	public static void OIGDDKFNLFK<T>(this Action<T> EKKHGACDHMG, T BLBAOLKJKLI)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG(BLBAOLKJKLI);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4]
			{
				"Invoke Action",
				EKKHGACDHMG.GetType(),
				" Error:",
				ex
			}));
		}
	}

	public static void IDHJKFFKNME(this Transform PPJGFEAOAKE, bool JLDANEKNAAH)
	{
		if (!(PPJGFEAOAKE == null))
		{
			for (int i = 0; i < PPJGFEAOAKE.childCount; i++)
			{
				PPJGFEAOAKE.GetChild(i).gameObject.SetActive(JLDANEKNAAH);
			}
		}
	}

	public static void DMDCAAIMKDO(this Image AAKDAINNPBB, Sprite IFECOKPIPNB)
	{
		if (!(AAKDAINNPBB == null) && !(IFECOKPIPNB == null))
		{
			AAKDAINNPBB.sprite = IFECOKPIPNB;
		}
	}

	public static T OEBLPCEKBCC<T>(this object BPNAMLNEDMJ, T IEMBGKKIHJK = default(T))
	{
		T result = IEMBGKKIHJK;
		if (BPNAMLNEDMJ is T)
		{
			result = (T)BPNAMLNEDMJ;
		}
		return result;
	}

	public static void OFGHPEHAJFA(this Button IGFOELMFLOP, UnityAction EKKHGACDHMG)
	{
		if (!(IGFOELMFLOP == null) && EKKHGACDHMG != null)
		{
			IGFOELMFLOP.onClick.RemoveAllListeners();
			IGFOELMFLOP.onClick.AddListener(EKKHGACDHMG);
		}
	}

	public static void JHNNNLBOLAI(this Toggle BNPBMFCMPDL, UnityAction<bool> EKKHGACDHMG)
	{
		if (!(BNPBMFCMPDL == null) && EKKHGACDHMG != null)
		{
			BNPBMFCMPDL.onValueChanged.RemoveAllListeners();
			BNPBMFCMPDL.onValueChanged.AddListener(EKKHGACDHMG);
		}
	}

	public static string LDCKJACLBFO(this string EFBNCCHMFCE, params object[] FJOHFBDLKDH)
	{
		if (string.IsNullOrEmpty(EFBNCCHMFCE))
		{
			return string.Empty;
		}
		string result = string.Empty;
		try
		{
			result = string.Format(EFBNCCHMFCE, FJOHFBDLKDH);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("String.Format Error:" + ex);
		}
		return result;
	}

	public static void EJIOKCJNFOL(this Component AAKDAINNPBB, bool JMIBAFKJDJF)
	{
		if (!(AAKDAINNPBB == null) && !(AAKDAINNPBB.gameObject == null))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(AAKDAINNPBB.gameObject, JMIBAFKJDJF);
		}
	}

	public static T PIDHLKAKPIE<T>(this IList<T> BPNAMLNEDMJ, int JFDBEBMJNEE, T IEMBGKKIHJK = default(T), bool EDAIPNMLICD = false)
	{
		if (BPNAMLNEDMJ == null)
		{
			if (EDAIPNMLICD)
			{
				Debug.LogError("异常，数组为空");
			}
			return IEMBGKKIHJK;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BPNAMLNEDMJ.Count)
		{
			if (EDAIPNMLICD)
			{
				Debug.LogError("异常，数组越界，Index：" + JFDBEBMJNEE);
			}
			return IEMBGKKIHJK;
		}
		return BPNAMLNEDMJ.get_Item(JFDBEBMJNEE);
	}

	public static void IMOPKEPAJEB(this ScrollListChild FPOBJFHKGJI, int CCFNJIAIHMB, Action<int, Transform> HKANOMANPEP)
	{
		if (!(FPOBJFHKGJI == null) && !(FPOBJFHKGJI.childItem == null))
		{
			FPOBJFHKGJI.transform.IMOPKEPAJEB(FPOBJFHKGJI.childItem.gameObject, CCFNJIAIHMB, HKANOMANPEP);
		}
	}

	public static T NLMIEIHDCEE<T>(this IList<T> BPNAMLNEDMJ, int JFDBEBMJNEE, T IEMBGKKIHJK = default(T))
	{
		if (BPNAMLNEDMJ == null)
		{
			return IEMBGKKIHJK;
		}
		if (JFDBEBMJNEE < 0)
		{
			JFDBEBMJNEE = BPNAMLNEDMJ.Count + JFDBEBMJNEE;
		}
		return BPNAMLNEDMJ.PIDHLKAKPIE(JFDBEBMJNEE, IEMBGKKIHJK);
	}

	public static void HEBCLOINAKO(ref Action EKKHGACDHMG)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			Action obj = EKKHGACDHMG;
			EKKHGACDHMG = null;
			obj();
		}
		catch (Exception ex)
		{
			Debug.LogError("Invoke Action Error:" + ex);
		}
	}

	public static string CHIIFMPADAL(this int KFHKDLHKMLC, params object[] FJOHFBDLKDH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 13;
		/*Error near IL_0004: Unknown opcode: 0xA9*/;
	}

	public static void NOKAKOLECDM(this Image AAKDAINNPBB, Sprite IFECOKPIPNB)
	{
		if (!(AAKDAINNPBB == null))
		{
			AAKDAINNPBB.sprite = IFECOKPIPNB;
		}
	}

	public static string CHIIFMPADAL(this int KFHKDLHKMLC)
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
	}

	public static void OIGDDKFNLFK<T1, T2, T3>(this Action<T1, T2, T3> EKKHGACDHMG, T1 BGHNGDJOPPC, T2 MLFAICGELIL, T3 MOJFFFDCIOM)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG(BGHNGDJOPPC, MLFAICGELIL, MOJFFFDCIOM);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4]
			{
				"Invoke Action",
				EKKHGACDHMG.GetType(),
				" Error:",
				ex
			}));
		}
	}
}
