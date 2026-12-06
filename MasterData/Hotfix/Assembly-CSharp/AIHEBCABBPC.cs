using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

internal sealed class AIHEBCABBPC : IDisposable
{
	private sealed class JCFMILOAGBO
	{
		internal int JGHOMMNALCB;

		internal int PHOAEDEJBAD;

		internal BOIMMELAFPE MFAEDABLJDB;

		internal BagVirtualSlotItem MMBJPNLJEAN;

		internal CanvasGroup NKOIBOADELJ;

		internal float PHKAJCOCOMH;

		internal bool IHDNGAIKIFO;

		public JCFMILOAGBO()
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

	[CompilerGenerated]
	private sealed class MIHALACFBKF
	{
		public AIHEBCABBPC _003C_003E4__this;

		public LoopGridViewItem item;

		internal void NICLHEEMAID()
		{
			_003C_003E4__this.GCOIBHGFMOC(item);
		}

		public MIHALACFBKF()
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

	private readonly SuperGridScrollerController LBMHMAJPAPD;

	private readonly LoopGridView PKKMKGCIFHD;

	private readonly ScrollRect HJKHFGONFPN;

	private readonly ScrollListChild FDIEKLICBPK;

	private readonly GridLayoutGroup AIFEGFNAIOI;

	private readonly LayoutElement HBALGIGIEFA;

	private readonly bool GPPDPEOLPBK;

	private readonly bool NIPKGCDFAHK;

	private readonly float OACKOHJKHJI;

	private readonly float FOFBBEALAAA;

	private readonly float OOJKPJPKAOB;

	private readonly float EHBPDNIDJIB;

	private readonly JJDOKEJBKHO DNCPDCJEAIG;

	private readonly Action<int, BOIMMELAFPE> NOAGMBDKLDL;

	private readonly Action<int, BOIMMELAFPE> LAEBJJLMGHE;

	private readonly Action DIBCIDBKGCL;

	private readonly Dictionary<LoopGridViewItem, JCFMILOAGBO> KOGOKBBHJBM = new Dictionary<LoopGridViewItem, JCFMILOAGBO>();

	private readonly BagVirtualSlotLayout JEPDLOMNPLH;

	private readonly BagVirtualItemSource CCIDEKENFCB;

	private bool DFLHPFILIPB;

	private bool JFODJPCLAHM;

	private bool BIFFHGNGPOA = true;

	private int NKECONKLHPB;

	private int LHIKAMHPLIC;

	private int FHJMIEDIEDC = -1;

	private int NDFPCJIAFKL;

	private int FFGGGPOHPGJ = -1;

	private Vector2 CAPHLKDDNJA;

	private Vector2 FPANKKHPKHM;

	private Vector2 OGPPJBGOHKC;

	private Vector2 PJNJJOHKGHN;

	internal ScrollListChild CGEIPFNNNGC => FDIEKLICBPK;

	private RectTransform IBMBJBBKDIA
	{
		get
		{
			if (!(HJKHFGONFPN.viewport != null))
			{
				return (RectTransform)HJKHFGONFPN.transform;
			}
			return HJKHFGONFPN.viewport;
		}
	}

	private void ONNEBMLCPAN()
	{
		foreach (LoopGridViewItem item in new List<LoopGridViewItem>(KOGOKBBHJBM.Keys))
		{
			GCOIBHGFMOC(item);
		}
	}

	private Transform EGNHHKGAPCB(int JFDBEBMJNEE)
	{
		if (DFLHPFILIPB || JFODJPCLAHM || BIFFHGNGPOA || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NKECONKLHPB)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = PKKMKGCIFHD.HLGHJGFADJB(JFDBEBMJNEE);
		if (loopGridViewItem == null || !KOGOKBBHJBM.TryGetValue(loopGridViewItem, out var value) || value.JGHOMMNALCB != JFDBEBMJNEE || value.MFAEDABLJDB == null || value.PHOAEDEJBAD != LHIKAMHPLIC)
		{
			return null;
		}
		return loopGridViewItem.transform;
	}

