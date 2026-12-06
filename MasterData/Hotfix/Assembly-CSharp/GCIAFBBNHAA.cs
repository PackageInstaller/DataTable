using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCIAFBBNHAA : KADEMHEBALC
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HMDPIBJPLEB : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GCIAFBBNHAA _003C_003E4__this;

		public int pageIndex;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GCIAFBBNHAA gCIAFBBNHAA = _003C_003E4__this;
			try
			{
				try
				{
					if (num == 0)
					{
						goto IL_0140;
					}
					if (gCIAFBBNHAA.OILFKMOCMON != null && !gCIAFBBNHAA.OILFKMOCMON.IsCancellationRequested)
					{
						gCIAFBBNHAA.OILFKMOCMON.Cancel();
					}
					double num3 = default;
					if (pageIndex != gCIAFBBNHAA.LIMJDFENFNB)
					{
						if (pageIndex < gCIAFBBNHAA.DEOMKOCICPL.Count)
						{
							gCIAFBBNHAA.FCHGPGONDMM(KGLHBNLBMMA: false);
							gCIAFBBNHAA.CPAEECNNONN = false;
							gCIAFBBNHAA.LIMJDFENFNB = pageIndex;
							uint num2 = gCIAFBBNHAA.DEOMKOCICPL.get_Item(gCIAFBBNHAA.LIMJDFENFNB);
							Singleton<POIKMNKBCAF>.Instance.HCCMKAJFPMO(num2);
							MJFKAMLINCE dataById = LKPKEOCIFAI.OAOGOPAEODE.GetDataById(num2);
							gCIAFBBNHAA.BCBGBNNBOLM = new IGFFDCCPLPI(dataById);
							LoggerHelper.Info($"<color=cyan>[Tutorial - {gCIAFBBNHAA.IADFPNDOMEK}] {gCIAFBBNHAA.BCBGBNNBOLM}    Frame: {Time.frameCount}</color>");
							gCIAFBBNHAA.KGPGHBLGCHM();
							if (pageIndex == 0 || !Singleton<KOOODOBOGBA>.Instance.PHOONKFGMOA())
							{
								Singleton<POIKMNKBCAF>.Instance.BJDBHIDHPNO = gCIAFBBNHAA.BCBGBNNBOLM.BNOMCGGPBKG;
							}
							num3 = Math.Max(gCIAFBBNHAA.BCBGBNNBOLM.MHNLELMDLHI, 0.15000000596046448);
							gCIAFBBNHAA.OILFKMOCMON = new CancellationTokenSource();
							goto IL_0140;
						}
						gCIAFBBNHAA.APMHHBLPBOO("引导页越界!");
					}
					goto end_IL_0011;
					IL_0140:
					try
					{
						UniTask.Awaiter awaiter;
						if (num != 0)
						{
							awaiter = gCIAFBBNHAA.LDFDKFBCNIF((int)(num3 * 1000.0), gCIAFBBNHAA.OILFKMOCMON.Token).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
					}
					catch (OperationCanceledException)
					{
					}
					finally
					{
						if (num < 0)
						{
							gCIAFBBNHAA.OILFKMOCMON.Dispose();
							gCIAFBBNHAA.OILFKMOCMON = null;
						}
					}
					gCIAFBBNHAA.FCHGPGONDMM(KGLHBNLBMMA: true);
					gCIAFBBNHAA.NMOLHGOHBMJ = POIKMNKBCAF.BJFDOJOFELG.MKGJHOMCNJL(gCIAFBBNHAA.BCBGBNNBOLM);
					gCIAFBBNHAA.MKMJPPFBHHK();
					gCIAFBBNHAA.CPAEECNNONN = true;
					gCIAFBBNHAA.NBMEAGKABKL();
					gCIAFBBNHAA.HAGBNDDIMEM();
					end_IL_0011:;
				}
				catch (Exception ex2)
				{
					Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ(ex2.ToString() + gCIAFBBNHAA.BCBGBNNBOLM);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IGFFDCCPLPI BCBGBNNBOLM;

	private uint DONIJOKCEHD;

	private IList<uint> DEOMKOCICPL;

	private int LIMJDFENFNB = -1;

	private BattleGuideHighlightUI HJHFGHLCBCN;

	private Button HADNKOFILIA;

	private Text ALMMPFIOPIG;

	private Text EAIBPEIAFOL;

	private Image JIBNDNKLMPI;

	private GameObject NMOLHGOHBMJ;

	private RectTransform BAOEKLGOEIH;

	private RectTransform NGJJHKIJHML;

	private Image IEGCIOMHDID;

	private CancellationTokenSource OILFKMOCMON;

	private RectTransform AKELKEOAJHF;

	private RectTransform GDIOPFEDDKM;

	private readonly List<GameObject> JMPAMKIJEBP = new List<GameObject>();

	private readonly List<GameObject> EJDAAHIEEBM = new List<GameObject>();

	private const string JICGCGLGBIL = "GridSfx/DashGridRange";

	private const string JPFDOALLBEG = "SLGuide";

	private bool CPAEECNNONN;

	private NDLPBGGFIIO.HACJFDKDGEB GLAAONFNPKI;

	private RectTransform KBEFMIIFFIC;

	private LuaBindingNew NEAEMHLNFBI;

	private HIDInputActionBinding GHECLJJCPBI;

	private RectTransform OHOICLOHIOE;

	private RectTransform GKCFKDLPJCN;

	private POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK OGHNMIKFHKB;

	private bool LOHLNCNGJIK;

	protected override ADMOHHHBPKL IADFPNDOMEK => ADMOHHHBPKL.Battle;

	private void GBLIDJDMCAA(PointerEventData DMLAAAJAFLL, int KKGHFGOJGPJ)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		if (mLGCBFDMNPA?.EDFGGBOLIEP == null)
		{
			LoggerHelper.Error("创建 BattleSubStageManager失败");
		}
		int num = (mLGCBFDMNPA.EDFGGBOLIEP.CEGLHPJPGDC ? mLGCBFDMNPA.EDFGGBOLIEP.BBCLMNNOGEC : mLGCBFDMNPA.EDFGGBOLIEP.OEOKGIFEJKG);
		if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG != num)
		{
			if (KKGHFGOJGPJ == 0)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.PKNFHEFCEIC();
			}
			else
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CBGIOMPMLIF(KKGHFGOJGPJ);
			}
		}
	}

	protected override void GKHEACBCKAK(PointerEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.button == PointerEventData.InputButton.Middle || DMLAAAJAFLL.button == PointerEventData.InputButton.Right)
		{
			return;
		}
		if (LOHLNCNGJIK)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 等待战斗相机移动结束才能继续点击!   {BCBGBNNBOLM}    Frame: {Time.frameCount}");
			return;
		}
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onPointerClick   {BCBGBNNBOLM}    Frame: {Time.frameCount}");
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FBNCONGEAON>(LODPNJFOIBN.BattleSettingPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] [容错] 引导中出现了设置界面, 强制关掉!");
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.BattleSettingPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else if (BCBGBNNBOLM == null)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] battleGuideCmdData is null!");
		}
		else if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 全屏点击 需要等待显示时长{BCBGBNNBOLM.MHNLELMDLHI}s后才能触发点击!    Frame: {Time.frameCount}");
		}
		else if (BCBGBNNBOLM.BNFCFLKDEGN)
		{
			IJLGJPMIMPC(DMLAAAJAFLL);
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Tile)
			{
				FIMKLAIFGBG(DMLAAAJAFLL);
			}
			else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Ui)
			{
				BJDLLJKAKNP(DMLAAAJAFLL);
			}
			else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.UiArea)
			{
				JPOMFHHCEIN(DMLAAAJAFLL);
			}
			else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.ChangeSubStage)
			{
				GBLIDJDMCAA(DMLAAAJAFLL, BCBGBNNBOLM.FENKHJDMABL);
			}
		}
	}

	private void DAPNCAJKDMB()
	{
		if (BCBGBNNBOLM != null && BCBGBNNBOLM.KLGIHLOCBBM != 0)
		{
			switch (BCBGBNNBOLM.KLGIHLOCBBM)
			{
			case 1u:
				Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).MBGOMCFGBGF(0f);
				LoggerHelper.Info($"[Tutorial] 引导控制战斗UI显隐 sendHideUI UIBattleGroup.alpha = 0    {BCBGBNNBOLM}    Frame: {Time.frameCount}");
				break;
			case 2u:
				Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).MBGOMCFGBGF(1f);
				LoggerHelper.Info($"[Tutorial] 引导控制战斗UI显隐 sendHideUI UIBattleGroup.alpha = 1    {BCBGBNNBOLM}    Frame: {Time.frameCount}");
				break;
			}
		}
	}

	private void KGPGHBLGCHM()
	{
		if (BCBGBNNBOLM.ABJNGLFKMGK != null && BCBGBNNBOLM.ABJNGLFKMGK.Count != 0)
		{
			if (!Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(IADFPNDOMEK, BCBGBNNBOLM.JIHMJKMMILL))
			{
				Singleton<BPEPFPEMNPD>.Instance.GIDJHHNGOFP(BCBGBNNBOLM.JIHMJKMMILL, IADFPNDOMEK);
				LoggerHelper.Info($"<color=red> [Tutorial - {IADFPNDOMEK}] 发送道具 ItemId:{BCBGBNNBOLM.ABJNGLFKMGK}    Frame: {Time.frameCount}</color>");
			}
			else
			{
				LoggerHelper.Info($"<color=red> [Tutorial - {IADFPNDOMEK}] 道具已发送过 ItemId:{BCBGBNNBOLM.ABJNGLFKMGK}    Frame: {Time.frameCount}</color>");
			}
		}
	}

	private void JCFNNEGGBIG()
	{
		if (BCBGBNNBOLM != null && BCBGBNNBOLM.KGFHPBMADND != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK((int)BCBGBNNBOLM.KGFHPBMADND);
		}
	}

	private bool ADPAMLEMHDC(BDEHHFNHLIO NIBPJNFAFLJ, uint HFCNIHLPFDL, uint MDGKPNMCALN, out Vector3 CMMLMFBDICC)
	{
		bool result = false;
		CMMLMFBDICC = Vector3.zero;
		if ((uint)(NIBPJNFAFLJ - 1) <= 1u)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GLFBKBMLNJM(MDGKPNMCALN);
			if (gEDOJPFMCMG != null)
			{
				CMMLMFBDICC = gEDOJPFMCMG.AMPNKEIAONA;
				result = true;
			}
			else
			{
				LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 开始相机移动计时 {NIBPJNFAFLJ}: {MDGKPNMCALN}    {BCBGBNNBOLM}   Frame:{Time.frameCount}");
			}
		}
		else if (HFCNIHLPFDL != 0)
		{
			CMMLMFBDICC = LAPHFPGPNCG.NFEJFJNKAIG(HFCNIHLPFDL);
			result = true;
		}
		return result;
	}

	protected override void IAGLIDFNKFO(bool KGLHBNLBMMA)
	{
		EHDHIFDBLHC(KGLHBNLBMMA);
		foreach (GameObject item in EJDAAHIEEBM)
		{
			item.SetActive(KGLHBNLBMMA);
		}
		foreach (GameObject item2 in JMPAMKIJEBP)
		{
			item2.SetActive(KGLHBNLBMMA);
		}
		ABKKPICAJNB(KGLHBNLBMMA);
	}

	private void FIMKLAIFGBG(PointerEventData DMLAAAJAFLL)
	{
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (camera == null)
		{
			LoggerHelper.Error($"$[Tutorial - {IADFPNDOMEK}] MainCamera为空    Frame: {Time.frameCount}");
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL, DMLAAAJAFLL.position.x, DMLAAAJAFLL.position.y, out var _);
		if (nCNLJOAEJGK == null)
		{
			LoggerHelper.Info($"$[Tutorial - {IADFPNDOMEK}] gridPoint is null    Frame: {Time.frameCount}");
		}
		else if (nCNLJOAEJGK.GPNEDNDNELJ == BCBGBNNBOLM.EHBDABNPBDM.Item2 && ALJFKOEHKDK())
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 点击格子消息发送给战斗侧 gridPoint: {nCNLJOAEJGK}    screenPoint: {DMLAAAJAFLL.position}    FrameCount:{Time.frameCount}");
			Singleton<MessageSystemEx>.Instance.SendMessage(101125u, DMLAAAJAFLL.position);
		}
	}

	private void BJDLLJKAKNP(PointerEventData DMLAAAJAFLL)
	{
		if (!NMOLHGOHBMJ)
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ("当前没有目标节点但尝试点击目标节点");
			return;
		}
		if (!NMOLHGOHBMJ.activeInHierarchy)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 目标ui处于隐藏状态  Path:{ENGMGLPAKGK.LFABLBHJIIM(NMOLHGOHBMJ)}   FrameCount:{Time.frameCount}");
			return;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(DMLAAAJAFLL, list);
		GameObject gameObject = DMLAAAJAFLL.pointerCurrentRaycast.gameObject;
		foreach (RaycastResult item in list)
		{
			GameObject gameObject2 = item.gameObject;
			if (!(gameObject2 != NMOLHGOHBMJ) && NMOLHGOHBMJ.activeSelf && !(gameObject == gameObject2))
			{
				Button component = gameObject2.GetComponent<Button>();
				if (component == null)
				{
					component = gameObject2.transform.parent.GetComponent<Button>();
				}
				if (component == null && gameObject2.name.ToLower().Equals("cast"))
				{
					component = gameObject2.transform.parent.parent.GetComponent<Button>();
				}
				if (component == null && gameObject2.name.ToLower().Equals("cast"))
				{
					LoggerHelper.Error("[教程]Cast控件没有找到对应的Button");
					break;
				}
				if (LIMJDFENFNB == DEOMKOCICPL.Count - 1)
				{
					HNLPNIFPNNG();
				}
				else
				{
					AAGAABHDFMB();
				}
				ExecuteEvents.Execute(component.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute(component.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(component.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerUpHandler);
			}
		}
	}

	private void HAGBNDDIMEM()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			GLAAONFNPKI = NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit;
			NMOLHGOHBMJ = POIKMNKBCAF.BJFDOJOFELG.MKGJHOMCNJL(BCBGBNNBOLM);
			NDLPBGGFIIO.HACJFDKDGEB hACJFDKDGEB = NDLPBGGFIIO.PCKFKKCJPEA(NMOLHGOHBMJ?.transform);
			if (hACJFDKDGEB != NDLPBGGFIIO.HACJFDKDGEB.None)
			{
				GLAAONFNPKI = hACJFDKDGEB;
			}
			NEAEMHLNFBI.JPHOEGPCOOL(GHECLJJCPBI);
			if (OHOICLOHIOE != null && OHOICLOHIOE.gameObject.activeSelf)
			{
				GHECLJJCPBI = NEAEMHLNFBI.HEGNACLEPMC(GLAAONFNPKI, GKCFKDLPJCN, CNEOEMPICIF);
			}
			else
			{
				GHECLJJCPBI = NEAEMHLNFBI.HEGNACLEPMC(GLAAONFNPKI, KBEFMIIFFIC, CNEOEMPICIF);
			}
		}
	}

	private void GLPNOHEJACP()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LPIJNBGEPOF();
	}

	protected override void MHEEICBDOEE()
	{
		try
		{
			if (NEAEMHLNFBI != null)
			{
				NEAEMHLNFBI?.JPHOEGPCOOL(GHECLJJCPBI);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.ToString());
		}
		base.MHEEICBDOEE();
	}

	private void MKMJPPFBHHK()
	{
		if (BCBGBNNBOLM == null)
		{
			return;
		}
		MBFFCJKFKJA();
		OJLINGHEBKI();
		DAPNCAJKDMB();
		OMMFKEIJCBO();
		JCFNNEGGBIG();
		Singleton<MessageSystemEx>.Instance.SendMessage(301028u, IADFPNDOMEK, BCBGBNNBOLM.JIHMJKMMILL);
		if (BCBGBNNBOLM.ALPFFDCPDON != 0)
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)BCBGBNNBOLM.ALPFFDCPDON;
			dLHAOHNLNBL.EKNGGLBKLLF = GLPNOHEJACP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.None)
		{
			if (!string.IsNullOrEmpty(BCBGBNNBOLM.KBILJHPKPBB))
			{
				Sprite item = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(BCBGBNNBOLM.KBILJHPKPBB);
				JNLCGEAMOMI.Add(item);
			}
			LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Ui)
		{
			if (!(NMOLHGOHBMJ == null))
			{
				GameObject gameObject = MKLGCPMBMJM(BCBGBNNBOLM.PBKAEAIGMIM, NMOLHGOHBMJ);
				LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
				if (BCBGBNNBOLM.PMDKHFALEEJ)
				{
					RectTransform component = NMOLHGOHBMJ.GetComponent<RectTransform>();
					ABJHKDBOJOF(component);
					RectTransform component2 = gameObject.GetComponent<RectTransform>();
					Vector2 sizeDelta = component.rect.size + new Vector2(10f, 10f);
					sizeDelta *= 1f;
					component2.sizeDelta = sizeDelta;
					Vector2 anchoredPosition = component2.anchoredPosition;
					anchoredPosition.x *= 1f;
					component2.anchoredPosition = anchoredPosition;
				}
			}
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.UiArea)
		{
			if (!(NMOLHGOHBMJ == null))
			{
				MKLGCPMBMJM(BCBGBNNBOLM.PBKAEAIGMIM, NMOLHGOHBMJ);
				LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
				if (BCBGBNNBOLM.PMDKHFALEEJ)
				{
					RectTransform component3 = NMOLHGOHBMJ.GetComponent<RectTransform>();
					ABJHKDBOJOF(component3);
				}
			}
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Tile)
		{
			CMCDPCENINL(BCBGBNNBOLM.EHBDABNPBDM.Item2);
			LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Highlight)
		{
			EKJPLDIPGEC(BCBGBNNBOLM.LHGMLNPNEJD);
			LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
		}
		else
		{
			if (BCBGBNNBOLM.OOKEJGOGFFC != IPPPIHHGELF.ModelHighlight)
			{
				return;
			}
			if (!string.IsNullOrEmpty(BCBGBNNBOLM.KBILJHPKPBB))
			{
				Sprite item2 = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(BCBGBNNBOLM.KBILJHPKPBB);
				JNLCGEAMOMI.Add(item2);
			}
			LJPPFIFCJCK(NGJJHKIJHML, BCBGBNNBOLM.HOBPOADFJMG, BCBGBNNBOLM.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
			List<Tuple<string, string, int>> list = BCBGBNNBOLM.PALABCEGIKP;
			for (int i = 0; i < list.Count; i++)
			{
				string value = list.get_Item(i).Item1.ToLower();
				Scene scene = SceneManager.GetSceneByName(list.get_Item(i).Item1);
				int sceneCount = SceneManager.sceneCount;
				for (int j = 0; j < sceneCount; j++)
				{
					Scene sceneAt = SceneManager.GetSceneAt(j);
					if (sceneAt.name.ToLower().Contains(value) && sceneAt.IsValid())
					{
						scene = sceneAt;
					}
				}
				if (!scene.IsValid())
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 当前没有名为{list.get_Item(i).Item1}的场景!");
					APMHHBLPBOO("当前没有名为{multiModelPathInfo[k].Item1}的场景!");
					return;
				}
				GameObject gameObject2 = GameObject.Find(list.get_Item(i).Item2);
				if (!gameObject2)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 没有找到{list.get_Item(i).Item2}!");
					return;
				}
				int siblingIndex = gameObject2.transform.GetSiblingIndex();
				Transform transform = null;
				if (((i + 1 < list.Count && list.get_Item(i + 1).Item1 != "") || i + 1 >= list.Count) && gameObject2.transform.parent == null)
				{
					transform = scene.GetRootGameObjects()[siblingIndex].transform;
				}
				else
				{
					for (; i + 1 < list.Count && list.get_Item(i + 1).Item1 == ""; i++)
					{
						transform = gameObject2.transform.parent.GetChild(siblingIndex + list.get_Item(i).Item3 - 1);
						gameObject2 = transform.Find(list.get_Item(i + 1).Item2).gameObject;
						siblingIndex = gameObject2.transform.GetSiblingIndex();
					}
					transform = gameObject2.transform.parent.GetChild(siblingIndex + list.get_Item(i).Item3 - 1);
				}
				if (!transform)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 没有找到!");
					return;
				}
				JMPAMKIJEBP.Add(transform.gameObject);
			}
			foreach (GameObject item3 in JMPAMKIJEBP)
			{
				OPDBJIJDNEI.IEBJCFBDBEN(item3.transform, NMBFAHLNFFF: true);
			}
		}
	}

	private void LALBGBMDOGJ(uint ADGAEJOCILH)
	{
		Canvas component = EANLGNOHIBE.GetComponent<Canvas>();
		Vector2 mICLJJNHJEA = new Vector2(-10f, -10f);
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(ADGAEJOCILH);
		Vector3 fIMLDNPMIAJ = LAPHFPGPNCG.NFEJFJNKAIG(ADGAEJOCILH);
		fIMLDNPMIAJ.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
		HJHFGHLCBCN.MLCBIPNBJLE(mICLJJNHJEA, fIMLDNPMIAJ, component);
	}

	private void NPOAFALLLCK()
	{
		if (NKKIJGDCLGA.NKAPEHMHMDB == null)
		{
			LoggerHelper.Error($"$[Tutorial - {IADFPNDOMEK}] MainCamera为空    Frame: {Time.frameCount}");
		}
	}

	private void NHEEODOHOGJ(Text EFAOABPGIJN, IGFFDCCPLPI DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.NNOACEICOJM.get_Item(0) == "0" && DMLAAAJAFLL.NNOACEICOJM.Count == 1)
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.ODABMLGKIBL))
			{
				BAOEKLGOEIH.gameObject.SetActive(value: false);
				return;
			}
			BAOEKLGOEIH.gameObject.SetActive(value: true);
			EFAOABPGIJN.text = DMLAAAJAFLL.ODABMLGKIBL;
		}
		else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			string item = 2.ToString();
			if (DMLAAAJAFLL.NNOACEICOJM.Contains(item))
			{
				if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.GJMAMLHBFCK))
				{
					BAOEKLGOEIH.gameObject.SetActive(value: false);
					return;
				}
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.GJMAMLHBFCK;
			}
			else if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.ODABMLGKIBL))
			{
				BAOEKLGOEIH.gameObject.SetActive(value: false);
			}
			else
			{
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.ODABMLGKIBL;
			}
		}
		else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			string item2 = 1.ToString();
			if (DMLAAAJAFLL.NNOACEICOJM.Contains(item2))
			{
				if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.ODABMLGKIBL))
				{
					BAOEKLGOEIH.gameObject.SetActive(value: false);
					return;
				}
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.ODABMLGKIBL;
			}
			else if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.ODABMLGKIBL))
			{
				BAOEKLGOEIH.gameObject.SetActive(value: false);
			}
			else
			{
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.ODABMLGKIBL;
			}
		}
		else
		{
			if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch && GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation)
			{
				return;
			}
			string item3 = 3.ToString();
			if (DMLAAAJAFLL.NNOACEICOJM.Contains(item3))
			{
				if (MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.GOLPBGMJNNC))
				{
					BAOEKLGOEIH.gameObject.SetActive(value: false);
					return;
				}
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.GOLPBGMJNNC;
			}
			else if (string.IsNullOrEmpty(DMLAAAJAFLL.ODABMLGKIBL))
			{
				BAOEKLGOEIH.gameObject.SetActive(value: false);
			}
			else
			{
				BAOEKLGOEIH.gameObject.SetActive(value: true);
				EFAOABPGIJN.text = DMLAAAJAFLL.ODABMLGKIBL;
			}
		}
	}

	private void PDOGHNBBKLA()
	{
		if (!(NMOLHGOHBMJ == null))
		{
			LPIJNBGEPOF();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		FCHGPGONDMM(KGLHBNLBMMA: false);
		if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && DONIJOKCEHD != 0)
		{
			DEOMKOCICPL = KNBMICMFPHH(DONIJOKCEHD);
			if (DEOMKOCICPL != null && DEOMKOCICPL.Count != 0)
			{
				AOJPJBLKCPJ((LIMJDFENFNB > 0) ? LIMJDFENFNB : 0);
			}
		}
	}

	[AsyncStateMachine(typeof(HMDPIBJPLEB))]
	private UniTaskVoid AOJPJBLKCPJ(int NPIKBOHEJED)
	{
		HMDPIBJPLEB stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.pageIndex = NPIKBOHEJED;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void HNLPNIFPNNG()
	{
		FIAILBNLPDJ();
		Singleton<POIKMNKBCAF>.Instance.IJDMNONJGDJ();
	}

	private void FIAILBNLPDJ(bool IGFDKGHPMNP = false)
	{
		if (BCBGBNNBOLM == null)
		{
			EMKPGLBFOED.CKINMDOCLOA("尝试关闭 battleGuideCmdData is null的页???");
			return;
		}
		if (BCBGBNNBOLM.MAFCOOCCNNC)
		{
			Singleton<BPEPFPEMNPD>.Instance.MNGDGJKNOMC(DONIJOKCEHD, IADFPNDOMEK);
			Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(BCBGBNNBOLM.KBOHHHCGPCA, IADFPNDOMEK);
		}
		bool oEGCNIKIGCE = !BCBGBNNBOLM.DGFNHEKFACP;
		uint pKLHLHFFCLD = 1u;
		if (LIMJDFENFNB == 0)
		{
			pKLHLHFFCLD = 0u;
		}
		else if (LIMJDFENFNB == DEOMKOCICPL.Count - 1)
		{
			pKLHLHFFCLD = 2u;
		}
		IHLIFMDAJCD.PKBKGFGNFBL(BCBGBNNBOLM, IGFDKGHPMNP, oEGCNIKIGCE, pKLHLHFFCLD);
		KHKBNDHAHPG.NGKDJOAJPGD = IHLIFMDAJCD;
		Singleton<MessageSystemEx>.Instance.SendMessage(KHKBNDHAHPG);
		JGLGHCNBABA();
	}

	private void GEPPEKNLAPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.SkillSelectAllyConfirm, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	private void NAEBMKMJBMF()
	{
		if (!NMOLHGOHBMJ)
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ("当前没有目标节点但尝试点击目标节点");
			return;
		}
		Button button = NMOLHGOHBMJ.GetComponent<Button>();
		if (button == null)
		{
			button = NMOLHGOHBMJ.transform.parent?.GetComponent<Button>();
		}
		if (button == null && NMOLHGOHBMJ.name.ToLower().Equals("cast"))
		{
			button = NMOLHGOHBMJ.transform.parent?.parent?.GetComponent<Button>();
		}
		if (button == null)
		{
			LoggerHelper.Error("[教程]没有找到对应的Button");
		}
		else
		{
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.pointerId = -1;
			pointerEventData.button = PointerEventData.InputButton.Left;
			ExecuteEvents.Execute(button.gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
			ExecuteEvents.Execute(button.gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute(button.gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
			if (!button.IsActive())
			{
				button.onClick?.Invoke();
			}
		}
		if (LIMJDFENFNB == DEOMKOCICPL.Count - 1)
		{
			HNLPNIFPNNG();
		}
		else
		{
			AAGAABHDFMB();
		}
	}

	private void ABKKPICAJNB(bool KGLHBNLBMMA)
	{
		GFGamepadGuideMask gFGamepadGuideMask = MLLNNPOCEDM.GGIKAPJFCNL<GFGamepadGuideMask>();
		gFGamepadGuideMask.CustomGamepadMask = true;
		gFGamepadGuideMask.GroupMask = KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI;
		gFGamepadGuideMask.enabled = KGLHBNLBMMA;
	}

	protected override void LKOLLIOIEBI()
	{
		if (BCBGBNNBOLM != null)
		{
			if (Input.GetKey(BCBGBNNBOLM.IBFEHGPDKJI))
			{
				HMKPPGIHFGE();
			}
			IPPPIHHGELF iPPPIHHGELF = BCBGBNNBOLM.OOKEJGOGFFC;
			if ((iPPPIHHGELF == IPPPIHHGELF.Ui || iPPPIHHGELF == IPPPIHHGELF.UiArea) && !(NMOLHGOHBMJ == null) && BCBGBNNBOLM.PMDKHFALEEJ)
			{
				RectTransform component = NMOLHGOHBMJ.GetComponent<RectTransform>();
				ABJHKDBOJOF(component);
			}
		}
	}

	private void JGLGHCNBABA()
	{
		NMOLHGOHBMJ = null;
		FDOCGMJCEED();
		foreach (GameObject item in EJDAAHIEEBM)
		{
			UnityEngine.Object.Destroy(item);
		}
		foreach (GameObject item2 in JMPAMKIJEBP)
		{
			OPDBJIJDNEI.IEBJCFBDBEN(item2.transform, NMBFAHLNFFF: false);
		}
		foreach (UnityEngine.Object item3 in JNLCGEAMOMI)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item3);
		}
		JNLCGEAMOMI.Clear();
		EJDAAHIEEBM.Clear();
		JMPAMKIJEBP.Clear();
	}

	private void GBIPBCOFGHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.AllyFocused, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	private void BNOFEPBFNDM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.EmbattleSelectExistRole, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	protected override void BMAJHCJJHOO()
	{
		NGJJHKIJHML.gameObject.SetActive(value: false);
		OHOICLOHIOE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JGLGHCNBABA();
		if (OILFKMOCMON != null && !OILFKMOCMON.IsCancellationRequested)
		{
			OILFKMOCMON.Cancel();
		}
		Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.MBGOMCFGBGF(1f);
		LoggerHelper.Info($"[Tutorial] 引导控制战斗UI显隐 onFinishTutorial UIBattleGroup.alpha = 1    {BCBGBNNBOLM}    Frame: {Time.frameCount}");
		DONIJOKCEHD = 0u;
		LIMJDFENFNB = -1;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onFinishTutorial {BCBGBNNBOLM}    Frame: {Time.frameCount}");
		BCBGBNNBOLM = null;
		CPAEECNNONN = false;
		BLAENEEHLKH();
		LOHLNCNGJIK = false;
	}

	private void GLGDMBGAJCG()
	{
		LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] {POIKMNKBCAF.BCPIIMECPEP.EPFFDDPADLE / 1000}s后没有等到战斗相机移动结束, 引导主动放开点击屏蔽    {BCBGBNNBOLM}   Frame:{Time.frameCount}");
		LOHLNCNGJIK = false;
	}

	protected override void FAGHHFMMNLH()
	{
		PKBKGFGNFBL((uint)MMCIMBBDCPD.CEGOMBCLFEM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101174u, GBIPBCOFGHK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101175u, PCFNIDOEHCM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101166u, LCGFPHHBION);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101176u, GEPPEKNLAPB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101177u, PJIPKCIMDAI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101178u, OHBEBPCLIHI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101180u, LCFNEKKHEFJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101181u, BNOFEPBFNDM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(221057u, BBAOFLBJJBJ);
	}

	private void LCGFPHHBION(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = ((DKMPBDOFJNA.NGKDJOAJPGD is GEDOJPFMCMG gEDOJPFMCMG) ? gEDOJPFMCMG.MCGAGLHLLPG : 0);
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.PremoveSelect, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	private void PJIPKCIMDAI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.SkillSelectEnemyConfirm, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	protected override bool EHILOGHDJLP()
	{
		if (!string.IsNullOrEmpty(BCBGBNNBOLM.FJFJHNBDGDA) || !string.IsNullOrEmpty(BCBGBNNBOLM.FOBAMNDJMAL))
		{
			LoggerHelper.Info($"[Tutorial] [ESC] 存在对话框, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (NMOLHGOHBMJ != null)
		{
			LoggerHelper.Info($"[Tutorial] [ESC] 存在点击按钮, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial] [ESC] 引导异步处理流程中, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (LOHLNCNGJIK)
		{
			LoggerHelper.Info($"[Tutorial] [ESC] 等待相机移动结束中, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		return true;
	}

	protected override void FALCDMCOLAO()
	{
		JGLGHCNBABA();
		Singleton<MessageSystemEx>.Instance.RemoveListener(101174u, GBIPBCOFGHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101175u, PCFNIDOEHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101166u, LCGFPHHBION);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101176u, GEPPEKNLAPB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101177u, PJIPKCIMDAI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101178u, OHBEBPCLIHI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101180u, LCFNEKKHEFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101181u, BNOFEPBFNDM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221057u, BBAOFLBJJBJ);
		base.FALCDMCOLAO();
	}

	public GCIAFBBNHAA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		FDGMEDJLBBA = true;
	}

	private void NBMEAGKABKL()
	{
		if (BCBGBNNBOLM != null && BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.AutoNextPage)
		{
			LPIJNBGEPOF();
		}
	}

	private void MDMHPFFPPGH()
	{
		GameObject gameObject = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject;
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			pointerId = -1,
			button = PointerEventData.InputButton.Left
		};
		ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerClickHandler);
		ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerUpHandler);
		LPIJNBGEPOF();
	}

	private void IJLGJPMIMPC(PointerEventData IKDKPBFGCLO)
	{
		if (BCBGBNNBOLM == null)
		{
			LoggerHelper.Info($"[Tutorial - System] systemGuideCmdData is null!    Frame: {Time.frameCount}");
			return;
		}
		GameObject gameObject = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject;
		RectTransform component = gameObject.transform.GetComponent<RectTransform>();
		Vector2 screenPoint = IKDKPBFGCLO.position + IKDKPBFGCLO.delta;
		if (RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA))
		{
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
			LPIJNBGEPOF();
		}
	}

	private void LCFNEKKHEFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		(CGHOKNGIOAE, uint, int) tuple = (CGHOKNGIOAE.EmbattleSelectNoneRole, item, 0);
		(CGHOKNGIOAE, uint, int) tuple2 = tuple;
		FPCLDJGOACK((tuple2.Item1, tuple2.Item2, tuple2.Item3));
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		HJHFGHLCBCN = MLLNNPOCEDM.GetComponentInChildren<BattleGuideHighlightUI>(includeInactive: true);
		Dictionary<string, Component> dictionary = new Dictionary<string, Component>();
		LuaBindingNew component = MLLNNPOCEDM.transform.GetComponent<LuaBindingNew>();
		foreach (string item in component.HOBDJGKFHHB)
		{
			dictionary.set_Item(item, component.BOPCJOMIGAC(item));
		}
		NEAEMHLNFBI = component;
		EAIBPEIAFOL = dictionary.get_Item("m_PanelText") as Text;
		ALMMPFIOPIG = dictionary.get_Item("m_TextName") as Text;
		JIBNDNKLMPI = dictionary.get_Item("m_ImageAvatar") as Image;
		IEGCIOMHDID = dictionary.get_Item("m_ImageMask") as Image;
		BAOEKLGOEIH = dictionary.get_Item("m_TransAvatar") as RectTransform;
		HADNKOFILIA = dictionary.get_Item("m_SkipButton") as GFButton;
		NGJJHKIJHML = dictionary.get_Item("mTrans_Root") as RectTransform;
		AKELKEOAJHF = dictionary.get_Item("m_TransAvatar") as RectTransform;
		GDIOPFEDDKM = dictionary.get_Item("GrpName") as RectTransform;
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			KBEFMIIFFIC = dictionary.get_Item("mTrans_NextPageHint") as RectTransform;
			OHOICLOHIOE = dictionary.get_Item("mTransPSTips") as RectTransform;
			GKCFKDLPJCN = dictionary.get_Item("mTransPSTipsHint") as RectTransform;
		}
		HADNKOFILIA.onClick.AddListener(CNKDGGHJBID);
		NGJJHKIJHML.gameObject.SetActive(value: false);
		OHOICLOHIOE.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void OHBEBPCLIHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		(CGHOKNGIOAE, uint, int) tuple = (CGHOKNGIOAE.SkillSelectGridConfirm, item, 0);
		(CGHOKNGIOAE, uint, int) tuple2 = tuple;
		FPCLDJGOACK((tuple2.Item1, tuple2.Item2, tuple2.Item3));
	}

	private void ABJHKDBOJOF(RectTransform OFMMBJAKPIN)
	{
		Canvas component = EANLGNOHIBE.GetComponent<Canvas>();
		HJHFGHLCBCN.MLCBIPNBJLE(OFMMBJAKPIN, component);
	}

	private void FPCLDJGOACK((CGHOKNGIOAE, uint, long) BLBAOLKJKLI)
	{
		LoggerHelper.Info($"[Tutorial] 战斗侧返回点击Grid事件: {BLBAOLKJKLI.ToString()}    Frame: {Time.frameCount}");
		if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD || BCBGBNNBOLM == null || BCBGBNNBOLM.OOKEJGOGFFC != IPPPIHHGELF.Tile)
		{
			return;
		}
		if (BCBGBNNBOLM.EHBDABNPBDM.Item1 != BLBAOLKJKLI.Item1)
		{
			LoggerHelper.Info($"[Tutorial] 目标:{BCBGBNNBOLM.EHBDABNPBDM.Item1}   实际:{BLBAOLKJKLI.Item1}   格子目的类型不匹配(可能是战斗侧自动发送的事件) {BCBGBNNBOLM}    Frame: {Time.frameCount}");
		}
		else
		{
			(CGHOKNGIOAE, uint, uint) tuple = BCBGBNNBOLM.EHBDABNPBDM;
			(CGHOKNGIOAE, uint, long) tuple2 = BLBAOLKJKLI;
			if (tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2 || tuple.Item3 != tuple2.Item3)
			{
				Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"目标:{BCBGBNNBOLM.EHBDABNPBDM}  实际:{BLBAOLKJKLI}     格子目的参数不正确!   {BCBGBNNBOLM}");
			}
			else
			{
				LPIJNBGEPOF();
			}
		}
	}

	private void EKJPLDIPGEC(uint[] MICLJJNHJEA)
	{
		float num = DOIAAKIFOEE.JJCKEGMLLEG;
		float num2 = 1f;
		if (num < 36f)
		{
			num2 = 0.811f;
		}
		else
		{
			num2 = ((!(num < 46f)) ? 1.366f : 1f);
		}
		Vector2 mICLJJNHJEA = new Vector2(MICLJJNHJEA[0], (float)MICLJJNHJEA[1] * num2);
		HJHFGHLCBCN.ABLPJMFFHMB(mICLJJNHJEA, Vector2.zero);
	}

	public void PKBKGFGNFBL(uint DONIJOKCEHD)
	{
		this.DONIJOKCEHD = DONIJOKCEHD;
		LIMJDFENFNB = -1;
		BCBGBNNBOLM = null;
		DEOMKOCICPL = null;
	}

	protected override IList<uint> KNBMICMFPHH(uint DONIJOKCEHD)
	{
		return LKPKEOCIFAI.KMCHJICNKNB.GetDataById(DONIJOKCEHD).BJHIGAPDGBP;
	}

	private void OMMFKEIJCBO()
	{
		if (BCBGBNNBOLM == null || !ADPAMLEMHDC(BCBGBNNBOLM.GPKFJNBHPEA, BCBGBNNBOLM.BNCPPBLJPDE, BCBGBNNBOLM.AEBGIGLHENM, out var CMMLMFBDICC))
		{
			return;
		}
		try
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 开始相机移动计时 FocusPoint: {BCBGBNNBOLM.BNCPPBLJPDE}    {BCBGBNNBOLM}   Frame:{Time.frameCount}");
			LOHLNCNGJIK = true;
			OGHNMIKFHKB?.OFCHJEBIIKP();
			OGHNMIKFHKB = new POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK(GLGDMBGAJCG);
			Singleton<MessageSystemEx>.Instance.SendMessage(607u, CMMLMFBDICC, 1);
			OGHNMIKFHKB.Start();
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"{arg}  {BCBGBNNBOLM}   Frame:{Time.frameCount}");
			LOHLNCNGJIK = false;
		}
	}

	public override void POCADIOFKLJ()
	{
		HEIOIBOCHLK();
	}

	private void JPOMFHHCEIN(PointerEventData DMLAAAJAFLL)
	{
		if (!(NMOLHGOHBMJ == null) && DMLAAAJAFLL != null)
		{
			RectTransform component = NMOLHGOHBMJ.GetComponent<RectTransform>();
			Vector2 screenPoint = DMLAAAJAFLL.position + DMLAAAJAFLL.delta;
			if (RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA))
			{
				LPIJNBGEPOF();
			}
		}
	}

	private void LPIJNBGEPOF()
	{
		if (LIMJDFENFNB >= DEOMKOCICPL.Count - 1)
		{
			HNLPNIFPNNG();
		}
		else
		{
			AAGAABHDFMB();
		}
	}

	private void CNKDGGHJBID()
	{
		FIAILBNLPDJ(IGFDKGHPMNP: true);
		Singleton<BPEPFPEMNPD>.Instance.MNGDGJKNOMC(DONIJOKCEHD, IADFPNDOMEK);
		Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(BCBGBNNBOLM.KBOHHHCGPCA, IADFPNDOMEK);
		Singleton<POIKMNKBCAF>.Instance.KIGBFEGFPLL();
	}

	private void MBFFCJKFKJA()
	{
		HJHFGHLCBCN.NIJCKENBIHJ();
	}

	private void HMKPPGIHFGE()
	{
		if (!(NMOLHGOHBMJ == null))
		{
			Button component = NMOLHGOHBMJ.GetComponent<Button>();
			if (component == null)
			{
				component = NMOLHGOHBMJ.transform.parent.GetComponent<Button>();
			}
			if (component == null && NMOLHGOHBMJ.name.ToLower().Equals("cast"))
			{
				component = NMOLHGOHBMJ.transform.parent.parent.GetComponent<Button>();
			}
			if (component == null && NMOLHGOHBMJ.name.ToLower().Equals("cast"))
			{
				LoggerHelper.Error("[教程]Cast控件没有找到对应的Button");
				return;
			}
			component.onClick?.Invoke();
			LPIJNBGEPOF();
		}
	}

	private void PCFNIDOEHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint item = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long item2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		(CGHOKNGIOAE, uint, long) bLBAOLKJKLI = (CGHOKNGIOAE.EnemyFocused, item, item2);
		FPCLDJGOACK(bLBAOLKJKLI);
	}

	private void AAGAABHDFMB()
	{
		FIAILBNLPDJ();
		AOJPJBLKCPJ(LIMJDFENFNB + 1);
	}

	private void CMCDPCENINL(uint ADGAEJOCILH)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/DashGridRange", MOAEJIFDJCF: false) as GameObject;
		JNLCGEAMOMI.Add(gameObject);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
		EJDAAHIEEBM.Add(gameObject2);
		gameObject2.name = "TutorialGrid";
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(ADGAEJOCILH);
		gameObject2.transform.localScale = new Vector3(1.5f, 0f, 1.5f);
		gameObject2.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
		BoxCollider component = gameObject2.GetComponent<BoxCollider>();
		if ((bool)component)
		{
			component.enabled = false;
		}
		gameObject = Singleton<JIHMNDGPNMF>.Instance.LOEAKIEGMMD("SLGuide", MOAEJIFDJCF: false) as GameObject;
		JNLCGEAMOMI.Add(gameObject);
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject, gameObject2.transform);
		EJDAAHIEEBM.Add(gameObject3);
		gameObject3.transform.localPosition = Vector3.zero;
		gameObject3.transform.Find("ring").localPosition = Vector3.zero;
		if (BCBGBNNBOLM.PMDKHFALEEJ)
		{
			IEGCIOMHDID.enabled = true;
			LALBGBMDOGJ(ADGAEJOCILH);
		}
		else
		{
			IEGCIOMHDID.enabled = false;
		}
	}

	private void CNEOEMPICIF()
	{
		if (LOHLNCNGJIK)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 等待战斗相机移动结束才能继续点击!   {BCBGBNNBOLM}    Frame: {Time.frameCount}");
			return;
		}
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onPointerClick   {BCBGBNNBOLM}    Frame: {Time.frameCount}");
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FBNCONGEAON>(LODPNJFOIBN.BattleSettingPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] [容错] 引导中出现了设置界面, 强制关掉!");
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.BattleSettingPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else if (BCBGBNNBOLM == null)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] battleGuideCmdData is null!");
		}
		else if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 全屏点击 需要等待显示时长{BCBGBNNBOLM.MHNLELMDLHI}s后才能触发点击!    Frame: {Time.frameCount}");
		}
		else if (BCBGBNNBOLM.BNFCFLKDEGN)
		{
			MDMHPFFPPGH();
		}
		else if (BCBGBNNBOLM.OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Tile)
			{
				NPOAFALLLCK();
			}
			else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.Ui)
			{
				NAEBMKMJBMF();
			}
			else if (BCBGBNNBOLM.OOKEJGOGFFC == IPPPIHHGELF.UiArea)
			{
				PDOGHNBBKLA();
			}
		}
	}

	private bool ALJFKOEHKDK()
	{
		if (BCBGBNNBOLM == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("battleGuideCmdData is null!");
			return false;
		}
		switch (BCBGBNNBOLM.EHBDABNPBDM.Item1)
		{
		case CGHOKNGIOAE.AllyFocused:
			if (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE is IMIPKEGHHMP iMIPKEGHHMP && BCBGBNNBOLM.EHBDABNPBDM.Item3 != 0 && iMIPKEGHHMP.MCGAGLHLLPG == BCBGBNNBOLM.EHBDABNPBDM.Item3)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 当前已选中策划配置角色，直接播放下一页    {BCBGBNNBOLM}    Frame:{Time.frameCount}");
				LPIJNBGEPOF();
				return false;
			}
			break;
		case CGHOKNGIOAE.PremoveSelect:
			if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI == null)
			{
				EMKPGLBFOED.CKINMDOCLOA(IADFPNDOMEK, "预移动引导时, 当前没有选中的角色!");
			}
			break;
		default:
			LoggerHelper.Error("存在未实现的定义！");
			break;
		case CGHOKNGIOAE.None:
		case CGHOKNGIOAE.EnemyFocused:
		case CGHOKNGIOAE.SkillSelectAllyConfirm:
		case CGHOKNGIOAE.SkillSelectEnemyConfirm:
		case CGHOKNGIOAE.SkillSelectGridConfirm:
		case CGHOKNGIOAE.EmbattleSelectNoneRole:
		case CGHOKNGIOAE.EmbattleSelectExistRole:
			break;
		}
		return true;
	}

	private void APMHHBLPBOO(string CKDEHPPKOEB)
	{
		Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ(CKDEHPPKOEB);
	}

	private void BBAOFLBJJBJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 收到战斗相机移动结束消息    {BCBGBNNBOLM}   Frame:{Time.frameCount}");
		BLAENEEHLKH();
		LOHLNCNGJIK = false;
	}

	private void OJLINGHEBKI()
	{
		if (string.IsNullOrEmpty(BCBGBNNBOLM.FJFJHNBDGDA) && string.IsNullOrEmpty(BCBGBNNBOLM.FOBAMNDJMAL))
		{
			NGJJHKIJHML.gameObject.SetActive(value: false);
			OHOICLOHIOE.EJIOKCJNFOL(JMIBAFKJDJF: true);
			return;
		}
		NHEEODOHOGJ(EAIBPEIAFOL, BCBGBNNBOLM);
		HADNKOFILIA.gameObject.EJIOKCJNFOL(BCBGBNNBOLM.DGFNHEKFACP);
		ALMMPFIOPIG.text = BCBGBNNBOLM.MOLMKCBPIAH;
		EAIBPEIAFOL.text = BCBGBNNBOLM.ODABMLGKIBL;
		switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
		{
		case CKAPHICAFCE.Male:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(BCBGBNNBOLM.FJFJHNBDGDA);
			break;
		case CKAPHICAFCE.Female:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(BCBGBNNBOLM.FOBAMNDJMAL);
			break;
		}
		IEGCIOMHDID.enabled = BCBGBNNBOLM.PMDKHFALEEJ;
		NGJJHKIJHML.gameObject.SetActive(value: true);
		OHOICLOHIOE.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void BLAENEEHLKH()
	{
		if (OGHNMIKFHKB != null && OGHNMIKFHKB.PKDGPAJBEAC)
		{
			OGHNMIKFHKB.OFCHJEBIIKP();
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 相机移动计时取消    {BCBGBNNBOLM}   Frame:{Time.frameCount}");
		}
	}
}
