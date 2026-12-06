using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAILJILFFBG
{
	private NodeTree FMABNOKMAFP;

	private Dictionary<uint, RogueV2TalentItem> EBKMHKFDAGF = new Dictionary<uint, RogueV2TalentItem>();

	private Action<uint> JKEHPFJFLLO;

	private uint IJDLNNKOHNI;

	private HashSet<uint> CFKIEBMHBFN = new HashSet<uint>();

	private HashSet<uint> JMGOAOPPEMJ = new HashSet<uint>();

	private const float DELDIGKKPPD = 0.4f;

	private ScrollRect CAIECOMPLCA;

	private LineMeshImage CPDPLPLCHHP;

	private LineMeshImage NAMIBCNMGBM;

	private ScrollListChild BPBNPJJHEKA;

	private int PJNJJOHKGHN;

	public NodeTree.Node HBHPEJABANN(uint IHCHOJFOAAJ)
	{
		if (FMABNOKMAFP.NodeMap.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void FFEPMHOEBGL(NodeTree DMLAAAJAFLL)
	{
		FMABNOKMAFP = DMLAAAJAFLL;
		IJDLNNKOHNI = 0u;
		foreach (RogueV2TalentItem value in EBKMHKFDAGF.Values)
		{
			NALMLFBHNBK(value);
		}
		EBKMHKFDAGF.Clear();
		PJNJJOHKGHN = 0;
		foreach (NodeTree.Node value2 in DMLAAAJAFLL.NodeMap.Values)
		{
			RogueV2TalentItem rogueV2TalentItem = HECIANNKDEB();
			rogueV2TalentItem.gameObject.name = $"Node_{value2.Id}";
			rogueV2TalentItem.IKFEKJOELCN(value2.Position);
			rogueV2TalentItem.FNOENKPNKHI(value2.Id);
			rogueV2TalentItem.LPPAJJGAGKC(value2.State);
			rogueV2TalentItem.GHFBIPNAGJM(IMBDBDFDNLH: true);
			EBKMHKFDAGF.Add(value2.Id, rogueV2TalentItem);
			PJNJJOHKGHN = Mathf.Max(PJNJJOHKGHN, value2.Position.x);
		}
		PJNJJOHKGHN += 200;
		CAIECOMPLCA.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PJNJJOHKGHN);
		CAIECOMPLCA.content.anchoredPosition = Vector3.zero;
		CAIECOMPLCA.content.ForceUpdateRectTransforms();
		CPDPLPLCHHP?.NJOOMHGLGBB(DMLAAAJAFLL.OAMKGNLNMPP(), Vector2.right);
		NAMIBCNMGBM?.NJOOMHGLGBB(DMLAAAJAFLL.OAMKGNLNMPP(), Vector2.right);
		CKDNEEMPJJB(0u);
	}

	public void LPGHBBNLIFA(LuaBindingNew NFOHEPHCHGM, Action<uint> CFDNLPJPICF)
	{
		CAIECOMPLCA = NFOHEPHCHGM.GMBACJEEACH<ScrollRect>("mScrollRect");
		CPDPLPLCHHP = NFOHEPHCHGM.GMBACJEEACH<LineMeshImage>("mLineMeshRender");
		NAMIBCNMGBM = NFOHEPHCHGM.GMBACJEEACH<LineMeshImage>("mLineMeshRender_Shadow");
		BPBNPJJHEKA = NFOHEPHCHGM.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		JKEHPFJFLLO = CFDNLPJPICF;
	}

	private RogueV2TalentItem HECIANNKDEB()
	{
		Transform transform = BPBNPJJHEKA.JBJILGPFMHJ();
		RogueV2TalentItem rogueV2TalentItem = transform.GetComponent<RogueV2TalentItem>();
		if (rogueV2TalentItem == null)
		{
			rogueV2TalentItem = transform.gameObject.AddComponent<RogueV2TalentItem>();
		}
		rogueV2TalentItem.LPGHBBNLIFA(JKEHPFJFLLO);
		return rogueV2TalentItem;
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
		}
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

	public void FALCDMCOLAO()
	{
		if (EBKMHKFDAGF.Count > 0)
		{
			foreach (RogueV2TalentItem value in EBKMHKFDAGF.Values)
			{
				NALMLFBHNBK(value);
			}
			EBKMHKFDAGF.Clear();
		}
		IJDLNNKOHNI = 0u;
		BPBNPJJHEKA.GCOIBHGFMOC();
	}

	private void NALMLFBHNBK(RogueV2TalentItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.GHFBIPNAGJM(IMBDBDFDNLH: true);
		OIAPNLFMIFI.GCOIBHGFMOC();
		BPBNPJJHEKA.HPHCNHJIOMP(OIAPNLFMIFI.transform);
	}

	public void OOBMAFNFHCM()
	{
		foreach (NodeTree.Node value2 in FMABNOKMAFP.NodeMap.Values)
		{
			if (EBKMHKFDAGF.TryGetValue(value2.Id, out var value))
			{
				value.OBOONDNMPED(value2.State);
			}
		}
		CPDPLPLCHHP?.JMEKAKGMLLA(FMABNOKMAFP.PFLGLFJMBPK());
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
}