	private Vector2 HPPKDJBCCNN()
	{
		RectTransform rectTransform = (RectTransform)FDIEKLICBPK.transform;
		RectTransform content = HJKHFGONFPN.content;
		Vector3 a = new Vector3(rectTransform.rect.xMin, rectTransform.rect.yMax);
		Transform transform = rectTransform;
		while (transform != content)
		{
			a = transform.localPosition + transform.localRotation * Vector3.Scale(a, transform.localScale);
			transform = transform.parent;
		}
		return new Vector2(a.x - content.rect.xMin, content.rect.yMax - a.y);
	}

	public void Dispose()
	{
		if (!DFLHPFILIPB)
		{
			DFLHPFILIPB = true;
			if (CCIDEKENFCB != null)
			{
				CCIDEKENFCB.NIJCKENBIHJ(EGNHHKGAPCB);
			}
			if (JEPDLOMNPLH != null)
			{
				JEPDLOMNPLH.BLJPNBFNBPB = null;
				JEPDLOMNPLH.DKJIFDOOJIO = null;
				JEPDLOMNPLH.GCOIBHGFMOC = null;
			}
			if (LBMHMAJPAPD != null && PKKMKGCIFHD != null)
			{
				LBMHMAJPAPD.PLPAJEHLGFB = null;
				LBMHMAJPAPD.FNDPOPNPFMI = null;
				GDHGEHKFAAH();
				LBMHMAJPAPD.enabled = false;
				PKKMKGCIFHD.enabled = false;
			}
			ONNEBMLCPAN();
			if (HBALGIGIEFA != null)
			{
				HBALGIGIEFA.minHeight = OACKOHJKHJI;
				HBALGIGIEFA.preferredHeight = FOFBBEALAAA;
				HBALGIGIEFA.minWidth = OOJKPJPKAOB;
				HBALGIGIEFA.preferredWidth = EHBPDNIDJIB;
				HBALGIGIEFA.enabled = NIPKGCDFAHK;
			}
			if (AIFEGFNAIOI != null)
			{
				AIFEGFNAIOI.enabled = GPPDPEOLPBK;
			}
		}
	}

