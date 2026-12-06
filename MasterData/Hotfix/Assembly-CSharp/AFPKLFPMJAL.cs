using System;
using System.Collections.Generic;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFPKLFPMJAL
{
	private NodeTree FMABNOKMAFP;

	private Dictionary<uint, UIRogueTalentItem> EBKMHKFDAGF = new Dictionary<uint, UIRogueTalentItem>();

	private Action<uint> JKEHPFJFLLO;

	private uint IJDLNNKOHNI;

	private HashSet<uint> CFKIEBMHBFN = new HashSet<uint>();

	private HashSet<uint> JMGOAOPPEMJ = new HashSet<uint>();

	public const int BBDFEAJMMJH = 400;

	private const float DELDIGKKPPD = 0.4f;

	private ScrollRect CAIECOMPLCA;

	private LineMeshImage CPDPLPLCHHP;

	private ScrollListChild BPBNPJJHEKA;

	private int PJNJJOHKGHN;

	public void OBMDDMMDFFM(uint LCOENBNFJBE)
	{
		if (!FMABNOKMAFP.NodeMap.TryGetValue(LCOENBNFJBE, out var value) || value.State == NodeTree.FEOOLECBNMD.Activated)
		{
			return;
		}
		CFKIEBMHBFN.Clear();
		JMGOAOPPEMJ.Clear();
		AHADIJFKFAO.KOKNJEKOBPA(FMABNOKMAFP, LCOENBNFJBE, ref CFKIEBMHBFN, ref JMGOAOPPEMJ, AHADIJFKFAO.EIGPDLAGGJK);
		foreach (uint item in CFKIEBMHBFN)
		{
			if (EBKMHKFDAGF.TryGetValue(item, out var value2) && FMABNOKMAFP.NodeMap.TryGetValue(item, out var value3))
			{
				value2.OBOONDNMPED(value3.State);
			}
		}
		foreach (uint item2 in JMGOAOPPEMJ)
		{
			CPDPLPLCHHP?.DOJDDKKIOHO(item2, (int)FMABNOKMAFP.LineMap.get_Item(item2).State);
		}
	}

	public void FFEPMHOEBGL(NodeTree DMLAAAJAFLL)
	{
		FMABNOKMAFP = DMLAAAJAFLL;
		IJDLNNKOHNI = 0u;
		foreach (UIRogueTalentItem value in EBKMHKFDAGF.Values)
		{
			NALMLFBHNBK(value);
		}
		EBKMHKFDAGF.Clear();
		PJNJJOHKGHN = 0;
		foreach (NodeTree.Node value2 in DMLAAAJAFLL.NodeMap.Values)
		{
			UIRogueTalentItem uIRogueTalentItem = HECIANNKDEB();
			uIRogueTalentItem.gameObject.name = $"Node_{value2.Id}";
			uIRogueTalentItem.IKFEKJOELCN(value2.Position);
			uIRogueTalentItem.FNOENKPNKHI(value2.Id);
			uIRogueTalentItem.LPPAJJGAGKC(value2.State);
			uIRogueTalentItem.GHFBIPNAGJM(IMBDBDFDNLH: true);
			EBKMHKFDAGF.Add(value2.Id, uIRogueTalentItem);
			PJNJJOHKGHN = Mathf.Max(PJNJJOHKGHN, value2.Position.x);
		}
		PJNJJOHKGHN += 100;
		CAIECOMPLCA.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PJNJJOHKGHN);
		CAIECOMPLCA.content.anchoredPosition = Vector3.zero;
		CAIECOMPLCA.content.ForceUpdateRectTransforms();
		CPDPLPLCHHP?.NJOOMHGLGBB(DMLAAAJAFLL.OAMKGNLNMPP(), Vector2.right);
		CKDNEEMPJJB(0u);
	}

	public NodeTree.Node HBHPEJABANN(uint IHCHOJFOAAJ)
	{
		if (FMABNOKMAFP.NodeMap.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void FALCDMCOLAO()
	{
		if (EBKMHKFDAGF.Count > 0)
		{
			foreach (UIRogueTalentItem value in EBKMHKFDAGF.Values)
			{
				NALMLFBHNBK(value);
			}
			EBKMHKFDAGF.Clear();
		}
		IJDLNNKOHNI = 0u;
		BPBNPJJHEKA.PNIJEOPHBEE();
	}

	public void HANEFCHDJFJ(HashSet<uint> JPFCMHEDDEJ = null)
	{
		if (JPFCMHEDDEJ == null)
		{
			foreach (KeyValuePair<uint, NodeTree.Node> item in FMABNOKMAFP.NodeMap)
			{
				if (EBKMHKFDAGF.TryGetValue(item.Key, out var value))
				{
					value.LPPAJJGAGKC(item.Value.State);
				}
			}
			return;
		}
		foreach (uint item2 in JPFCMHEDDEJ)
		{
			if (FMABNOKMAFP.NodeMap.TryGetValue(item2, out var value2) && EBKMHKFDAGF.TryGetValue(item2, out var value3))
			{
				value3.LPPAJJGAGKC(value2.State);
			}
		}
	}

	public void LPGHBBNLIFA(LuaBindingNew NFOHEPHCHGM, Action<uint> CFDNLPJPICF)
	{
		CAIECOMPLCA = NFOHEPHCHGM.GMBACJEEACH<ScrollRect>("mScrollRect");
		CPDPLPLCHHP = NFOHEPHCHGM.GMBACJEEACH<LineMeshImage>("mLineMeshRender");
		BPBNPJJHEKA = NFOHEPHCHGM.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		JKEHPFJFLLO = CFDNLPJPICF;
	}

	public void MEDCBIBEOLG()
	{
		int num = int.MaxValue;
		foreach (NodeTree.Node value in FMABNOKMAFP.NodeMap.Values)
		{
			if (value.State != NodeTree.FEOOLECBNMD.Activated && value.Position.x < num)
			{
				num = value.Position.x;
			}
		}
		int num2 = (int)(CAIECOMPLCA.viewport.rect.width / 2f);
		if (num >= num2)
		{
			if ((float)num > CAIECOMPLCA.content.rect.width - (float)num2)
			{
				num = (int)(CAIECOMPLCA.content.rect.width - (float)num2);
			}
			int num3 = num - num2;
			UITweenManager.EFOMLBHKPCH(CAIECOMPLCA.content, -num3, 0.4f);
		}
	}

	public void OOBMAFNFHCM()
	{
	}

	private void AFOLDBNILBC(bool OIJLMOBCFBF, bool EPHDGMPGDKG)
	{
		float x = CAIECOMPLCA.content.anchoredPosition.x;
		if (OIJLMOBCFBF)
		{
			CAIECOMPLCA.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PJNJJOHKGHN);
			return;
		}
		CAIECOMPLCA.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PJNJJOHKGHN + 400);
		if (EPHDGMPGDKG)
		{
			UITweenManager.EFOMLBHKPCH(CAIECOMPLCA.content, x - 400f, 0.4f);
		}
	}

	private void NALMLFBHNBK(UIRogueTalentItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.GHFBIPNAGJM(IMBDBDFDNLH: true);
		OIAPNLFMIFI.GCOIBHGFMOC();
		BPBNPJJHEKA.HPHCNHJIOMP(OIAPNLFMIFI.transform);
	}

	private UIRogueTalentItem HECIANNKDEB()
	{
		Transform transform = BPBNPJJHEKA.JBJILGPFMHJ();
		UIRogueTalentItem uIRogueTalentItem = transform.GetComponent<UIRogueTalentItem>();
		if (uIRogueTalentItem == null)
		{
			uIRogueTalentItem = transform.gameObject.AddComponent<UIRogueTalentItem>();
		}
		uIRogueTalentItem.LPGHBBNLIFA(JKEHPFJFLLO);
		return uIRogueTalentItem;
	}

	public void CKDNEEMPJJB(uint LCOENBNFJBE)
	{
		if (IJDLNNKOHNI != 0 && EBKMHKFDAGF.TryGetValue(IJDLNNKOHNI, out var value))
		{
			value.GHFBIPNAGJM(IMBDBDFDNLH: true);
		}
		IJDLNNKOHNI = LCOENBNFJBE;
		if (EBKMHKFDAGF.TryGetValue(LCOENBNFJBE, out var value2))
		{
			value2.GHFBIPNAGJM(IMBDBDFDNLH: false);
			if (CAIECOMPLCA.viewport.rect.width - (value2.transform.localPosition.x + CAIECOMPLCA.content.anchoredPosition.x) < 400f)
			{
				AFOLDBNILBC(OIJLMOBCFBF: false, EPHDGMPGDKG: true);
			}
			else
			{
				AFOLDBNILBC(OIJLMOBCFBF: false, EPHDGMPGDKG: false);
			}
		}
		else
		{
			AFOLDBNILBC(OIJLMOBCFBF: true, EPHDGMPGDKG: false);
		}
	}
}
