using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIGHMNOJNOI : DBNIBECPPNB
{
	private const string MKOAPFHOOAG = "ES/Main/ESMainReceiveDialog.prefab";

	private const float MBHOPDHCPBK = 1.5f;

	private const float KKNGKHIDOMM = 0.17f;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private readonly List<LKBDNFLEOMD> NPKKHFDJMJP = new List<LKBDNFLEOMD>();

	private AJKNCHEJGEA AENBKAKIJDP;

	private AJKNCHEJGEA GNCJANIJOHK;

	private bool AGJGNLMMCBP;

	private Action<FIGHMNOJNOI> GEFNLIGDEHI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Animator IIELBLPBLKC;

	private GameObject MLLNNPOCEDM => HKHNLOMKDMN;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (HKHNLOMKDMN != null && FAALMOIFKAC != null)
			{
				return IIELBLPBLKC != null;
			}
			return false;
		}
	}

	private void AKPGFBCHOBE()
	{
		AENBKAKIJDP?.OFCHJEBIIKP();
		AENBKAKIJDP = null;
		if (!AGJGNLMMCBP)
		{
			IIELBLPBLKC.SetTrigger(JFDGPGHLCKL);
			GNCJANIJOHK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object NAPOICNDPCB) =>
			{
				GEFNLIGDEHI?.Invoke(this);
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "ES/Main/ESMainReceiveDialog.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
			NBDCJEFOPML = HKHNLOMKDMN.transform;
			CABFAEFNFJI();
			if (GDAFPBPJKPG != null)
			{
				GDAFPBPJKPG.interactable = false;
			}
			CanvasGroup canvasGroup = ((IIELBLPBLKC != null) ? IIELBLPBLKC.GetComponent<CanvasGroup>() : null);
			if (canvasGroup != null)
			{
				canvasGroup.interactable = false;
				canvasGroup.blocksRaycasts = false;
			}
		}
	}

	public override void BCHALHMDDGC()
	{
		if (!AFFJPPPMDLD || JPCDKDEOKMG?.DENOMFMNECB == null || JPCDKDEOKMG.DENOMFMNECB.Count == 0)
		{
			GEFNLIGDEHI?.Invoke(this);
			return;
		}
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, int> item in JPCDKDEOKMG.DENOMFMNECB)
		{
			Transform transform = FAALMOIFKAC.JBJILGPFMHJ();
			if (!(transform == null))
			{
				LKBDNFLEOMD lKBDNFLEOMD = new LKBDNFLEOMD(transform);
				lKBDNFLEOMD.AGBIEHDPONB(new HIHIFAFGBPG(item.Key, item.Value, 0L, -1, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL), null);
				NPKKHFDJMJP.Add(lKBDNFLEOMD);
			}
		}
		CGBMGEDJEOK.GIHGGCIHBLK(9705004);
		AENBKAKIJDP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object NAPOICNDPCB) =>
		{
			AKPGFBCHOBE();
		});
	}

	public FIGHMNOJNOI(IMPPAIPJKPA DMLAAAJAFLL, Action<FIGHMNOJNOI> BMKEMHPNOHA)
		: base(DMLAAAJAFLL)
	{
		GEFNLIGDEHI = BMKEMHPNOHA;
	}

	[CompilerGenerated]
	private void MHDOKHJNECO(object NAPOICNDPCB)
	{
		GEFNLIGDEHI?.Invoke(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	[CompilerGenerated]
	private void AGKKCADHPAI(object NAPOICNDPCB)
	{
		AKPGFBCHOBE();
	}

	public override void MHEEICBDOEE()
	{
		if (AGJGNLMMCBP)
		{
			return;
		}
		AGJGNLMMCBP = true;
		GEFNLIGDEHI = null;
		AENBKAKIJDP?.OFCHJEBIIKP();
		AENBKAKIJDP = null;
		GNCJANIJOHK?.OFCHJEBIIKP();
		GNCJANIJOHK = null;
		foreach (LKBDNFLEOMD item in NPKKHFDJMJP)
		{
			item?.MHEEICBDOEE();
		}
		NPKKHFDJMJP.Clear();
		FAALMOIFKAC?.PNIJEOPHBEE();
		base.MHEEICBDOEE();
	}
}