	private void DGOLMOABFBC()
	{
		RectTransform content = HJKHFGONFPN.content;
		RectTransform rectTransform = (RectTransform)FDIEKLICBPK.transform;
		Vector2 anchoredPosition = content.anchoredPosition;
		bool vertical = HJKHFGONFPN.vertical;
		try
		{
			HJKHFGONFPN.vertical = true;
			for (int i = 0; i < 2; i++)
			{
				int num = ALMGGLDEKLN(rectTransform.rect.width);
				int num2 = Mathf.CeilToInt((float)NKECONKLHPB / (float)num);
				int num3 = ((AIFEGFNAIOI.constraint != GridLayoutGroup.Constraint.FixedColumnCount) ? 1 : num);
				int num4 = ((AIFEGFNAIOI.constraint == GridLayoutGroup.Constraint.FixedColumnCount) ? num : Mathf.CeilToInt(Mathf.Sqrt(NKECONKLHPB)));
				HBALGIGIEFA.minWidth = (float)AIFEGFNAIOI.padding.horizontal + (float)num3 * (AIFEGFNAIOI.cellSize.x + AIFEGFNAIOI.spacing.x) - AIFEGFNAIOI.spacing.x;
				HBALGIGIEFA.preferredWidth = (float)AIFEGFNAIOI.padding.horizontal + (float)num4 * (AIFEGFNAIOI.cellSize.x + AIFEGFNAIOI.spacing.x) - AIFEGFNAIOI.spacing.x;
				HBALGIGIEFA.preferredHeight = Mathf.Max(0f, (float)AIFEGFNAIOI.padding.vertical + (float)num2 * (AIFEGFNAIOI.cellSize.y + AIFEGFNAIOI.spacing.y) - AIFEGFNAIOI.spacing.y);
				HBALGIGIEFA.minHeight = HBALGIGIEFA.preferredHeight;
				LayoutRebuilder.ForceRebuildLayoutImmediate(content);
				if (ALMGGLDEKLN(rectTransform.rect.width) == num)
				{
					break;
				}
			}
			Vector2 vector = HPPKDJBCCNN();
			int num5 = ALMGGLDEKLN(rectTransform.rect.width);
			int num6 = Mathf.Min(num5, NKECONKLHPB);
			float num7 = (float)num6 * AIFEGFNAIOI.cellSize.x + (float)Mathf.Max(0, num6 - 1) * AIFEGFNAIOI.spacing.x;
			float num8 = rectTransform.rect.width - (float)AIFEGFNAIOI.padding.horizontal - num7;
			int num9 = (int)AIFEGFNAIOI.childAlignment % 3;
			float f = vector.x + (float)AIFEGFNAIOI.padding.left + num9 switch
			{
				2 => num8, 
				1 => num8 * 0.5f, 
				_ => 0f, 
			};
			float num10 = (float)Mathf.CeilToInt((float)NKECONKLHPB / (float)num5) * (AIFEGFNAIOI.cellSize.y + AIFEGFNAIOI.spacing.y) - AIFEGFNAIOI.spacing.y;
			float num11 = rectTransform.rect.height - (float)AIFEGFNAIOI.padding.vertical - num10;
			int num12 = (int)AIFEGFNAIOI.childAlignment / 3;
			int num13 = Mathf.RoundToInt(vector.y + (float)AIFEGFNAIOI.padding.top + num11 * (float)num12 * 0.5f);
			float height = content.rect.height;
			PKKMKGCIFHD.CDLFEPGLAAM = false;
			PKKMKGCIFHD.EADEJGFFEEP(AIFEGFNAIOI.cellSize);
			PKKMKGCIFHD.CFKIAOEMANO(AIFEGFNAIOI.spacing);
			PKKMKGCIFHD.ALKGFNAALIH(JGAHDHCBCNN.ColumnCountFixed, num5);
			int num14 = Mathf.RoundToInt(f);
			int num15 = Mathf.RoundToInt(height - (float)num13 - num10);
			RectOffset rectOffset = PKKMKGCIFHD.HHNFJCNFFPH;
			if (rectOffset.left != num14 || rectOffset.right != 0 || rectOffset.top != num13 || rectOffset.bottom != num15)
			{
				PKKMKGCIFHD.LBKKLGOIBIJ(new RectOffset(num14, 0, num13, num15));
			}
			LBMHMAJPAPD.FHFAPLPACHG(NKECONKLHPB);
			content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
			content.anchoredPosition = anchoredPosition;
			PKKMKGCIFHD.BBONMMKJFDF();
			PKKMKGCIFHD.KGOFIEMJPIF();
			PKKMKGCIFHD.PPDODOFJIEF();
			FPANKKHPKHM = rectTransform.rect.size;
			OGPPJBGOHKC = HPPKDJBCCNN();
			PJNJJOHKGHN = content.rect.size;
			CAPHLKDDNJA = IBMBJBBKDIA.rect.size;
			BIFFHGNGPOA = false;
		}
		finally
		{
			HJKHFGONFPN.vertical = vertical;
		}
		DIBCIDBKGCL?.Invoke();
	}

	private void DCHDEFKPGAG()
	{
		if (DFLHPFILIPB || JFODJPCLAHM)
		{
			return;
		}
		JFODJPCLAHM = true;
		try
		{
			if (!FDIEKLICBPK.gameObject.activeInHierarchy)
			{
				GDHGEHKFAAH();
				ONNEBMLCPAN();
				BIFFHGNGPOA = true;
				return;
			}
			if (BIFFHGNGPOA || MIDDGDDHKLJ())
			{
				DGOLMOABFBC();
			}
			PKKMKGCIFHD.GIOGKEGPCDN();
			PKKMKGCIFHD.LMGJJOJDDCJ();
			foreach (JCFMILOAGBO value in KOGOKBBHJBM.Values)
			{
				if (value.MFAEDABLJDB == null)
				{
					if (ABGJGMHBLAK())
					{
						value.MFAEDABLJDB = new BOIMMELAFPE(value.MMBJPNLJEAN.transform, DNCPDCJEAIG);
						value.PHOAEDEJBAD = LHIKAMHPLIC;
						NOAGMBDKLDL(value.JGHOMMNALCB, value.MFAEDABLJDB);
						CFBDPDHDNGE(value);
					}
				}
				else if (value.PHOAEDEJBAD != LHIKAMHPLIC)
				{
					value.PHOAEDEJBAD = LHIKAMHPLIC;
					NOAGMBDKLDL(value.JGHOMMNALCB, value.MFAEDABLJDB);
				}
			}
		}
		finally
		{
			JFODJPCLAHM = false;
		}
		if (FFGGGPOHPGJ >= 0)
		{
			int fFGGGPOHPGJ = FFGGGPOHPGJ;
			FFGGGPOHPGJ = -1;
			HBCPCMCHKAA(fFGGGPOHPGJ);
		}
	}

