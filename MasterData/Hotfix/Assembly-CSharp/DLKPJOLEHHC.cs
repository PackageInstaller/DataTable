using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLKPJOLEHHC : KADEMHEBALC
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CIJANMLEKGI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DLKPJOLEHHC _003C_003E4__this;

		public int pageIndex;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			DLKPJOLEHHC dLKPJOLEHHC = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					UniTask<GameObject>.Awaiter awaiter2;
					UniTask.Awaiter awaiter;
					GameObject result;
					double num3;
					switch (num)
					{
					default:
						POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
						if (dLKPJOLEHHC.NPOPPLBGGHK != null && !dLKPJOLEHHC.NPOPPLBGGHK.IsCancellationRequested)
						{
							dLKPJOLEHHC.NPOPPLBGGHK.Cancel();
						}
						POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
						dLKPJOLEHHC.BLAENEEHLKH();
						dLKPJOLEHHC.NPOPPLBGGHK = new CancellationTokenSource();
						if (pageIndex != dLKPJOLEHHC.LIMJDFENFNB)
						{
							if (pageIndex < dLKPJOLEHHC.DEOMKOCICPL.Count)
							{
								dLKPJOLEHHC.FCHGPGONDMM(KGLHBNLBMMA: false);
								dLKPJOLEHHC.CPAEECNNONN = false;
								dLKPJOLEHHC.LIMJDFENFNB = pageIndex;
								uint num2 = dLKPJOLEHHC.DEOMKOCICPL.get_Item(dLKPJOLEHHC.LIMJDFENFNB);
								Singleton<POIKMNKBCAF>.Instance.HCCMKAJFPMO(num2);
								AJIBGCKPDAN dataById = LKPKEOCIFAI.DPCJDFICLPI.GetDataById(num2);
								dLKPJOLEHHC.MBAECJPKLLA = new GNJFJGLFFEK(dataById);
								LoggerHelper.Info($"<color=cyan> [Tutorial - {dLKPJOLEHHC.IADFPNDOMEK}] GroupId: {dLKPJOLEHHC.MBAECJPKLLA.NIGNAOPNOIE}  pageId: {dLKPJOLEHHC.DEOMKOCICPL.get_Item(pageIndex)}    Frame: {Time.frameCount}</color>");
								dLKPJOLEHHC.KGPGHBLGCHM();
								awaiter2 = Singleton<POIKMNKBCAF>.Instance.EACNKANKJHI(dLKPJOLEHHC.MBAECJPKLLA.DLMGKJEOPEP, PJPIKNJBDFN: true, dLKPJOLEHHC.NPOPPLBGGHK.Token).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0206;
							}
							Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial - {dLKPJOLEHHC.IADFPNDOMEK}] 引导已经是最后一页, 但引导ui没有正常关闭!  GroupId: {dLKPJOLEHHC.MBAECJPKLLA.NIGNAOPNOIE}  pageId: {dLKPJOLEHHC.DEOMKOCICPL.get_Item(pageIndex)}");
						}
						goto end_IL_0013;
					case 0:
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0206;
					case 1:
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a7;
					case 2:
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0341;
						}
						IL_0206:
						result = awaiter2.GetResult();
						dLKPJOLEHHC.NMOLHGOHBMJ = result;
						num3 = Math.Max(dLKPJOLEHHC.MBAECJPKLLA.MHNLELMDLHI, 0.15000000596046448);
						awaiter = dLKPJOLEHHC.DPDPJPAJJIL((int)(num3 * 1000.0), 10, dLKPJOLEHHC.NPOPPLBGGHK.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_02a7;
						IL_0341:
						awaiter.GetResult();
						break;
						IL_02a7:
						awaiter.GetResult();
						dLKPJOLEHHC.FCHGPGONDMM(KGLHBNLBMMA: true);
						dLKPJOLEHHC.FBDHPGBNBBB();
						if (dLKPJOLEHHC.MBAECJPKLLA.DFDIGIEAOAI != GHNOGMEJINH.FullScreen)
						{
							break;
						}
						awaiter = dLKPJOLEHHC.LDFDKFBCNIF((int)dLKPJOLEHHC.MBAECJPKLLA.PPNDEGDCIIF * 1000, dLKPJOLEHHC.NPOPPLBGGHK.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0341;
					}
					dLKPJOLEHHC.CPAEECNNONN = true;
					POIKMNKBCAF.BCPIIMECPEP.DFIHOGBGGCL();
					DLCDMKCMHLJ dLCDMKCMHLJ = dLKPJOLEHHC.MBAECJPKLLA.HMIHLBLIIEH;
					if (dLCDMKCMHLJ == DLCDMKCMHLJ.BubbleMsg)
					{
						dLKPJOLEHHC.LPIJNBGEPOF();
					}
					else
					{
						POIKMNKBCAF.BCPIIMECPEP.MEJOIDPEHDG(dLKPJOLEHHC.NMOLHGOHBMJ);
					}
					end_IL_0013:;
				}
				catch (OperationCanceledException)
				{
					LoggerHelper.Info($"[Tutorial - {dLKPJOLEHHC.IADFPNDOMEK}] Cancel ctsForNextPage!    Frame: {Time.frameCount}");
				}
				catch (Exception aCBCOICCOFJ)
				{
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC(dLKPJOLEHHC.MBAECJPKLLA?.ToString(), aCBCOICCOFJ);
				}
				finally
				{
					if (num < 0)
					{
						dLKPJOLEHHC.NPOPPLBGGHK?.Dispose();
						dLKPJOLEHHC.NPOPPLBGGHK = null;
					}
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

	private GNJFJGLFFEK MBAECJPKLLA;

	private uint DONIJOKCEHD;

	private IList<uint> DEOMKOCICPL;

	private int LIMJDFENFNB = -1;

	private BattleGuideHighlightUI HDGHHBDFPIG;

	private Button HADNKOFILIA;

	private Text ALMMPFIOPIG;

	private Text EAIBPEIAFOL;

	private Image JIBNDNKLMPI;

	private GameObject NMOLHGOHBMJ;

	private RectTransform NGJJHKIJHML;

	private RectTransform AKELKEOAJHF;

	private RectTransform GDIOPFEDDKM;

	private POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK OGHNMIKFHKB;

	private CancellationTokenSource NPOPPLBGGHK;

	private bool PGEKOMFHJCF;

	private readonly RaycastHit[] HCGBDNOKHAD = new RaycastHit[5];

	private readonly Dictionary<uint, PathGuidance> OKNGELICHJD = new Dictionary<uint, PathGuidance>();

	private readonly Dictionary<string, DIAEJNMOHEA> MHKICOPNGCP = new Dictionary<string, DIAEJNMOHEA>();

	private bool CPAEECNNONN;

	protected override ADMOHHHBPKL IADFPNDOMEK
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void LFCAGBAKDCM(uint KFHKDLHKMLC, float LMPKNNDBFFF)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(301034u, KFHKDLHKMLC, LMPKNNDBFFF);
	}

	private void GCNLKBNHGAE()
	{
		PGEKOMFHJCF = true;
		POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
		switch (MBAECJPKLLA.DFDIGIEAOAI)
		{
		case GHNOGMEJINH.None:
		case GHNOGMEJINH.FullScreen:
		case GHNOGMEJINH.TargetUi:
		case GHNOGMEJINH.TargetTile:
			LPIJNBGEPOF();
			break;
		case GHNOGMEJINH.CameraMoveEnd:
		case GHNOGMEJINH.CharShotSuccess:
		case GHNOGMEJINH.TargetUiOpen:
		case GHNOGMEJINH.AimSuccess:
			LKOKEENDCDM();
			break;
		case GHNOGMEJINH.CharChangeSuccess:
			if (MBAECJPKLLA.HMMMOJMNDIG != 0 && FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ == MBAECJPKLLA.HMMMOJMNDIG)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 当前是目标人形, 直接触发下一页!    {MBAECJPKLLA}");
				LPIJNBGEPOF();
			}
			else
			{
				LKOKEENDCDM();
			}
			break;
		case GHNOGMEJINH.CharLeanSuccess:
			if (FONNPDOGBPC.HBLKEBDAMLG() || FONNPDOGBPC.CIBLOGJIIPA())
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 当前人形已经处于依靠状态, 直接触发下一页!    {MBAECJPKLLA}");
				LPIJNBGEPOF();
			}
			else
			{
				LKOKEENDCDM();
			}
			break;
		default:
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"尝试使用未定义的枚举NextPageTriggerType:{MBAECJPKLLA.DFDIGIEAOAI}  当前点击不会自动触发下一页.{MBAECJPKLLA}");
			break;
		}
	}

	private void GKGIDFDFIAN(bool ECACABAAFDJ, (Vector3Int, Vector3Int) MLHNKDAEFLF, string JJHIEGJDPCP)
	{
		if (ECACABAAFDJ)
		{
			if (MHKICOPNGCP.ContainsKey(JJHIEGJDPCP))
			{
				GKGIDFDFIAN(ECACABAAFDJ: false, MLHNKDAEFLF, JJHIEGJDPCP);
			}
			int fGCMPAFPBJP = MLHNKDAEFLF.Item2.x - MLHNKDAEFLF.Item1.x;
			int kLCPEBDGJAM = MLHNKDAEFLF.Item2.z - MLHNKDAEFLF.Item1.z;
			DIAEJNMOHEA dIAEJNMOHEA = AJLFJIMBBJM.IIBPCFJKPHL("Place_GuideArea", fGCMPAFPBJP, kLCPEBDGJAM);
			Vector3 iMBDBDFDNLH = OEOECJDKKGM.JBMGCHNFEPO(MLHNKDAEFLF.Item1);
			iMBDBDFDNLH.y = (float)MLHNKDAEFLF.Item1.y / 1000f;
			dIAEJNMOHEA.OPADFCOKLIM = iMBDBDFDNLH;
			MHKICOPNGCP.Add(JJHIEGJDPCP, dIAEJNMOHEA);
		}
		else if (!MHKICOPNGCP.ContainsKey(JJHIEGJDPCP))
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 尝试删除不存在的高亮格子DistrictVFX key: {JJHIEGJDPCP}    Frame: {Time.frameCount}");
		}
		else
		{
			AJLFJIMBBJM.MDOBNMNGPPI(MHKICOPNGCP.get_Item(JJHIEGJDPCP));
			MHKICOPNGCP.Remove(JJHIEGJDPCP);
		}
	}

	private void NKMMLEBLBGN(bool LHENFEFLINE)
	{
		if (!POIKMNKBCAF.OIEFCHGGDOL.LMJOHLCNKHD || MBAECJPKLLA == null)
		{
			return;
		}
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(MBAECJPKLLA.NBEHNODMOJC);
		if (dataById == null)
		{
			return;
		}
		HBBJNLLIFLC hBBJNLLIFLC = dataById.NLCEOGLCJCH;
		if (hBBJNLLIFLC == HBBJNLLIFLC.OnPlayerPositionAt)
		{
			if (!POIKMNKBCAF.OIEFCHGGDOL.NOEGJMCGKOA(MBAECJPKLLA.NBEHNODMOJC, BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL))
			{
				Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"当前位置不在可触发引导位置!    {MBAECJPKLLA}");
			}
			else if (LHENFEFLINE)
			{
				LGOPEDNPCJA();
			}
		}
		else
		{
			FCHGPGONDMM(KGLHBNLBMMA: true);
		}
	}

	private void AAGAABHDFMB()
	{
		FIAILBNLPDJ();
		AOJPJBLKCPJ(LIMJDFENFNB + 1);
	}

	private void IJLGJPMIMPC(PointerEventData IKDKPBFGCLO)
	{
		if (MBAECJPKLLA == null)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] DarkGuideCmdData is null!");
			return;
		}
		if (!MBAECJPKLLA.HIPAIGGNBMC)
		{
			GameObject gameObject = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject;
			RectTransform component = gameObject.transform.GetComponent<RectTransform>();
			Vector2 screenPoint = IKDKPBFGCLO.position + IKDKPBFGCLO.delta;
			if (!RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA))
			{
				return;
			}
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
		}
		GCNLKBNHGAE();
	}

	private void NKPGOJEOGIH()
	{
		if (string.IsNullOrEmpty(MBAECJPKLLA.FJFJHNBDGDA) && string.IsNullOrEmpty(MBAECJPKLLA.FOBAMNDJMAL))
		{
			OEGILHIJKMA(KGLHBNLBMMA: false);
			return;
		}
		HADNKOFILIA.gameObject.SetActive(MBAECJPKLLA.DGFNHEKFACP);
		ALMMPFIOPIG.text = MBAECJPKLLA.MOLMKCBPIAH;
		EAIBPEIAFOL.text = MBAECJPKLLA.ODABMLGKIBL;
		switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
		{
		case CKAPHICAFCE.Male:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(MBAECJPKLLA.FJFJHNBDGDA);
			break;
		case CKAPHICAFCE.Female:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(MBAECJPKLLA.FOBAMNDJMAL);
			break;
		}
		LJPPFIFCJCK(NGJJHKIJHML, MBAECJPKLLA.HOBPOADFJMG, MBAECJPKLLA.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
		OEGILHIJKMA(KGLHBNLBMMA: true);
	}

	private void KEOKOGHGBHF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial] 暗区重连后收到全量更新   Frame:{Time.frameCount}");
	}

	private void MIPNJLLMFOM(string FEJNILNCPEL, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG)
	{
		AAGAABHDFMB();
	}

	private void IDBGBEJHNJJ(PointerEventData DMLAAAJAFLL)
	{
		if (MBAECJPKLLA == null)
		{
			return;
		}
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (camera == null)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] MainCamera为空    Frame: {Time.frameCount}");
			return;
		}
		LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 点击Tile darkGuideCmdData.PageType：{MBAECJPKLLA.HMIHLBLIIEH}    Frame: {Time.frameCount}");
		switch (MBAECJPKLLA.HMIHLBLIIEH)
		{
		case DLCDMKCMHLJ.ShowHighlightDepotId:
		{
			int num4 = KBEBLHEANKM.GFJCCOEIJJN(camera, BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.DIMLPEDMIBI.EKJFIIHOJHE(), 1100f, KBEBLHEANKM.LNJIDJEFONH(), HCGBDNOKHAD);
			if (num4 == -1)
			{
				break;
			}
			uint num5 = OEOECJDKKGM.OOMJHFMKNCA(OEOECJDKKGM.KLOPCBPOFEP(HCGBDNOKHAD[num4].point));
			var (gEJCDPOMDOL, list) = MBAECJPKLLA.ANABLGOPADP;
			{
				foreach (uint item3 in list)
				{
					BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.LJDOEGJAKGD.PNGAIIIJGDL(gEJCDPOMDOL, item3);
					if (bDMBBEEBBJP == null)
					{
						LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 没有找到DarkUint DepotId:{list}    Frame: {Time.frameCount}");
						continue;
					}
					uint num6 = OEOECJDKKGM.OOMJHFMKNCA(bDMBBEEBBJP.COAJIAIFHLN.DGABPKALEIJ.DABFGEAIMIC());
					if (num5 != num6)
					{
						continue;
					}
					PGEKOMFHJCF = true;
					AAGAABHDFMB();
					break;
				}
				break;
			}
		}
		case DLCDMKCMHLJ.ShowHighlightGrid:
		{
			(Vector3Int, Vector3Int) tuple = MBAECJPKLLA.ACFMMNLFKFM;
			Vector3Int item = tuple.Item1;
			Vector3Int item2 = tuple.Item2;
			int num = KBEBLHEANKM.GFJCCOEIJJN(camera, BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.DIMLPEDMIBI.EKJFIIHOJHE(), 1100f, KBEBLHEANKM.LNJIDJEFONH(), HCGBDNOKHAD);
			if (num == -1)
			{
				break;
			}
			Vector3 vector = OEOECJDKKGM.KLOPCBPOFEP(HCGBDNOKHAD[num].point);
			uint hBHJPAJAFIH = OEOECJDKKGM.OOMJHFMKNCA(vector);
			if (DMAIBPDOCDD.CNEGNMJOJDI.CPFIKNHOLPH(item, item2, vector))
			{
				ushort num2 = OEOECJDKKGM.PNLPOAPCPPF(hBHJPAJAFIH);
				ushort num3 = OEOECJDKKGM.MGPCLHCKCHA(hBHJPAJAFIH);
				Vector3 position = OEOECJDKKGM.JBMGCHNFEPO(new Vector3((int)num2, vector.y, (int)num3));
				Vector3 vector2 = camera.WorldToScreenPoint(position);
				Vector2 vector3 = new Vector2(vector2.x, vector2.y);
				GEDOJPFMCMG gEDOJPFMCMG = null;
				OPDBIAMPNLO oPDBIAMPNLO = Singleton<BACPBJAAMDE>.Instance.KCDEDHOPNDN(vector3);
				if (oPDBIAMPNLO?.HLONCDAPKEE != null)
				{
					gEDOJPFMCMG = oPDBIAMPNLO.HLONCDAPKEE;
				}
				if (gEDOJPFMCMG != null)
				{
					PGEKOMFHJCF = true;
					AAGAABHDFMB();
				}
				if (gEDOJPFMCMG == null)
				{
					PGEKOMFHJCF = true;
					AAGAABHDFMB();
				}
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 点击格子 Vector2: {vector3}    Frame: {Time.frameCount}");
			}
			break;
		}
		}
	}

	private void CNKDGGHJBID()
	{
		FIAILBNLPDJ(IGFDKGHPMNP: true);
		Singleton<POIKMNKBCAF>.Instance.KIGBFEGFPLL();
	}

	private void CCDOAFJLNKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (flag && NHOPDJJKGMD(gMLPMNKCHCO.NHKPCEKHMKG))
		{
			MIPNJLLMFOM("onUIRecover", gMLPMNKCHCO);
		}
	}

	private void EILLPLMANNH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1110024u, MBAECJPKLLA.KACBGHCLJJH);
	}

	private void HPKADIOBABO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		uint bLBAOLKJKLI = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		BJDPKFNMADA(GHNOGMEJINH.CharChangeSuccess, bLBAOLKJKLI);
	}

	public DLKPJOLEHHC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		FDGMEDJLBBA = true;
	}

	private void AIDHJHDGHLE(bool ECACABAAFDJ, HJIGLKJHKBG.ICLOCKPAGAP JCGKHHDCHIB, IList<uint> PHANBIPJLDP)
	{
		foreach (uint item in PHANBIPJLDP)
		{
			BDMBBEEBBJP bDMBBEEBBJP = null;
			if (item == 0)
			{
				bDMBBEEBBJP = POIKMNKBCAF.OIEFCHGGDOL.HBAJFIIFCIK.DFKGBNLMMCG as BDMBBEEBBJP;
				if (bDMBBEEBBJP == null)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] HighlightDepotId当前没有进入到相机的DarkUnit");
					continue;
				}
			}
			else
			{
				bDMBBEEBBJP = DMAIBPDOCDD.LJDOEGJAKGD.PNGAIIIJGDL(JCGKHHDCHIB, item);
				if (bDMBBEEBBJP == null)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] HighlightDepotId没有找到DarkUnit DepotId:{item}");
					continue;
				}
			}
			bDMBBEEBBJP.DIMLPEDMIBI.OFHDJHNAEFC?.MPGBDIGEDLG(ECACABAAFDJ);
		}
	}

	private void JIKFICLMOBG(bool NBGPKFCBCMC, object DMLAAAJAFLL)
	{
		GNJFJGLFFEK gNJFJGLFFEK = (GNJFJGLFFEK)DMLAAAJAFLL;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] {gNJFJGLFFEK.HMIHLBLIIEH} 相机移动:{NBGPKFCBCMC}  GroupId:{gNJFJGLFFEK.NIGNAOPNOIE} PageId:{gNJFJGLFFEK.JIHMJKMMILL}    Frame: {Time.frameCount}");
		if (gNJFJGLFFEK.DFDIGIEAOAI == GHNOGMEJINH.CameraMoveEnd)
		{
			LPIJNBGEPOF();
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 相机移动结束自动触发下一页  GroupId:{gNJFJGLFFEK.NIGNAOPNOIE} PageId:{gNJFJGLFFEK.JIHMJKMMILL}    Frame: {Time.frameCount}");
		}
	}

	protected override bool EHILOGHDJLP()
	{
		if (!string.IsNullOrEmpty(MBAECJPKLLA.FJFJHNBDGDA) || !string.IsNullOrEmpty(MBAECJPKLLA.FOBAMNDJMAL))
		{
			LoggerHelper.Info($"[Tutorial] 存在对话框, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (NMOLHGOHBMJ != null)
		{
			LoggerHelper.Info($"[Tutorial] 存在点击按钮, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial] 引导异步处理流程中, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		return true;
	}

	private void FEHHFGIMPGK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial] 暗区重连成功   Frame:{Time.frameCount}");
		if (!POIKMNKBCAF.OIEFCHGGDOL.LMJOHLCNKHD)
		{
			return;
		}
		if (DMAIBPDOCDD.DBHMFICPLEC != null && DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"暗区重连后, 已被拉入战斗中    {MBAECJPKLLA}");
			return;
		}
		if (DEOMKOCICPL == null)
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"暗区重连后, curPageIds == null    {MBAECJPKLLA}");
			return;
		}
		bool flag = false;
		foreach (uint item in DEOMKOCICPL)
		{
			AJIBGCKPDAN dataById = LKPKEOCIFAI.DPCJDFICLPI.GetDataById(item);
			if (dataById != null && (dataById.CLKLKDNBDEC == GHNOGMEJINH.CharLeanSuccess || dataById.CLKLKDNBDEC == GHNOGMEJINH.CharShotSuccess))
			{
				flag = true;
			}
		}
		if (flag)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"暗区重连后, 当前存在依靠或射击的引导     {MBAECJPKLLA}");
		}
	}

	private void KNLMBBPJHJP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint bLBAOLKJKLI = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		BJDPKFNMADA(GHNOGMEJINH.AimSuccess, bLBAOLKJKLI);
	}

	private void GLPNOHEJACP()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LPIJNBGEPOF();
	}

	private void DEJDLDPPLMH(bool ECACABAAFDJ, uint CENPJNFMOGH)
	{
		BBEFIEJMJAM dataById = LKPKEOCIFAI.DMOGKAIAPGJ.GetDataById(CENPJNFMOGH);
		if (ECACABAAFDJ)
		{
			if (OKNGELICHJD.ContainsKey(CENPJNFMOGH))
			{
				DEJDLDPPLMH(ECACABAAFDJ: false, CENPJNFMOGH);
			}
			PathGuidance pathGuidance = new GameObject("PathGuidance").AddComponent<PathGuidance>();
			string[] array = dataById.NLNIODAMACF.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			Vector3[] array2 = new Vector3[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i].DABFGEAIMIC();
				array2[i] = vector;
			}
			pathGuidance.LPGHBBNLIFA(array2, HNLEPPBJLBO.eMoveLine);
			OKNGELICHJD.Add(CENPJNFMOGH, pathGuidance);
		}
		else if (!OKNGELICHJD.ContainsKey(CENPJNFMOGH))
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 尝试删除不存在的LineRenderer RoadId: {CENPJNFMOGH}");
		}
		else
		{
			UnityEngine.Object.Destroy(OKNGELICHJD.get_Item(CENPJNFMOGH).gameObject);
			OKNGELICHJD.Remove(CENPJNFMOGH);
		}
	}

	private void EIJMAEHCKKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (PathGuidance value in OKNGELICHJD.Values)
		{
			value.gameObject.SetActive(value: false);
		}
		foreach (DIAEJNMOHEA value2 in MHKICOPNGCP.Values)
		{
			value2.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		HDGHHBDFPIG = MLLNNPOCEDM.GetComponentInChildren<BattleGuideHighlightUI>(includeInactive: true);
		LuaBindingNew component = MLLNNPOCEDM.transform.GetComponent<LuaBindingNew>();
		EAIBPEIAFOL = component.GMBACJEEACH<Text>("m_PanelText");
		ALMMPFIOPIG = component.GMBACJEEACH<Text>("m_TextName");
		HADNKOFILIA = component.GMBACJEEACH<GFButton>("m_SkipButton");
		JIBNDNKLMPI = component.GMBACJEEACH<Image>("m_ImageAvatar");
		NGJJHKIJHML = component.GMBACJEEACH<RectTransform>("mTrans_Root");
		AKELKEOAJHF = component.JOKJKBCBJAG("m_TransAvatar") as RectTransform;
		GDIOPFEDDKM = component.JOKJKBCBJAG("GrpName") as RectTransform;
		HADNKOFILIA.onClick.AddListener(CNKDGGHJBID);
		OEGILHIJKMA(KGLHBNLBMMA: false);
	}

	protected override IList<uint> KNBMICMFPHH(uint DONIJOKCEHD)
	{
		BJHBJLKNDGN dataById = LKPKEOCIFAI.GIGIFFNMKCG.GetDataById(DONIJOKCEHD);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] GroupId:{DONIJOKCEHD} 没有对应的PageId!    Frame: {Time.frameCount}");
			return null;
		}
		return dataById.BJHIGAPDGBP;
	}

	private void GLGDMBGAJCG()
	{
		Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"过了{POIKMNKBCAF.BCPIIMECPEP.EPFFDDPADLE / 1000}s后, 没有收到暗区侧相机移动结束回调!   Frame:{Time.frameCount}");
	}

	private void MBFFCJKFKJA()
	{
		HDGHHBDFPIG.MLCBIPNBJLE(new Vector2(0f, 0f), Vector3.zero, FEIIHLLIMLL);
	}

	private void HLDONFABJGL(PointerEventData IKDKPBFGCLO)
	{
		if (NMOLHGOHBMJ == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("goTarget is null!");
			return;
		}
		if (!NMOLHGOHBMJ.activeInHierarchy)
		{
			POIKMNKBCAF.BCPIIMECPEP.AIGDFCCINAJ();
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] 目标ui处于未激活状态, 点击失败");
			return;
		}
		RectTransform component = NMOLHGOHBMJ.GetComponent<RectTransform>();
		Vector2 screenPoint = IKDKPBFGCLO.position + IKDKPBFGCLO.delta;
		if (!RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA))
		{
			return;
		}
		if (!MBAECJPKLLA.HIPAIGGNBMC)
		{
			Button component2 = NMOLHGOHBMJ.GetComponent<Button>();
			if ((bool)component2)
			{
				if (!component2.enabled)
				{
					return;
				}
				if (component2.interactable)
				{
					ExecuteEvents.Execute(component2.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
					ExecuteEvents.Execute(component2.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(component2.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
				}
			}
			else
			{
				LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] {NMOLHGOHBMJ.name}上不存在Button组件, 按钮点击触发失败! 引导页继续下一页");
			}
		}
		GCNLKBNHGAE();
	}

	protected override void BMAJHCJJHOO()
	{
		OEGILHIJKMA(KGLHBNLBMMA: false);
		JGLGHCNBABA();
		DONIJOKCEHD = 0u;
		LIMJDFENFNB = -1;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onFinishTutorial {MBAECJPKLLA}    Frame: {Time.frameCount}");
		MBAECJPKLLA = null;
		CPAEECNNONN = false;
		POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
		POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
		BLAENEEHLKH();
		if (NPOPPLBGGHK != null && !NPOPPLBGGHK.IsCancellationRequested)
		{
			NPOPPLBGGHK.Cancel();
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

	private void MDPLDBDNOAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (PathGuidance value in OKNGELICHJD.Values)
		{
			value.gameObject.SetActive(value: true);
		}
		foreach (DIAEJNMOHEA value2 in MHKICOPNGCP.Values)
		{
			value2.FPNPPHIPMGF(ECACABAAFDJ: true);
		}
	}

	private async void LKOKEENDCDM()
	{
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 等待目标事件{MBAECJPKLLA.DFDIGIEAOAI}   当前点击不会自动触发下一页.    {MBAECJPKLLA}");
	}

	private void GAEHDHFOIPD(RectTransform OFMMBJAKPIN)
	{
		HDGHHBDFPIG.MLCBIPNBJLE(OFMMBJAKPIN, FEIIHLLIMLL);
	}

	private void DEBAHMLNJGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint bLBAOLKJKLI = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		BJDPKFNMADA(GHNOGMEJINH.CharShotSuccess, bLBAOLKJKLI);
	}

	protected override void GKHEACBCKAK(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Middle || IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			return;
		}
		PGEKOMFHJCF = false;
		if (MBAECJPKLLA == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial - {IADFPNDOMEK}] onPointerClick  DarkGuideCmdData is null!");
			BMAJHCJJHOO();
			FCHGPGONDMM(KGLHBNLBMMA: false);
			return;
		}
		try
		{
			switch (MBAECJPKLLA.DFDIGIEAOAI)
			{
			case GHNOGMEJINH.None:
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] clickType为0, PageId :{MBAECJPKLLA.JIHMJKMMILL}, PageType:{MBAECJPKLLA.HMIHLBLIIEH}    Frame: {Time.frameCount}");
				break;
			case GHNOGMEJINH.FullScreen:
				if (!CPAEECNNONN)
				{
					LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 全屏点击 需要等待显示时长{MBAECJPKLLA.PPNDEGDCIIF}s后才能触发点击!    Frame: {Time.frameCount}");
				}
				else
				{
					IJLGJPMIMPC(IKDKPBFGCLO);
				}
				break;
			case GHNOGMEJINH.TargetUi:
			case GHNOGMEJINH.CharChangeSuccess:
			case GHNOGMEJINH.CharLeanSuccess:
			case GHNOGMEJINH.CharShotSuccess:
			case GHNOGMEJINH.AimSuccess:
				HLDONFABJGL(IKDKPBFGCLO);
				break;
			case GHNOGMEJINH.TargetTile:
				IDBGBEJHNJJ(IKDKPBFGCLO);
				break;
			default:
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"存在未定义的TriggerType  {MBAECJPKLLA.DFDIGIEAOAI}");
				break;
			case GHNOGMEJINH.CameraMoveEnd:
			case GHNOGMEJINH.TargetUiOpen:
				break;
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {MBAECJPKLLA}");
		}
		finally
		{
			if (!PGEKOMFHJCF)
			{
				POIKMNKBCAF.BCPIIMECPEP.AIGDFCCINAJ();
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1424u, FLIKJMKILMG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110041u, EIJMAEHCKKF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110042u, MDPLDBDNOAB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110049u, OMPGNIOEBLG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110082u, HPKADIOBABO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110083u, CBKPFCNGJEG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110084u, DEBAHMLNJGE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110085u, KNLMBBPJHJP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301081u, FLFDCHEHOOJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60002u, KEOKOGHGBHF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60008u, FEHHFGIMPGK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301044u, GODPNFBMNDC);
		PKBKGFGNFBL((uint)MMCIMBBDCPD.CEGOMBCLFEM);
	}

	private void BJDPKFNMADA(GHNOGMEJINH NMDNOHDCJJK, uint BLBAOLKJKLI)
	{
		if (POIKMNKBCAF.OIEFCHGGDOL.LMJOHLCNKHD)
		{
			if (MBAECJPKLLA == null)
			{
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial - {IADFPNDOMEK}] DarkGuideCmdData is null!   handleClickedPurposes    PageActionType:{NMDNOHDCJJK}   Param:{BLBAOLKJKLI}        Frame:{Time.frameCount}");
				BMAJHCJJHOO();
				FCHGPGONDMM(KGLHBNLBMMA: false);
			}
			else if (MBAECJPKLLA.DFDIGIEAOAI == NMDNOHDCJJK && (MBAECJPKLLA.HMMMOJMNDIG == 0 || MBAECJPKLLA.HMMMOJMNDIG == BLBAOLKJKLI))
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] {MBAECJPKLLA.NLEKICALNGC()}   {MBAECJPKLLA}");
				LPIJNBGEPOF();
			}
		}
	}

	private void OMPGNIOEBLG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<uint, PathGuidance> item in OKNGELICHJD)
		{
			UnityEngine.Object.Destroy(item.Value);
		}
		OKNGELICHJD.Clear();
		foreach (KeyValuePair<string, DIAEJNMOHEA> item2 in MHKICOPNGCP)
		{
			AJLFJIMBBJM.MDOBNMNGPPI(item2.Value);
		}
		MHKICOPNGCP.Clear();
		JGLGHCNBABA();
	}

	public void PKBKGFGNFBL(uint DONIJOKCEHD)
	{
		this.DONIJOKCEHD = DONIJOKCEHD;
		LIMJDFENFNB = -1;
		MBAECJPKLLA = null;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] Set darkGuideCmdData = null GroupId: {DONIJOKCEHD}    Frame: {Time.frameCount}");
	}

	private void FBDHPGBNBBB()
	{
		if (MBAECJPKLLA == null)
		{
			return;
		}
		if (MBAECJPKLLA.PBKAEAIGMIM != 0)
		{
			if (NMOLHGOHBMJ == null)
			{
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("目标ui未找到，无法添加框选特效");
				return;
			}
			MKLGCPMBMJM(MBAECJPKLLA.PBKAEAIGMIM, NMOLHGOHBMJ, MBAECJPKLLA.IEGMBBIOBEE);
		}
		switch (MBAECJPKLLA.HMIHLBLIIEH)
		{
		case DLCDMKCMHLJ.Ppt:
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)MBAECJPKLLA.CPAOKIGOKBK;
			dLHAOHNLNBL.EKNGGLBKLLF = GLPNOHEJACP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			FCHGPGONDMM(KGLHBNLBMMA: false);
			break;
		}
		case DLCDMKCMHLJ.CameraMoveDeportId:
			var (iCLOCKPAGAP, num) = MBAECJPKLLA.MKDJJAMHKKA;
			if (num == 0)
			{
				object obj = POIKMNKBCAF.OIEFCHGGDOL.HBAJFIIFCIK?.DFKGBNLMMCG;
				if (obj is BDMBBEEBBJP jENCAPAELCK)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1110019u, new DBIOELEPJLI(jENCAPAELCK, MBAECJPKLLA, JIKFICLMOBG));
					LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] CameraMoveDeportId DepotId: {num} DepotType: {iCLOCKPAGAP}    Frame: {Time.frameCount}");
					NLBPGBGHMEK();
				}
				else if (obj == null)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] CameraMoveDeportId  当前看到的depotId为空    Frame: {Time.frameCount}");
				}
				else
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] CameraMoveDeportId  当前上下文DarkUnit是未定义的查找类型{obj.GetType()}    Frame: {Time.frameCount}");
				}
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1110019u, new DBIOELEPJLI(num, iCLOCKPAGAP, MBAECJPKLLA, JIKFICLMOBG));
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] CameraMoveDeportId DepotId: {num} DepotType: {iCLOCKPAGAP}    Frame: {Time.frameCount}");
				NLBPGBGHMEK();
			}
			break;
		case DLCDMKCMHLJ.CameraMoveWorldPos:
		{
			Vector3 vector = MBAECJPKLLA.NIOAJPLOEMC;
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] CameraMoveWorldPos targetPos: {vector}    Frame: {Time.frameCount}");
			Singleton<MessageSystemEx>.Instance.SendMessage(1110019u, new APLJMLNLFKN(vector, MBAECJPKLLA, JIKFICLMOBG));
			NLBPGBGHMEK();
			break;
		}
		case DLCDMKCMHLJ.CameraMoveMainPlayer:
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] CameraMoveMainPlayer    Frame: {Time.frameCount}");
			Singleton<MessageSystemEx>.Instance.SendMessage(1110019u, new ODIMBNOADFP(MBAECJPKLLA, JIKFICLMOBG));
			NLBPGBGHMEK();
			break;
		case DLCDMKCMHLJ.ShowPathGuidance:
			DEJDLDPPLMH(ECACABAAFDJ: true, MBAECJPKLLA.JLNFMBKHOJI);
			break;
		case DLCDMKCMHLJ.HidePathGuidance:
			DEJDLDPPLMH(ECACABAAFDJ: false, MBAECJPKLLA.JLNFMBKHOJI);
			break;
		case DLCDMKCMHLJ.ShowHighlightDepotId:
			var (jCGKHHDCHIB2, pHANBIPJLDP2) = MBAECJPKLLA.ANABLGOPADP;
			AIDHJHDGHLE(ECACABAAFDJ: true, jCGKHHDCHIB2, pHANBIPJLDP2);
			break;
		case DLCDMKCMHLJ.HideHighlightDepotId:
			var (jCGKHHDCHIB, pHANBIPJLDP) = MBAECJPKLLA.ANABLGOPADP;
			AIDHJHDGHLE(ECACABAAFDJ: false, jCGKHHDCHIB, pHANBIPJLDP);
			break;
		case DLCDMKCMHLJ.ShowHighlightGrid:
			GKGIDFDFIAN(ECACABAAFDJ: true, MBAECJPKLLA.ACFMMNLFKFM, MBAECJPKLLA.NHIIHKLLABF);
			break;
		case DLCDMKCMHLJ.HideHighlightGrid:
			GKGIDFDFIAN(ECACABAAFDJ: false, MBAECJPKLLA.ACFMMNLFKFM, MBAECJPKLLA.NHIIHKLLABF);
			break;
		case DLCDMKCMHLJ.BubbleMsg:
			var (kFHKDLHKMLC, lMPKNNDBFFF) = MBAECJPKLLA.KKHMELCBAFA;
			LFCAGBAKDCM(kFHKDLHKMLC, lMPKNNDBFFF);
			break;
		case DLCDMKCMHLJ.ClippingMask:
			if (NMOLHGOHBMJ == null)
			{
				LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] ClippingMask的目标UI 为空");
				return;
			}
			GAEHDHFOIPD(NMOLHGOHBMJ.GetComponent<RectTransform>());
			break;
		default:
			LoggerHelper.Error(string.Format("[Tutorial - {0}] 未实现对应引导页{1}类型：{2}", IADFPNDOMEK, "PageType", MBAECJPKLLA.HMIHLBLIIEH));
			break;
		case DLCDMKCMHLJ.None:
			break;
		}
		NKPGOJEOGIH();
		EILLPLMANNH();
		Singleton<MessageSystemEx>.Instance.SendMessage(301028u, IADFPNDOMEK, MBAECJPKLLA.JIHMJKMMILL);
	}

	private void CBKPFCNGJEG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint bLBAOLKJKLI = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		BJDPKFNMADA(GHNOGMEJINH.CharLeanSuccess, bLBAOLKJKLI);
	}

	[AsyncStateMachine(typeof(CIJANMLEKGI))]
	private UniTaskVoid AOJPJBLKCPJ(int NPIKBOHEJED)
	{
		CIJANMLEKGI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.pageIndex = NPIKBOHEJED;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void FIAILBNLPDJ(bool IGFDKGHPMNP = false)
	{
		if (MBAECJPKLLA == null)
		{
			EMKPGLBFOED.CKINMDOCLOA("尝试关闭 darkGuideCmdData is null的页???");
			return;
		}
		if (MBAECJPKLLA.MAFCOOCCNNC)
		{
			List<uint> list = MBAECJPKLLA.KBOHHHCGPCA.ToList();
			list.Add(DONIJOKCEHD);
			Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(list, IADFPNDOMEK);
		}
		bool oEGCNIKIGCE = !MBAECJPKLLA.DGFNHEKFACP;
		uint pKLHLHFFCLD = 1u;
		if (LIMJDFENFNB == 0)
		{
			pKLHLHFFCLD = 0u;
		}
		else if (LIMJDFENFNB == DEOMKOCICPL.Count - 1)
		{
			pKLHLHFFCLD = 2u;
		}
		IHLIFMDAJCD.PKBKGFGNFBL(MBAECJPKLLA, IGFDKGHPMNP, oEGCNIKIGCE, pKLHLHFFCLD, (uint)DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM, DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF);
		KHKBNDHAHPG.NGKDJOAJPGD = IHLIFMDAJCD;
		Singleton<MessageSystemEx>.Instance.SendMessage(KHKBNDHAHPG);
		JGLGHCNBABA();
	}

	private void BLAENEEHLKH()
	{
		if (OGHNMIKFHKB != null && OGHNMIKFHKB.PKDGPAJBEAC)
		{
			OGHNMIKFHKB.OFCHJEBIIKP();
			LoggerHelper.Info($"[Tutorial] 暗区镜头移动, 容错计时取消   Frame:{Time.frameCount}");
		}
	}

	private void GODPNFBMNDC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NKMMLEBLBGN(LHENFEFLINE: false);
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

	protected override void FALCDMCOLAO()
	{
		JGLGHCNBABA();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, FLIKJMKILMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110041u, EIJMAEHCKKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110042u, MDPLDBDNOAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110049u, OMPGNIOEBLG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110082u, HPKADIOBABO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110083u, CBKPFCNGJEG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110084u, DEBAHMLNJGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110085u, KNLMBBPJHJP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301081u, FLFDCHEHOOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(60002u, KEOKOGHGBHF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(60008u, FEHHFGIMPGK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301044u, GODPNFBMNDC);
		base.FALCDMCOLAO();
	}

	private void OEGILHIJKMA(bool KGLHBNLBMMA)
	{
		NGJJHKIJHML.gameObject.SetActive(KGLHBNLBMMA);
	}

	private void JGLGHCNBABA()
	{
		NMOLHGOHBMJ = null;
		MBFFCJKFKJA();
		FDOCGMJCEED();
		foreach (UnityEngine.Object item in JNLCGEAMOMI)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		JNLCGEAMOMI.Clear();
	}

	public override void POCADIOFKLJ()
	{
		HEIOIBOCHLK();
	}

	private void FLFDCHEHOOJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.PGLIFEADPLM;
		BJDPKFNMADA(GHNOGMEJINH.TargetUiOpen, (uint)gMLPMNKCHCO.NHKPCEKHMKG);
	}

	private bool NHOPDJJKGMD(int NEJIDECLNML)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void LOJADBNIOPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (NHOPDJJKGMD(gMLPMNKCHCO.NHKPCEKHMKG))
		{
			MIPNJLLMFOM("onUIBackForm", gMLPMNKCHCO);
		}
	}

	private void LGOPEDNPCJA()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC != null && DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			Singleton<POIKMNKBCAF>.Instance.LADMJKGGDBJ($"不可还原当前的Cover的引导, 已被拉入战斗中    {MBAECJPKLLA}");
			return;
		}
		bool flag = false;
		foreach (uint item in DEOMKOCICPL)
		{
			AJIBGCKPDAN dataById = LKPKEOCIFAI.DPCJDFICLPI.GetDataById(item);
			if (dataById != null && (dataById.CLKLKDNBDEC == GHNOGMEJINH.CharLeanSuccess || dataById.CLKLKDNBDEC == GHNOGMEJINH.CharShotSuccess))
			{
				flag = true;
			}
		}
		if (flag)
		{
			LoggerHelper.Info($"[Tutorial] 还原当前的Cover的引导    {MBAECJPKLLA}");
			JGLGHCNBABA();
			PKBKGFGNFBL(MBAECJPKLLA.NIGNAOPNOIE);
			OOBMAFNFHCM();
		}
	}

	private void NLBPGBGHMEK()
	{
		if (MBAECJPKLLA.DFDIGIEAOAI == GHNOGMEJINH.CameraMoveEnd)
		{
			LoggerHelper.Info($"[Tutorial] 暗区镜头移动, 开始容错计时   Frame:{Time.frameCount}");
			OGHNMIKFHKB?.OFCHJEBIIKP();
			OGHNMIKFHKB = new POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK(GLGDMBGAJCG);
			OGHNMIKFHKB.Start();
		}
	}

	protected override void IAGLIDFNKFO(bool KGLHBNLBMMA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (true)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void FLIKJMKILMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (NHOPDJJKGMD(gMLPMNKCHCO.NHKPCEKHMKG))
		{
			MIPNJLLMFOM("onUIShowStart", gMLPMNKCHCO);
		}
	}

	private void HNLPNIFPNNG()
	{
		FIAILBNLPDJ();
		Singleton<POIKMNKBCAF>.Instance.IJDMNONJGDJ();
	}

	private void OGOHBLMDKKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != gMLPMNKCHCO.NHKPCEKHMKG) && NHOPDJJKGMD(gMLPMNKCHCO.NHKPCEKHMKG))
		{
			MIPNJLLMFOM("onUIShowTop", gMLPMNKCHCO);
		}
	}

	private void KGPGHBLGCHM()
	{
		if (MBAECJPKLLA.ABJNGLFKMGK != null && MBAECJPKLLA.ABJNGLFKMGK.Count != 0)
		{
			if (!Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(IADFPNDOMEK, MBAECJPKLLA.JIHMJKMMILL))
			{
				Singleton<BPEPFPEMNPD>.Instance.GIDJHHNGOFP(MBAECJPKLLA.JIHMJKMMILL, IADFPNDOMEK);
				LoggerHelper.Info($"<color=red> [Tutorial - {IADFPNDOMEK}] 发送道具 ItemId:{MBAECJPKLLA.ABJNGLFKMGK}    Frame: {Time.frameCount}</color>");
			}
			else
			{
				LoggerHelper.Info($"<color=red> [Tutorial - {IADFPNDOMEK}] 道具已发送过 ItemId:{MBAECJPKLLA.ABJNGLFKMGK}    Frame: {Time.frameCount}</color>");
			}
		}
	}
}
