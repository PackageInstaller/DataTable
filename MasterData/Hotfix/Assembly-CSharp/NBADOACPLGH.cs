using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using UI.UIGizmos.uHyperTextExtensions;
using UI.UIGizmos.uHyperTextExtensions.FloatingDialog;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class NBADOACPLGH : Singleton<NBADOACPLGH>
{
	[Serializable]
	public class SimpleHyperText
	{
		public string Name;

		public string Desc;

		public SimpleHyperText()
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

	private GameObject JBLHPLNIPJE;

	private Image CHKPMHCEEPP;

	private UIRichText IEOOPLPIGKL;

	private IDisposable BEBMPBPCIFA;

	private FloatingDialog OMFOLOLEABB;

	private Action OAOGDPFIIHN;

	public const string NLEONEDMGNK = "Sp:";

	private static readonly Dictionary<char, string> CIJCPMCOHIA = new Dictionary<char, string>
	{
		['n'] = "f26c1c",
		['o'] = "3487e0",
		['f'] = "e67129",
		['w'] = "2caadb",
		['p'] = "8679e8",
		['e'] = "d4ae08",
		['i'] = "42cce0"
	};

	private static readonly Regex CMBPIOGBHLN = new Regex("<([nowfeip])<([^>]*)>>");

	public GameObject LBBOPFLCDCC
	{
		get
		{
			if (null == JBLHPLNIPJE)
			{
				GameObject original = Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("SymbolTextBG.prefab");
				JBLHPLNIPJE = UnityEngine.Object.Instantiate(original);
				AJLKBBEGDIH();
			}
			return JBLHPLNIPJE;
		}
	}

	public Image MAEOAGANJCJ
	{
		get
		{
			if (null == CHKPMHCEEPP)
			{
				CHKPMHCEEPP = LBBOPFLCDCC.GetComponent<Image>();
			}
			return CHKPMHCEEPP;
		}
	}

	public FloatingDialog IJJNOBMCEMN
	{
		get
		{
			if (null == OMFOLOLEABB)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
				if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == LODPNJFOIBN.UIComHyperlinkDialog.GetHashCode())
				{
					MNNIEEPKAOI mNNIEEPKAOI = (MNNIEEPKAOI)mCCHHLJGDBF;
					OMFOLOLEABB = mNNIEEPKAOI.CEOKPKOGKDO;
				}
			}
			return OMFOLOLEABB;
		}
	}

	public Action HGOGABNMONM => OAOGDPFIIHN;

	public void AJLKBBEGDIH(int NFAKFEOMEID = 0)
	{
		KOOODOBOGBA.CEPFGOGEGON cEPFGOGEGON = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.HyperTextRoot);
		if (cEPFGOGEGON != null)
		{
			LBBOPFLCDCC.transform.SetParent(cEPFGOGEGON.FCAFBHNFJAB.transform, worldPositionStays: false);
			MAEOAGANJCJ.rectTransform.anchoredPosition = new Vector2(-1000f, -1000f);
		}
	}

	public void GDEJLDJCEEE(Action DLJKPNMCPLJ)
	{
		OAOGDPFIIHN = DLJKPNMCPLJ;
	}

	public void JIOCMLOKJCE(MNNIEEPKAOI.ICNGDIJOFHK BLBAOLKJKLI, KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(NLNIODAMACF);
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != LODPNJFOIBN.UIComHyperlinkDialog.GetHashCode())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComHyperlinkDialog, BLBAOLKJKLI, 0u, NLNIODAMACF);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1480u, null, BLBAOLKJKLI);
		}
	}

	private void NPMJGPFFMCM(RectTransform EHCDOFJGPGF, Rect ODKMBEEDKME)
	{
		if (!(default(Rect) == ODKMBEEDKME))
		{
			MAEOAGANJCJ.rectTransform.sizeDelta = ODKMBEEDKME.size;
			Vector3 position = CEDGOPJDDFK(EHCDOFJGPGF, ODKMBEEDKME);
			MAEOAGANJCJ.rectTransform.position = position;
			MAEOAGANJCJ.rectTransform.eulerAngles = Vector3.zero;
			MAEOAGANJCJ.rectTransform.localScale = Vector3.one;
		}
	}

	public static string PKCOEJBDAGC(string NOHENMBMNGM, string LCHEENAAGGA, string LOFOELMBDBM, string CKDEHPPKOEB)
	{
		string result = "";
		string format = "<keyword={1}>{0}</keyword>";
		SimpleHyperText bPNAMLNEDMJ = new SimpleHyperText
		{
			Name = LOFOELMBDBM,
			Desc = CKDEHPPKOEB
		};
		try
		{
			string text = Convert.ToBase64String(CIGNDCKJLMF.EEILOPOLBKL(bPNAMLNEDMJ));
			string arg = "Sp:" + text;
			result = string.Format(NOHENMBMNGM.Replace(LCHEENAAGGA, "{0}"), string.Format(format, LOFOELMBDBM, arg));
		}
		catch (Exception value)
		{
			Debug.LogError("[UIRichTextHyper] 超链接文本转换出错");
			Console.WriteLine(value);
		}
		return result;
	}

	public static string BGKJEOKCGDO(string CKDEHPPKOEB)
	{
		if (string.IsNullOrEmpty(CKDEHPPKOEB))
		{
			return CKDEHPPKOEB;
		}
		return CMBPIOGBHLN.Replace(CKDEHPPKOEB, (Match m) => "<color=#" + CIJCPMCOHIA.get_Item(m.Groups.get_Item(1).Value.get_Chars(0)) + ">" + m.Groups.get_Item(2).Value + "</color>");
	}

	public void CGNKKJKGCNG(UIRichText HKPNBHMCGCC, Rect ODKMBEEDKME)
	{
		if (null == HKPNBHMCGCC)
		{
			return;
		}
		IEOOPLPIGKL = HKPNBHMCGCC;
		Transform parent = HKPNBHMCGCC.transform.parent;
		if (!(null == parent))
		{
			if (LBBOPFLCDCC.transform.parent != parent)
			{
				int siblingIndex = HKPNBHMCGCC.transform.GetSiblingIndex();
				LBBOPFLCDCC.transform.SetParent(parent);
				LBBOPFLCDCC.transform.SetSiblingIndex(siblingIndex);
			}
			RectTransform component = HKPNBHMCGCC.GetComponent<RectTransform>();
			NPMJGPFFMCM(component, ODKMBEEDKME);
			BEBMPBPCIFA?.Dispose();
			BEBMPBPCIFA = Observable.Empty<int>().TakeUntilDestroy(HKPNBHMCGCC.gameObject).Subscribe(AJLKBBEGDIH);
		}
	}

	public Vector3 CEDGOPJDDFK(RectTransform EHCDOFJGPGF, Rect ODKMBEEDKME)
	{
		RectTransform component = EHCDOFJGPGF.GetComponent<RectTransform>();
		Rect rect = component.rect;
		Vector2 vector = new Vector2(ODKMBEEDKME.position.x + rect.position.x, ODKMBEEDKME.position.y + rect.position.y);
		vector.x += component.pivot.x * component.rect.width;
		vector.y += component.pivot.y * component.rect.height + MAEOAGANJCJ.rectTransform.pivot.y * ODKMBEEDKME.size.y;
		return component.TransformPoint(vector);
	}

	public void MKHHAAMADHL(MNNIEEPKAOI.ICNGDIJOFHK BLBAOLKJKLI, KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(NLNIODAMACF);
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == LODPNJFOIBN.UIComHyperlinkDialog.GetHashCode())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComHyperlinkDialog);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComHyperlinkDialog, BLBAOLKJKLI, 0u, NLNIODAMACF);
	}
}