	private int ALMGGLDEKLN(float FGCMPAFPBJP)
	{
		if (AIFEGFNAIOI.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			return Mathf.Max(1, AIFEGFNAIOI.constraintCount);
		}
		return Mathf.Max(1, Mathf.FloorToInt((FGCMPAFPBJP - (float)AIFEGFNAIOI.padding.horizontal + AIFEGFNAIOI.spacing.x + 0.001f) / Mathf.Max(1f, AIFEGFNAIOI.cellSize.x + AIFEGFNAIOI.spacing.x)));
	}

	private void MNCDGGGKNPH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		MIHALACFBKF CS_0024_003C_003E8__locals10 = new MIHALACFBKF();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.item = OIAPNLFMIFI;
		if (!DFLHPFILIPB)
		{
			GCOIBHGFMOC(CS_0024_003C_003E8__locals10.item);
			BagVirtualSlotItem bagVirtualSlotItem = CS_0024_003C_003E8__locals10.item.GetComponent<BagVirtualSlotItem>();
			if (bagVirtualSlotItem == null)
			{
				bagVirtualSlotItem = CS_0024_003C_003E8__locals10.item.gameObject.AddComponent<BagVirtualSlotItem>();
			}
			bagVirtualSlotItem.BDLCFMBLHMN = AIFEGFNAIOI.spacing;
			JCFMILOAGBO jCFMILOAGBO = new JCFMILOAGBO
			{
				JGHOMMNALCB = JFDBEBMJNEE,
				PHOAEDEJBAD = LHIKAMHPLIC,
				MMBJPNLJEAN = bagVirtualSlotItem
			};
			jCFMILOAGBO.NKOIBOADELJ = CS_0024_003C_003E8__locals10.item.GetComponent<CanvasGroup>();
			if (jCFMILOAGBO.NKOIBOADELJ == null)
			{
				jCFMILOAGBO.NKOIBOADELJ = CS_0024_003C_003E8__locals10.item.gameObject.AddComponent<CanvasGroup>();
			}
			jCFMILOAGBO.PHKAJCOCOMH = jCFMILOAGBO.NKOIBOADELJ.alpha;
			jCFMILOAGBO.IHDNGAIKIFO = jCFMILOAGBO.NKOIBOADELJ.blocksRaycasts;
			jCFMILOAGBO.NKOIBOADELJ.alpha = 0f;
			jCFMILOAGBO.NKOIBOADELJ.blocksRaycasts = false;
			KOGOKBBHJBM.set_Item(CS_0024_003C_003E8__locals10.item, jCFMILOAGBO);
			bagVirtualSlotItem.OELILGKNGBI = () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.GCOIBHGFMOC(CS_0024_003C_003E8__locals10.item);
			};
		}
	}

	private static void CFBDPDHDNGE(JCFMILOAGBO NFOHEPHCHGM)
	{
		if (!(NFOHEPHCHGM.NKOIBOADELJ == null))
		{
			NFOHEPHCHGM.NKOIBOADELJ.alpha = NFOHEPHCHGM.PHKAJCOCOMH;
			NFOHEPHCHGM.NKOIBOADELJ.blocksRaycasts = NFOHEPHCHGM.IHDNGAIKIFO;
		}
	}

