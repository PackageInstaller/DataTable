using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.AVG;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class HDMHEILJDCE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class BBAELOEBALG
	{
		public readonly string GOLAOIABNFD;

		public readonly IReadOnlyList<DarKovAVGBacklogEntry> LDLNLDKLPCA;

		public BBAELOEBALG(string FGEANDDHBBM, IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB)
		{
			GOLAOIABNFD = FGEANDDHBBM ?? string.Empty;
			List<DarKovAVGBacklogEntry> list = new List<DarKovAVGBacklogEntry>(IINEHHIDJBB.Count);
			foreach (DarKovAVGBacklogEntry item in IINEHHIDJBB)
			{
				list.Add(new DarKovAVGBacklogEntry(item.Type, item.PageId, item.DisplayName, item.Text));
			}
			LDLNLDKLPCA = list.AsReadOnly();
		}
	}

	private ScrollListChild IGCMLFPNIFG;

	private ScrollRect HJKHFGONFPN;

	private Text MPNIJEAILEM;

	private string BHIHIGMKPBF;

	private bool MNGJDELPPFE;

	private bool FPBHBNKIJNP;

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	public HDMHEILJDCE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		HKDHPAFFEMK = "FadeOut";
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		MNGJDELPPFE = true;
		FPBHBNKIJNP = false;
		base.CBNHIAGIGNK();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object LCHDHKPOFMB, bool GGFGOGAMPAF)
	{
		GameObject gameObject = PDPDNNHGBML as GameObject;
		if (gameObject != null)
		{
			GrabScreen[] componentsInChildren = gameObject.GetComponentsInChildren<GrabScreen>(includeInactive: true);
			foreach (GrabScreen obj in componentsInChildren)
			{
				obj.StopAllCoroutines();
				obj.shouldGrabScreenOnEnable = false;
			}
			DarKovAVGDebugOverlay.CKKGNLJGGJD(gameObject);
			UIFadeOutHelper[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIFadeOutHelper>(includeInactive: true);
			foreach (UIFadeOutHelper uIFadeOutHelper in componentsInChildren2)
			{
				uIFadeOutHelper.enabled = false;
				AniTime aniTime = uIFadeOutHelper.GetComponent<AniTime>() ?? uIFadeOutHelper.gameObject.AddComponent<AniTime>();
				Animator animator = aniTime.HOBEMOAPPDO;
				if (!(animator != null) || !(animator.runtimeAnimatorController != null))
				{
					continue;
				}
				AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
				foreach (AnimationClip animationClip in animationClips)
				{
					if (animationClip.name.EndsWith("FadeOut", StringComparison.Ordinal))
					{
						aniTime.m_FadeOutTime = Mathf.Max(aniTime.m_FadeOutTime, animationClip.length);
					}
				}
			}
			Transform[] componentsInChildren3 = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren3.Length; i++)
			{
				componentsInChildren3[i].gameObject.layer = EANLGNOHIBE.gameObject.layer;
			}
		}
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, LCHDHKPOFMB, GGFGOGAMPAF);
	}

	public static void PGGIPMNNIKI(Transform AGFOOEIJDHF, IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB, string FGEANDDHBBM)
	{
		if (AGFOOEIJDHF == null || IINEHHIDJBB == null || IINEHHIDJBB.Count == 0)
		{
			return;
		}
		foreach (KOOODOBOGBA.OFPKOLFGBEM item in KOOODOBOGBA.FLKLDEEBJEE)
		{
			Canvas canvas = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(item)?.FCAFBHNFJAB;
			if (canvas != null && AGFOOEIJDHF.IsChildOf(canvas.transform))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovAVGBacklogDialog, new BBAELOEBALG(FGEANDDHBBM, IINEHHIDJBB), 0u, item);
				return;
			}
		}
		Debug.LogError("[DarKovAVG] Task backlog owner is not in a UI group.");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (FPBHBNKIJNP)
		{
			Canvas.ForceUpdateCanvases();
			HJKHFGONFPN.verticalNormalizedPosition = 1f;
			FPBHBNKIJNP = false;
		}
	}

	protected override void JGJOPCJFIDH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MNGJDELPPFE = false;
		IGCMLFPNIFG.PNIJEOPHBEE();
		BBAELOEBALG bBAELOEBALG = MMCIMBBDCPD.CEGOMBCLFEM as BBAELOEBALG;
		MPNIJEAILEM.text = (string.IsNullOrWhiteSpace(bBAELOEBALG?.GOLAOIABNFD) ? BHIHIGMKPBF : bBAELOEBALG.GOLAOIABNFD);
		if (bBAELOEBALG == null || bBAELOEBALG.LDLNLDKLPCA.Count == 0)
		{
			CEKJDNAOIHD();
			return;
		}
		foreach (DarKovAVGBacklogEntry item in bBAELOEBALG.LDLNLDKLPCA)
		{
			DarKovAVGDebugOverlay.DAADHFFBHKI(IGCMLFPNIFG.DADLGCOOECC(), item, GDOHPHAFIEO: false);
		}
		FPBHBNKIJNP = true;
	}

	private void CEKJDNAOIHD()
	{
		if (!MNGJDELPPFE && !BDMIKEEGEHP)
		{
			MNGJDELPPFE = true;
			OBBAHOMKLNP();
		}
	}

	protected override void FALCDMCOLAO()
	{
		IGCMLFPNIFG.PNIJEOPHBEE();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Mouse1);
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		Button aAKDAINNPBB = component.GMBACJEEACH<Button>("mBtn_Close");
		IGCMLFPNIFG = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HJKHFGONFPN = MLLNNPOCEDM.GetComponentInChildren<ScrollRect>(includeInactive: true);
		MPNIJEAILEM = DarKovAVGDebugOverlay.MKADAHGKDAH<Text>(MLLNNPOCEDM.transform, "TextTitle");
		BHIHIGMKPBF = DarKovAVGDebugOverlay.PNBDFCIFHCH(MPNIJEAILEM);
		MHCKECCEIAH.DCCGIKDBLPO(aAKDAINNPBB).onClick = (GameObject NAPOICNDPCB) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		};
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Mouse1, null, null, CEKJDNAOIHD);
	}
}
