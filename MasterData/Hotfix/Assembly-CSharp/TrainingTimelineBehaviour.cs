using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommonFrameWork;
using CriTimeline.Atom;
using CriWare.CriTimeline.Atom;
using Framework.Model;
using GF2.Timeline;
using LogEngine;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public sealed class TrainingTimelineBehaviour : BarrackTrainingTimelineBase
{
	[CompilerGenerated]
	private sealed class GHOPFIFFCBM
	{
		public EOICOPLMKAL gunCmdData;

		public TrainingTimelineBehaviour _003C_003E4__this;

		public Action<bool> onCompleted;

		internal void DJFFMMLPNPO(bool suc, GameObject gunGo)
		{
			LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:26] 整备室TL:InitAsync2{gunCmdData?.IHCHOJFOAAJ ?? 0} t={Time.realtimeSinceStartup:F3}");
			if (suc)
			{
				gunGo.transform.SetParent(_003C_003E4__this.transform);
				gunGo.transform.localPosition = Vector3.zero;
				_003C_003E4__this.ONGNMBOGCLE(gunCmdData.GOOJKACKHMK, gunGo);
				ModelLgpBehaviour component = gunGo.GetComponent<ModelLgpBehaviour>();
				_003C_003E4__this.HDPIPHPJHBL(gunCmdData, gunGo, LHAKAMMMCHM: true);
				_003C_003E4__this.BKLNOBHICGJ();
				OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(gunCmdData.BOHJCMEPBHO);
				if (dataById != null)
				{
					_003C_003E4__this.NJGKEBFBJGB(gunGo, component, dataById, gunCmdData.AEHJFOBNOHA(), gunCmdData.GKPPPLJANMI());
				}
				TransformConstraint componentInChildren = gunGo.GetComponentInChildren<TransformConstraint>();
				if ((bool)componentInChildren)
				{
					UnityEngine.Object.Destroy(componentInChildren);
				}
				_003C_003E4__this.JMCJNKLDPPN(gunGo);
				OCPKOJOMJJE.IBHLNCGFODE(gunGo, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				_003C_003E4__this.HABNMDKHLEP(gunCmdData, gunGo);
				_003C_003E4__this.DKNCICMBJNC(gunCmdData);
				_003C_003E4__this.OGKFLIFCLFL(gunCmdData);
				_003C_003E4__this.IKKBLBEEAGM(gunCmdData);
				_003C_003E4__this.ICHNEEJOAPC(gunCmdData);
				gunGo.GetComponent<GunEffectSetting>()?.GHDLKHFHMOC((uint)gunCmdData.IHCHOJFOAAJ, DMJKOKHDICF.Hide);
				onCompleted?.Invoke(obj: true);
			}
		}

		public GHOPFIFFCBM()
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
	private sealed class GDOCIGBNKFD
	{
		public EOICOPLMKAL gunCmdData;

		public TrainingTimelineBehaviour _003C_003E4__this;

		public Action<bool, GameObject> onLoadEnd;

		public GDOCIGBNKFD()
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

		internal void KNOEMNEBDKK(string path, UnityEngine.Object obj, object userData)
		{
			LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:103] 整备室TL:instantiateGunAsync2{gunCmdData?.IHCHOJFOAAJ ?? 0} {path} t={Time.realtimeSinceStartup:F3}");
			GameObject gameObject = obj as GameObject;
			if ((bool)gameObject)
			{
				_003C_003E4__this.CCJJFEICGBO.Add(gameObject);
				Animator component = gameObject.GetComponent<Animator>();
				if ((bool)component)
				{
					component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				}
				LookAtIK component2 = gameObject.GetComponent<LookAtIK>();
				if ((bool)component2)
				{
					component2.enabled = false;
				}
				LookAtIKFixer component3 = gameObject.GetComponent<LookAtIKFixer>();
				if ((bool)component3)
				{
					component3.enabled = false;
				}
				MorphController component4 = gameObject.GetComponent<MorphController>();
				if ((bool)component4)
				{
					component4.enabled = false;
				}
				OCPKOJOMJJE.AABFLHBICFC(gameObject, 0, DPAAPGDMIKK.HOHCDIKOPPK(gunCmdData.BOHJCMEPBHO, 0u));
				onLoadEnd?.Invoke(arg1: true, gameObject);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PLMMAGOMBKF
	{
		public uint audioWeaponTypeId;

		public uint[] audioWeaponPartTypeId;

		public GameObject sourceObject;

		public uint audioWeaponSkinId;

		public List<uint> audioWeaponPartSkinId;
	}

	[CompilerGenerated]
	private readonly PNBBIBINLHI LIKOHIPHPHM__BackingField = PNBBIBINLHI.Training;

	public override PNBBIBINLHI APDEAGJFCDI
	{
		[CompilerGenerated]
		get
		{
			return LIKOHIPHPHM__BackingField;
		}
	}

	private void DKNCICMBJNC(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null || GJLMNAGABCP == null)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		if (HFFBNOLPGEK.GOOJKACKHMK == null)
		{
			LoggerHelper.Error($"子弹掉落特效替换失败, WeaponData is null! {HFFBNOLPGEK}");
			return;
		}
		uint num = 0u;
		if (HFFBNOLPGEK.GOOJKACKHMK.PPELAJBDGDG == 0)
		{
			num = HFFBNOLPGEK.GOOJKACKHMK.JKBFIAPPDKF?.ALDPPDAJBDK ?? 0;
		}
		else
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(HFFBNOLPGEK.GOOJKACKHMK.PPELAJBDGDG);
			if (dataById != null)
			{
				num = ((dataById.CHNGIMPJNKH == 0) ? dataById.ALDPPDAJBDK : (LKPKEOCIFAI.DGINJBPBGEM.GetDataById(dataById.CHNGIMPJNKH)?.ALDPPDAJBDK ?? 0));
			}
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!outputTrack.name.Contains("BulletDropEffect"))
			{
				continue;
			}
			if (outputTrack.name.Contains("Extra"))
			{
				WeaponAssembler component = (GJLMNAGABCP.GetGenericBinding(outputTrack) as ModelLgpBehaviour).GetComponent<WeaponAssembler>();
				outputTrack.muted = component.SilencerDis == 0f;
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (!(clip.asset is LoadEffectClip loadEffectClip))
				{
					continue;
				}
				if (num == 0)
				{
					loadEffectClip.LoadEffectEntityList.Clear();
					continue;
				}
				EIJBMFNOAEM dataById2 = LKPKEOCIFAI.KKMDFAHBMLF.GetDataById(num);
				if (dataById2 == null)
				{
					return;
				}
				if (string.IsNullOrWhiteSpace(dataById2.DMLMEKCKICG))
				{
					LoggerHelper.Error($"[策划配表bug] bulletTypeId：{dataById2.LKKDKMMMOKM}中的res_path是空！");
					continue;
				}
				GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/ArtsResource/Effect/" + dataById2.DMLMEKCKICG.Replace('\\', '/') + ".prefab");
				if (gameObject == null)
				{
					LoggerHelper.Error($"[策划配表bug] bulletTypeId：{dataById2.LKKDKMMMOKM}中的res_path的资源未找到！");
					continue;
				}
				loadEffectClip.LoadEffectEntityList.Clear();
				loadEffectClip.LoadEffectEntityList.Add(gameObject);
				JNLCGEAMOMI.Add(gameObject);
			}
		}
	}

	private void ICHNEEJOAPC(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK != null)
		{
			GBPICLDNMDJ lDAMKCKCHFA = new GBPICLDNMDJ
			{
				GEHDGIPELJC = HFFBNOLPGEK.GEHDGIPELJC
			};
			AKLDDIPLEHF.ICHNEEJOAPC(GJLMNAGABCP, lDAMKCKCHFA);
		}
	}

	protected override void BGAMEHBEONP()
	{
		base.BGAMEHBEONP();
	}

	private void IKKBLBEEAGM(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null || GJLMNAGABCP == null || GJLMNAGABCP.playableAsset as TimelineAsset == null || HFFBNOLPGEK.GOOJKACKHMK == null)
		{
			return;
		}
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (!(output.sourceObject is SkipBarrackTimeTrack skipBarrackTimeTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in skipBarrackTimeTrack.GetClips())
			{
				SkipBarrackTimeAsset skipBarrackTimeAsset = clip.asset as SkipBarrackTimeAsset;
				if (skipBarrackTimeAsset != null)
				{
					skipBarrackTimeAsset.EEPNONGJHII()?.CJOFACMEMFH(HFFBNOLPGEK.GOOJKACKHMK.CMJCEJMNODO);
					return;
				}
			}
		}
	}

	private void HDPIPHPJHBL(EOICOPLMKAL HFFBNOLPGEK, GameObject ALCHHMLONEK, bool LHAKAMMMCHM = false)
	{
		GunEffectSetting gunEffectSetting = ALCHHMLONEK.GGIKAPJFCNL<GunEffectSetting>();
		if (gunEffectSetting == null)
		{
			LoggerHelper.Error("BarrackModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
		}
		else if (HFFBNOLPGEK == null || HFFBNOLPGEK.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
		{
			gunEffectSetting.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
		}
		else
		{
			gunEffectSetting.HDPIPHPJHBL(LHAKAMMMCHM, HFFBNOLPGEK?.OCKHIGMCDLE ?? 0);
		}
	}

	private async Task<GameObject> ONGNMBOGCLE(CCLIEPEBJPB GCJKPDLBMCJ, GameObject KFGDHNELEOC)
	{
		if (GCJKPDLBMCJ == null)
		{
			return null;
		}
		HGMCBKNLAEM eGPCDADEGAM = GCJKPDLBMCJ.HGMCBKNLAEM;
		PFINFPEHDME pFINFPEHDME = await EKKKPNLJHHA.HKLKNDGMIDF(NGPFJAOCAOD.TrainingAssembler, KFGDHNELEOC, eGPCDADEGAM).MJPFBJJGMND();
		GameObject lIAEABPMINF = pFINFPEHDME.LIAEABPMINF;
		lIAEABPMINF.transform.SetParent(transform);
		lIAEABPMINF.transform.localPosition = Vector3.zero;
		CCJJFEICGBO.Add(lIAEABPMINF);
		return pFINFPEHDME.LIAEABPMINF;
	}

	protected override void ACMCJCLEPDC()
	{
		base.ACMCJCLEPDC();
	}

	private void OGKFLIFCLFL(EOICOPLMKAL HFFBNOLPGEK)
	{
		FEBFGMODJPK.OGKFLIFCLFL(GJLMNAGABCP, HFFBNOLPGEK.BOHJCMEPBHO);
	}

	public void FDLJEHIMFAD(EOICOPLMKAL HFFBNOLPGEK, Action<bool> HNLPNIFPNNG)
	{
		GHOPFIFFCBM CS_0024_003C_003E8__locals29 = new GHOPFIFFCBM();
		CS_0024_003C_003E8__locals29.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.onCompleted = HNLPNIFPNNG;
		LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:23] 整备室TL:InitAsync1{CS_0024_003C_003E8__locals29.gunCmdData?.IHCHOJFOAAJ ?? 0} t={Time.realtimeSinceStartup:F3}");
		transform.position = new Vector3(0f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NBONCABLKHG, 0f);
		BMDEGMMLGNP(CS_0024_003C_003E8__locals29.gunCmdData, (bool suc, GameObject gunGo) =>
		{
			LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:26] 整备室TL:InitAsync2{CS_0024_003C_003E8__locals29.gunCmdData?.IHCHOJFOAAJ ?? 0} t={Time.realtimeSinceStartup:F3}");
			if (suc)
			{
				gunGo.transform.SetParent(CS_0024_003C_003E8__locals29._003C_003E4__this.transform);
				gunGo.transform.localPosition = Vector3.zero;
				CS_0024_003C_003E8__locals29._003C_003E4__this.ONGNMBOGCLE(CS_0024_003C_003E8__locals29.gunCmdData.GOOJKACKHMK, gunGo);
				ModelLgpBehaviour component = gunGo.GetComponent<ModelLgpBehaviour>();
				CS_0024_003C_003E8__locals29._003C_003E4__this.HDPIPHPJHBL(CS_0024_003C_003E8__locals29.gunCmdData, gunGo, LHAKAMMMCHM: true);
				CS_0024_003C_003E8__locals29._003C_003E4__this.BKLNOBHICGJ();
				OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals29.gunCmdData.BOHJCMEPBHO);
				if (dataById != null)
				{
					CS_0024_003C_003E8__locals29._003C_003E4__this.NJGKEBFBJGB(gunGo, component, dataById, CS_0024_003C_003E8__locals29.gunCmdData.AEHJFOBNOHA(), CS_0024_003C_003E8__locals29.gunCmdData.GKPPPLJANMI());
				}
				TransformConstraint componentInChildren = gunGo.GetComponentInChildren<TransformConstraint>();
				if ((bool)componentInChildren)
				{
					UnityEngine.Object.Destroy(componentInChildren);
				}
				CS_0024_003C_003E8__locals29._003C_003E4__this.JMCJNKLDPPN(gunGo);
				OCPKOJOMJJE.IBHLNCGFODE(gunGo, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				CS_0024_003C_003E8__locals29._003C_003E4__this.HABNMDKHLEP(CS_0024_003C_003E8__locals29.gunCmdData, gunGo);
				CS_0024_003C_003E8__locals29._003C_003E4__this.DKNCICMBJNC(CS_0024_003C_003E8__locals29.gunCmdData);
				CS_0024_003C_003E8__locals29._003C_003E4__this.OGKFLIFCLFL(CS_0024_003C_003E8__locals29.gunCmdData);
				CS_0024_003C_003E8__locals29._003C_003E4__this.IKKBLBEEAGM(CS_0024_003C_003E8__locals29.gunCmdData);
				CS_0024_003C_003E8__locals29._003C_003E4__this.ICHNEEJOAPC(CS_0024_003C_003E8__locals29.gunCmdData);
				gunGo.GetComponent<GunEffectSetting>()?.GHDLKHFHMOC((uint)CS_0024_003C_003E8__locals29.gunCmdData.IHCHOJFOAAJ, DMJKOKHDICF.Hide);
				CS_0024_003C_003E8__locals29.onCompleted?.Invoke(obj: true);
			}
		});
	}

	private void HABNMDKHLEP(EOICOPLMKAL HFFBNOLPGEK, GameObject GMGFIDINPKJ)
	{
		PLMMAGOMBKF pLMMAGOMBKF = default;
		pLMMAGOMBKF.sourceObject = GMGFIDINPKJ;
		if (HFFBNOLPGEK == null || pLMMAGOMBKF.sourceObject == null)
		{
			return;
		}
		pLMMAGOMBKF.audioWeaponTypeId = HFFBNOLPGEK.GOOJKACKHMK.JKBFIAPPDKF.GAOLLCBEAPP;
		pLMMAGOMBKF.audioWeaponPartTypeId = Array.Empty<uint>();
		List<PACDLCIAFCK> list = HFFBNOLPGEK.GOOJKACKHMK.BNNAFAOJJNA;
		if (list != null)
		{
			pLMMAGOMBKF.audioWeaponPartTypeId = new uint[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != null)
				{
					pLMMAGOMBKF.audioWeaponPartTypeId[i] = list.get_Item(i).CCHKHABFNNM / 1000;
				}
			}
		}
		pLMMAGOMBKF.audioWeaponSkinId = HFFBNOLPGEK.GOOJKACKHMK.HGMCBKNLAEM.BJBBGOFLBJE;
		pLMMAGOMBKF.audioWeaponPartSkinId = HFFBNOLPGEK.GOOJKACKHMK.HGMCBKNLAEM.FHEPNMNJANI();
		if (!GJLMNAGABCP)
		{
			return;
		}
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			UnityEngine.Object sourceObject = output.sourceObject;
			if ((object)sourceObject == null)
			{
				continue;
			}
			if (!(sourceObject is CriAtomTriggerTrack criAtomTriggerTrack))
			{
				if (sourceObject is CriAtomTrack criAtomTrack)
				{
					BFKOFDCNBGA(criAtomTrack.GetClips(), ref pLMMAGOMBKF);
				}
			}
			else
			{
				BFKOFDCNBGA(criAtomTriggerTrack.GetClips(), ref pLMMAGOMBKF);
			}
		}
	}

	[CompilerGenerated]
	internal static void BFKOFDCNBGA(IEnumerable<TimelineClip> BIKLMOOONNP, ref PLMMAGOMBKF P_1)
	{
		foreach (TimelineClip item in BIKLMOOONNP)
		{
			UnityEngine.Object asset = item.asset;
			if ((object)asset == null)
			{
				continue;
			}
			if (!(asset is CriAtomClip criAtomClip))
			{
				if (asset is CriAtomTriggerAsset criAtomTriggerAsset)
				{
					criAtomTriggerAsset.audioWeaponTypeId = P_1.audioWeaponTypeId;
					criAtomTriggerAsset.audioWeaponPartTypeId = P_1.audioWeaponPartTypeId;
					criAtomTriggerAsset.sourceObject = P_1.sourceObject;
					criAtomTriggerAsset.audioWeaponSkinId = P_1.audioWeaponSkinId;
					criAtomTriggerAsset.audioWeaponPartSkinId = P_1.audioWeaponPartSkinId;
				}
			}
			else
			{
				criAtomClip.audioWeaponTypeId = P_1.audioWeaponTypeId;
				criAtomClip.audioWeaponPartTypeId = P_1.audioWeaponPartTypeId;
				criAtomClip.sourceObject = P_1.sourceObject;
				criAtomClip.audioWeaponSkinId = P_1.audioWeaponSkinId;
				criAtomClip.audioWeaponPartSkinId = P_1.audioWeaponPartSkinId;
			}
		}
	}

	private void JMCJNKLDPPN(GameObject PJIBLJBPEAO, int MGGLMBMIOLE = 0)
	{
		LODCustomGroup component = PJIBLJBPEAO.GetComponent<LODCustomGroup>();
		if ((bool)component)
		{
			component.MLMEEEDKBPA(DEGIKJNDPNE: true);
			component.FMIGCLBEFLP(MGGLMBMIOLE, BOGLNCMNGGG: false);
			component.FOILKELLMPC(MGGLMBMIOLE);
		}
		else
		{
			LoggerHelper.Error("没有找到组件LODCustomGroup!");
		}
	}

	private void BMDEGMMLGNP(EOICOPLMKAL HFFBNOLPGEK, Action<bool, GameObject> FLPANAKLCEF)
	{
		GDOCIGBNKFD CS_0024_003C_003E8__locals12 = new GDOCIGBNKFD();
		CS_0024_003C_003E8__locals12.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.onLoadEnd = FLPANAKLCEF;
		if (CS_0024_003C_003E8__locals12.gunCmdData == null)
		{
			CS_0024_003C_003E8__locals12.onLoadEnd?.Invoke(arg1: false, null);
			return;
		}
		LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:96] 整备室TL:instantiateGunAsync1{CS_0024_003C_003E8__locals12.gunCmdData?.IHCHOJFOAAJ ?? 0} t={Time.realtimeSinceStartup:F3}");
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals12.gunCmdData.BOHJCMEPBHO);
		string cLPIBAHMDDP = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.DHHOFLAJEIH).IHOPFHFDILB(CS_0024_003C_003E8__locals12.gunCmdData.GEHDGIPELJC);
		Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(cLPIBAHMDDP, (string path, UnityEngine.Object obj, object userData) =>
		{
			LoggerHelper.Info($"[TrainingTimelineBehaviour.cs:103] 整备室TL:instantiateGunAsync2{CS_0024_003C_003E8__locals12.gunCmdData?.IHCHOJFOAAJ ?? 0} {path} t={Time.realtimeSinceStartup:F3}");
			GameObject gameObject = obj as GameObject;
			if ((bool)gameObject)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.CCJJFEICGBO.Add(gameObject);
				Animator component = gameObject.GetComponent<Animator>();
				if ((bool)component)
				{
					component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				}
				LookAtIK component2 = gameObject.GetComponent<LookAtIK>();
				if ((bool)component2)
				{
					component2.enabled = false;
				}
				LookAtIKFixer component3 = gameObject.GetComponent<LookAtIKFixer>();
				if ((bool)component3)
				{
					component3.enabled = false;
				}
				MorphController component4 = gameObject.GetComponent<MorphController>();
				if ((bool)component4)
				{
					component4.enabled = false;
				}
				OCPKOJOMJJE.AABFLHBICFC(gameObject, 0, DPAAPGDMIKK.HOHCDIKOPPK(CS_0024_003C_003E8__locals12.gunCmdData.BOHJCMEPBHO, 0u));
				CS_0024_003C_003E8__locals12.onLoadEnd?.Invoke(arg1: true, gameObject);
			}
		});
	}
}