	private bool MIDDGDDHKLJ()
	{
		if (!((IBMBJBBKDIA.rect.size - CAPHLKDDNJA).sqrMagnitude > 0.01f) && !((((RectTransform)FDIEKLICBPK.transform).rect.size - FPANKKHPKHM).sqrMagnitude > 0.01f) && !((HPPKDJBCCNN() - OGPPJBGOHKC).sqrMagnitude > 0.01f))
		{
			return (HJKHFGONFPN.content.rect.size - PJNJJOHKGHN).sqrMagnitude > 0.01f;
		}
		return true;
	}

	private void GCOIBHGFMOC(LoopGridViewItem OIAPNLFMIFI)
	{
		if (KOGOKBBHJBM.TryGetValue(OIAPNLFMIFI, out var value))
		{
			KOGOKBBHJBM.Remove(OIAPNLFMIFI);
			if (value.MMBJPNLJEAN != null)
			{
				value.MMBJPNLJEAN.OELILGKNGBI = null;
			}
			CFBDPDHDNGE(value);
			if (value.MFAEDABLJDB != null)
			{
				LAEBJJLMGHE(value.JGHOMMNALCB, value.MFAEDABLJDB);
				value.MFAEDABLJDB.MHEEICBDOEE();
			}
		}
	}

	internal void DKJIFDOOJIO()
	{
		if (!DFLHPFILIPB)
		{
			BIFFHGNGPOA = true;
			DCHDEFKPGAG();
		}
	}

	internal void OOBMAFNFHCM(int CCFNJIAIHMB, bool DBBNKDDFAOC = true)
	{
		if (!DFLHPFILIPB)
		{
			CCFNJIAIHMB = Mathf.Max(0, CCFNJIAIHMB);
			if (NKECONKLHPB != CCFNJIAIHMB)
			{
				NKECONKLHPB = CCFNJIAIHMB;
				BIFFHGNGPOA = true;
			}
			LHIKAMHPLIC++;
			if (DBBNKDDFAOC)
			{
				DCHDEFKPGAG();
			}
		}
	}

	private void PHECCBDIBMK(LoopGridViewItem OIAPNLFMIFI)
	{
		LayoutElement layoutElement = OIAPNLFMIFI.GetComponent<LayoutElement>();
		if (layoutElement == null)
		{
			layoutElement = OIAPNLFMIFI.gameObject.AddComponent<LayoutElement>();
		}
		layoutElement.ignoreLayout = true;
		layoutElement.enabled = true;
	}

	private bool ABGJGMHBLAK()
	{
		if (DFLHPFILIPB || !FDIEKLICBPK.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (FHJMIEDIEDC != Time.frameCount)
		{
			FHJMIEDIEDC = Time.frameCount;
			NDFPCJIAFKL = 0;
		}
		if (NDFPCJIAFKL >= 8)
		{
			return false;
		}
		NDFPCJIAFKL++;
		return true;
	}

	internal static AIHEBCABBPC CPHAJOBJLKL(ScrollListChild NFKHNKCGMMP, JJDOKEJBKHO AGFOOEIJDHF, Action<int, BOIMMELAFPE> DILPHDJAIMG, Action<int, BOIMMELAFPE> MMBHNNOPFIP, Action GOLFFOFAPNI = null)
	{
		if (NFKHNKCGMMP == null || NFKHNKCGMMP.childItem == null)
		{
			return null;
		}
		ScrollRect scrollRect = NCGOPKDBLGJ.DGOCNHCLOMA(NFKHNKCGMMP.transform);
		GridLayoutGroup component = NFKHNKCGMMP.GetComponent<GridLayoutGroup>();
		if (scrollRect == null || scrollRect.content == null || scrollRect.horizontal || component == null || !component.enabled || component.controlChild || component.startAxis != GridLayoutGroup.Axis.Horizontal || component.startCorner != GridLayoutGroup.Corner.UpperLeft || component.constraint == GridLayoutGroup.Constraint.FixedRowCount || component.cellSize.x <= 0f || component.cellSize.y <= 0f || !NFKHNKCGMMP.transform.IsChildOf(scrollRect.content))
		{
			return null;
		}
		BagVirtualSlotLayout component2 = scrollRect.content.GetComponent<BagVirtualSlotLayout>();
		SuperGridScrollerController component3 = scrollRect.GetComponent<SuperGridScrollerController>();
		if (component2 != null && component2.DKJIFDOOJIO != null)
		{
			return null;
		}
		if (component3 != null && (component2 == null || component2.KENCAHHFCJN != component3))
		{
			return null;
		}
		if (component3 == null && scrollRect.GetComponent<LoopGridView>() != null)
		{
			return null;
		}
		NAAEKJCOIAI component4 = scrollRect.content.GetComponent<NAAEKJCOIAI>();
		if (component4 != null && component4 != component2)
		{
			return null;
		}
		if (component2 != null && component2.BJPHPFFLPPA != NFKHNKCGMMP.BJPHPFFLPPA)
		{
			return null;
		}
		return new AIHEBCABBPC(NFKHNKCGMMP, scrollRect, component, AGFOOEIJDHF, DILPHDJAIMG, MMBHNNOPFIP, GOLFFOFAPNI);
	}

	private void GDHGEHKFAAH()
	{
		if (!(LBMHMAJPAPD == null) && !(PKKMKGCIFHD == null) && !(HJKHFGONFPN == null) && !(HJKHFGONFPN.content == null) && PKKMKGCIFHD.OKNMDDOCCPI != 0)
		{
			RectTransform content = HJKHFGONFPN.content;
			Vector2 sizeDelta = content.sizeDelta;
			Vector2 anchoredPosition = content.anchoredPosition;
			LBMHMAJPAPD.FHFAPLPACHG(0);
			content.sizeDelta = sizeDelta;
			content.anchoredPosition = anchoredPosition;
		}
	}

	internal void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		if (DFLHPFILIPB)
		{
			return;
		}
		foreach (JCFMILOAGBO value in KOGOKBBHJBM.Values)
		{
			if (value.JGHOMMNALCB == JFDBEBMJNEE)
			{
				value.PHOAEDEJBAD = LHIKAMHPLIC - 1;
				break;
			}
		}
		DCHDEFKPGAG();
	}

	private AIHEBCABBPC(ScrollListChild NFKHNKCGMMP, ScrollRect AMDGDGHALIG, GridLayoutGroup JCMPGFFGENB, JJDOKEJBKHO AGFOOEIJDHF, Action<int, BOIMMELAFPE> DILPHDJAIMG, Action<int, BOIMMELAFPE> MMBHNNOPFIP, Action GOLFFOFAPNI)
	{
		FDIEKLICBPK = NFKHNKCGMMP;
		HJKHFGONFPN = AMDGDGHALIG;
		AIFEGFNAIOI = JCMPGFFGENB;
		DNCPDCJEAIG = AGFOOEIJDHF;
		NOAGMBDKLDL = DILPHDJAIMG;
		LAEBJJLMGHE = MMBHNNOPFIP;
		DIBCIDBKGCL = GOLFFOFAPNI;
		GPPDPEOLPBK = JCMPGFFGENB.enabled;
		HBALGIGIEFA = NFKHNKCGMMP.GetComponent<LayoutElement>();
		if (HBALGIGIEFA == null)
		{
			HBALGIGIEFA = NFKHNKCGMMP.gameObject.AddComponent<LayoutElement>();
			HBALGIGIEFA.enabled = false;
		}
		NIPKGCDFAHK = HBALGIGIEFA.enabled;
		OACKOHJKHJI = HBALGIGIEFA.minHeight;
		FOFBBEALAAA = HBALGIGIEFA.preferredHeight;
		OOJKPJPKAOB = HBALGIGIEFA.minWidth;
		EHBPDNIDJIB = HBALGIGIEFA.preferredWidth;
		JEPDLOMNPLH = AMDGDGHALIG.content.GetComponent<BagVirtualSlotLayout>();
		if (JEPDLOMNPLH == null)
		{
			JEPDLOMNPLH = AMDGDGHALIG.content.gameObject.AddComponent<BagVirtualSlotLayout>();
		}
		JEPDLOMNPLH.IIHONMJGNGD = NFKHNKCGMMP.BJPHPFFLPPA;
		LBMHMAJPAPD = JEPDLOMNPLH.KENCAHHFCJN;
		if (LBMHMAJPAPD == null)
		{
			LayoutGroup component = AMDGDGHALIG.content.GetComponent<LayoutGroup>();
			ContentSizeFitter component2 = AMDGDGHALIG.content.GetComponent<ContentSizeFitter>();
			bool enabled = component != null && component.enabled;
			bool enabled2 = component2 != null && component2.enabled;
			Vector2 sizeDelta = AMDGDGHALIG.content.sizeDelta;
			Vector2 anchoredPosition = AMDGDGHALIG.content.anchoredPosition;
			LoopGridView loopGridView = AMDGDGHALIG.gameObject.AddComponent<LoopGridView>();
			loopGridView.PBOBPOPLJPO();
			loopGridView.NNMEHCHAHPN = JCMPGFFGENB.cellSize;
			loopGridView.EOOHFOPAMBG = JCMPGFFGENB.spacing;
			LBMHMAJPAPD = AMDGDGHALIG.gameObject.AddComponent<SuperGridScrollerController>();
			LBMHMAJPAPD.FHFAPLPACHG(0);
			loopGridView.enabled = false;
			if (component != null)
			{
				component.enabled = enabled;
			}
			if (component2 != null)
			{
				component2.enabled = enabled2;
			}
			AMDGDGHALIG.content.sizeDelta = sizeDelta;
			AMDGDGHALIG.content.anchoredPosition = anchoredPosition;
			JEPDLOMNPLH.KENCAHHFCJN = LBMHMAJPAPD;
		}
		PKKMKGCIFHD = LBMHMAJPAPD.KEDAMGPDDGJ();
		PKKMKGCIFHD.enabled = false;
		LBMHMAJPAPD.enabled = true;
		LBMHMAJPAPD.FNDPOPNPFMI = PHECCBDIBMK;
		LBMHMAJPAPD.PLPAJEHLGFB = MNCDGGGKNPH;
		NFKHNKCGMMP.PNIJEOPHBEE();
		AIFEGFNAIOI.enabled = false;
		HBALGIGIEFA.enabled = true;
		JEPDLOMNPLH.DKJIFDOOJIO = DCHDEFKPGAG;
		JEPDLOMNPLH.GCOIBHGFMOC = Dispose;
		CCIDEKENFCB = NFKHNKCGMMP.GetComponent<BagVirtualItemSource>();
		if (CCIDEKENFCB == null)
		{
			CCIDEKENFCB = NFKHNKCGMMP.gameObject.AddComponent<BagVirtualItemSource>();
		}
		CCIDEKENFCB.IIHONMJGNGD = NFKHNKCGMMP.BJPHPFFLPPA;
		CCIDEKENFCB.HHFCJAAJMJI = EGNHHKGAPCB;
		JEPDLOMNPLH.BLJPNBFNBPB = CCIDEKENFCB;
	}

	internal void HBCPCMCHKAA(int JFDBEBMJNEE)
	{
		if (DFLHPFILIPB || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NKECONKLHPB)
		{
			return;
		}
		if (JFODJPCLAHM)
		{
			FFGGGPOHPGJ = JFDBEBMJNEE;
			return;
		}
		DCHDEFKPGAG();
		if (BIFFHGNGPOA)
		{
			FFGGGPOHPGJ = JFDBEBMJNEE;
			return;
		}
		GameObject gameObject = LBMHMAJPAPD.NBLENEFDOAL(JFDBEBMJNEE);
		if (gameObject != null)
		{
			NCGOPKDBLGJ.LDBLIHCLJFN(HJKHFGONFPN, gameObject.transform as RectTransform);
		}
		else
		{
			LBMHMAJPAPD.CHMBEHKCGJE(JFDBEBMJNEE, IBNEEGGFFAD: false);
		}
		DCHDEFKPGAG();
	}
}
