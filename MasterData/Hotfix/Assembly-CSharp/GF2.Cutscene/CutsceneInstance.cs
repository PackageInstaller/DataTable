using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[RequireComponent(typeof(PlayableDirector))]
public class CutsceneInstance : MonoBehaviour, IPMMENMINMA, INotificationReceiver
{
	[CompilerGenerated]
	private sealed class EBAKNHDCKME : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CutsceneInstance _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EBAKNHDCKME(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CutsceneInstance cutsceneInstance = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				cutsceneInstance.EOAJPFMPHOC.Play();
				if (cutsceneInstance.IsHideModel)
				{
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO.gameObject.transform.position = new Vector3(0f, -1000f, 0f);
				}
				if (!cutsceneInstance.OngoingAutoCamera)
				{
					Singleton<OGNDAJIEOHA>.Instance.FAGJOOGJMAL = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(101052u, null);
				}
				PPJGAIDNBAC();
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (!cutsceneInstance.StartWithOutMask)
				{
					cutsceneInstance.m_Owner.MANJPILIKAE(KLEKEKBHFIK: true);
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class FPBBJIDPPKB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CutsceneInstance _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FPBBJIDPPKB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CutsceneInstance cutsceneInstance = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!cutsceneInstance.EndWithOutMask)
				{
					_003C_003E2__current = new WaitForSeconds(0.2f);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0055;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0055;
			case 2:
				_003C_003E1__state = -1;
				cutsceneInstance.m_Owner.MANJPILIKAE(KLEKEKBHFIK: true);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 3;
				return true;
			case 3:
				{
					_003C_003E1__state = -1;
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICutScenePanel, KOOODOBOGBA.OFPKOLFGBEM.CutScene, KOIOGLNOFPH: true);
					return false;
				}
				IL_0055:
				cutsceneInstance.FLKIAOBGPDO(NMBFAHLNFFF: true);
				cutsceneInstance.BJCMACILDEI(NMBFAHLNFFF: false);
				foreach (KeyValuePair<long, LIHKKCJNFNI> item in cutsceneInstance.FFIBAIAHNCA)
				{
					item.Value.GCOIBHGFMOC(!cutsceneInstance.HOFPJEIKMGM);
				}
				if (cutsceneInstance.IsSendGodCameraMsg)
				{
					cutsceneInstance.LOPCKNOJKGK.get_Item(0L).DOFJPMGEBAF();
				}
				foreach (KeyValuePair<long, ELBEKOLBICK> item2 in cutsceneInstance.LOPCKNOJKGK)
				{
					item2.Value.GCOIBHGFMOC();
				}
				cutsceneInstance.MEEEFJCPBCC = null;
				if (cutsceneInstance.HOFPJEIKMGM)
				{
					Singleton<HAMNFKMOPPG>.Instance.OHNAEMJJBBO();
				}
				cutsceneInstance.HOFPJEIKMGM = false;
				cutsceneInstance.FFIBAIAHNCA.Clear();
				cutsceneInstance.LOPCKNOJKGK.Clear();
				cutsceneInstance.CLNPIBNBKED.Clear();
				foreach (NHENHDLFBDA item3 in cutsceneInstance.BEEINNKBAKL)
				{
					if (item3 is NormalTaskBase normalTaskBase)
					{
						normalTaskBase?.FLKHFKCODLD(cutsceneInstance);
					}
				}
				cutsceneInstance.BEEINNKBAKL.Clear();
				cutsceneInstance.m_Owner.HDINCKNIEAC();
				if (cutsceneInstance.EndWithOutMask)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICutScenePanel, KOOODOBOGBA.OFPKOLFGBEM.CutScene, KOIOGLNOFPH: true);
					return false;
				}
				_003C_003E2__current = new WaitForSeconds(cutsceneInstance.EndingMaskTime);
				_003C_003E1__state = 2;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private PlayableDirector EOAJPFMPHOC;

	private List<NHENHDLFBDA> CLNPIBNBKED = new List<NHENHDLFBDA>();

	private List<NHENHDLFBDA> BEEINNKBAKL = new List<NHENHDLFBDA>();

	private Dictionary<long, LIHKKCJNFNI> FFIBAIAHNCA = new Dictionary<long, LIHKKCJNFNI>();

	private Dictionary<long, ELBEKOLBICK> LOPCKNOJKGK = new Dictionary<long, ELBEKOLBICK>();

	private List<KAJALKHNKII> FCKGGPKMCCA = new List<KAJALKHNKII>();

	public HAMNFKMOPPG m_Owner;

	private List<long> EMDEBFPJNDN = new List<long>();

	private GAFOPEFOJHC MEEEFJCPBCC;

	public long triggerRoleId;

	public bool IsSendGodCameraMsg;

	public bool EndWithOutMask;

	public bool StartWithOutMask;

	public float EndingMaskTime;

	public string CutSceneName;

	public GameObject[] LookAtGoArray;

	[HideInInspector]
	public bool isLoading;

	[HideInInspector]
	public bool isCanSkip;

	[HideInInspector]
	public bool IsHideModel;

	[HideInInspector]
	public bool OngoingAutoCamera;

	private int PNOEHJKMNOM;

	private bool HOFPJEIKMGM;

	private bool CBLFLBHHOFB = true;

	private bool JNCINMGDEPN;

	public static string PreGridID = "PreGridID";

	private bool JOAOEMDPGFI;

	private CameraOcclusion IFPMAHIOHMG;

	private bool FHICKBBIKNG;

	public void HMDEFCBIKCH(uint PPGCGCIKIIF, uint EICKOKPLAJM, List<uint> LGKFKGOODHI = null)
	{
		HGMCBKNLAEM hGMCBKNLAEM = null;
		hGMCBKNLAEM = ((LGKFKGOODHI == null) ? new HGMCBKNLAEM(EICKOKPLAJM) : new HGMCBKNLAEM(EICKOKPLAJM, LGKFKGOODHI));
		HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(PPGCGCIKIIF);
		KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(dataById, 0u, hGMCBKNLAEM, LMOPJIGCFHA, null);
		FCKGGPKMCCA.Add(item);
	}

	public void HHEHNBGPLGI(uint PPGCGCIKIIF)
	{
		HGMCBKNLAEM cEJHDLDADJA = new HGMCBKNLAEM(0u);
		HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(PPGCGCIKIIF);
		KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.LJHAALPIPJH(dataById, 0u, cEJHDLDADJA, LMOPJIGCFHA, null);
		FCKGGPKMCCA.Add(item);
	}

	public GAFOPEFOJHC MKMPDPDLKNA(uint JNPDINAFDHC)
	{
		MEEEFJCPBCC = new GAFOPEFOJHC(JNPDINAFDHC);
		Singleton<MessageSystemEx>.Instance.SendMessage(101160u, MEEEFJCPBCC);
		return MEEEFJCPBCC;
	}

	public void LPGHBBNLIFA()
	{
		EOAJPFMPHOC = GetComponent<PlayableDirector>();
		if (EOAJPFMPHOC.playableAsset != null)
		{
			foreach (PlayableBinding output in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output.sourceObject != null && output.sourceObject is NormalActionTrack normalActionTrack)
				{
					foreach (IMarker marker in normalActionTrack.GetMarkers())
					{
						if (!(marker is DialogueTask dialogueTask))
						{
							continue;
						}
						GAFOPEFOJHC gAFOPEFOJHC = new GAFOPEFOJHC(dialogueTask.Groupid);
						while (true)
						{
							ABLIPPCGLLA aBLIPPCGLLA = gAFOPEFOJHC.HGIFPOPNJNF();
							if (aBLIPPCGLLA == null)
							{
								break;
							}
							switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
							{
							case CKAPHICAFCE.Male:
								APCFNMEIDEM.NDHENKIILAO(aBLIPPCGLLA.FJFJHNBDGDA);
								break;
							case CKAPHICAFCE.Female:
								APCFNMEIDEM.NDHENKIILAO(aBLIPPCGLLA.FOBAMNDJMAL);
								break;
							}
						}
					}
				}
				if (output.sourceObject != null && GOGOKJEIDHK(output.sourceObject.GetType()))
				{
					EOAJPFMPHOC.SetGenericBinding(output.sourceObject, this);
				}
			}
		}
		EOAJPFMPHOC.stopped += DJBBNFFKGKF;
		isLoading = false;
		m_Owner.IBHIFLPIEPG();
	}

	public void EBGPJAPNDEC()
	{
		CutsceneTimelineNestLodLoader[] componentsInChildren = GetComponentsInChildren<CutsceneTimelineNestLodLoader>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GLGDGONNDCH();
		}
	}

	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		if (BOAMMIIAFCI == null)
		{
			return;
		}
		if (!(BOAMMIIAFCI is SyncControlMarker))
		{
			if (!(BOAMMIIAFCI is NHENHDLFBDA nHENHDLFBDA))
			{
				if (BOAMMIIAFCI is ModifyTimeScaleMarker modifyTimeScaleMarker)
				{
					ModifyTimeScaleMarker modifyTimeScaleMarker2 = modifyTimeScaleMarker;
					MLOELOEPCIB(modifyTimeScaleMarker2.TimeScale);
				}
				return;
			}
			NHENHDLFBDA nHENHDLFBDA2 = nHENHDLFBDA;
			nHENHDLFBDA2.HEDCNIKFCDC(this);
			if (!nHENHDLFBDA2.ANCLLGMIGPE)
			{
				CLNPIBNBKED.Add(nHENHDLFBDA2);
			}
		}
		else if (CLNPIBNBKED.Count > 0)
		{
			EOAJPFMPHOC.Pause();
		}
	}

	public void HMDEFCBIKCH(uint FGIDAKFPIAP)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(FGIDAKFPIAP);
		HBNAENDIDKG dataById2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.DMNKAJIIKHO);
		KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(dataById2, 0u, null, LMOPJIGCFHA, null);
		FCKGGPKMCCA.Add(item);
	}

	public void BJCMACILDEI(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF != JNCINMGDEPN)
		{
			JNCINMGDEPN = NMBFAHLNFFF;
			Camera camera = Singleton<KOOODOBOGBA>.Instance.IDIFDAKBCOE;
			if (camera != null)
			{
				UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
				int renderer = (NMBFAHLNFFF ? 2 : 0);
				universalAdditionalCameraData.SetRenderer(renderer);
			}
		}
	}

	private void KEPAAFBINGC()
	{
		PNOEHJKMNOM--;
		if (PNOEHJKMNOM != 0)
		{
			return;
		}
		foreach (KAJALKHNKII item in FCKGGPKMCCA)
		{
			item.KHLIIDKDIIM();
		}
		isLoading = false;
		if (m_Owner.DLHFBFMFEAJ)
		{
			m_Owner.DHMBKPNGEHM();
		}
		else
		{
			m_Owner.IBHIFLPIEPG();
		}
		FCKGGPKMCCA.Clear();
	}

	private void HPGNMKNIMEH(CameraTrack DEGFHPMHJGJ)
	{
		ELBEKOLBICK eLBEKOLBICK = DEGFHPMHJGJ.KLADHEIJKML();
		if (eLBEKOLBICK != null)
		{
			LOPCKNOJKGK.ContainsKey(eLBEKOLBICK.GPNEDNDNELJ);
			LOPCKNOJKGK.Add(eLBEKOLBICK.GPNEDNDNELJ, eLBEKOLBICK);
		}
	}

	public void JCPJBBJIDAC()
	{
		foreach (NHENHDLFBDA item in CLNPIBNBKED)
		{
			_ = item;
		}
	}

	private void Update()
	{
		if (HOFPJEIKMGM)
		{
			return;
		}
		foreach (KeyValuePair<long, LIHKKCJNFNI> item in FFIBAIAHNCA)
		{
			item.Value.Update();
		}
		foreach (KeyValuePair<long, ELBEKOLBICK> item2 in LOPCKNOJKGK)
		{
			item2.Value.Update();
		}
		if (IFPMAHIOHMG != null)
		{
			IFPMAHIOHMG.FIDIEHGJHFE(DOPNDNCHIAB: true);
		}
		if (CLNPIBNBKED.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < CLNPIBNBKED.Count; i++)
		{
			NHENHDLFBDA nHENHDLFBDA = CLNPIBNBKED.get_Item(i);
			nHENHDLFBDA.DGFCIHCNDKP(this);
			if (nHENHDLFBDA.ANCLLGMIGPE)
			{
				BEEINNKBAKL.Add(CLNPIBNBKED.get_Item(i));
				CLNPIBNBKED.RemoveAt(i);
				i--;
			}
		}
		if (CLNPIBNBKED.Count == 0 && EOAJPFMPHOC.state == PlayState.Paused && !JOAOEMDPGFI)
		{
			EOAJPFMPHOC.Resume();
		}
	}

	public bool CMNEBFLIJIB(long IHCHOJFOAAJ)
	{
		foreach (long item in EMDEBFPJNDN)
		{
			if (item == IHCHOJFOAAJ)
			{
				return false;
			}
		}
		EMDEBFPJNDN.Add(IHCHOJFOAAJ);
		return true;
	}

	public ELBEKOLBICK IOAAOGIPKPH()
	{
		ELBEKOLBICK eLBEKOLBICK = null;
		foreach (KeyValuePair<long, ELBEKOLBICK> item in LOPCKNOJKGK)
		{
			_ = item.Key;
			ELBEKOLBICK value = item.Value;
			if (eLBEKOLBICK == null)
			{
				eLBEKOLBICK = value;
			}
			else if (value.BDBNOABOLEK.Priority > eLBEKOLBICK.BDBNOABOLEK.Priority)
			{
				eLBEKOLBICK = value;
			}
		}
		return eLBEKOLBICK;
	}

	private void DJBBNFFKGKF(PlayableDirector BPNAMLNEDMJ)
	{
		DebugCenter.Instance?.MLOELOEPCIB(1f);
		if (!EndWithOutMask)
		{
			m_Owner.AHFMGLIMOEO(KLEKEKBHFIK: false);
		}
		m_Owner?.JBPKICDMIDM(HOFPJEIKMGM);
		GameRoot.Instance.StartCoroutine(APIJKFHAINH());
	}

	public void ELHJIMPPAAM()
	{
		MEEEFJCPBCC = null;
	}

	public void PDECNAOGBDP()
	{
		PNOEHJKMNOM--;
		if (PNOEHJKMNOM != 0)
		{
			return;
		}
		isLoading = false;
		foreach (KAJALKHNKII item in FCKGGPKMCCA)
		{
			item.KHLIIDKDIIM();
		}
		m_Owner.DHMBKPNGEHM();
		FCKGGPKMCCA.Clear();
	}

	public ELBEKOLBICK NMNEBPADMPP(int IHCHOJFOAAJ)
	{
		if (LOPCKNOJKGK.ContainsKey(IHCHOJFOAAJ))
		{
			return LOPCKNOJKGK.get_Item((long)IHCHOJFOAAJ);
		}
		return null;
	}

	public void JBFDHHGJNME(uint NDHMMKCLCBE)
	{
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(NDHMMKCLCBE);
		CKHHAGIJBNH dataById2 = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(dataById.LHPMJICHMEA);
		KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(dataById2, 0u, null, LMOPJIGCFHA, null);
		FCKGGPKMCCA.Add(item);
	}

	private bool GOGOKJEIDHK(Type PAPJDGEPNMB)
	{
		TrackBindingTypeAttribute trackBindingTypeAttribute = (TrackBindingTypeAttribute)Attribute.GetCustomAttribute(PAPJDGEPNMB, typeof(TrackBindingTypeAttribute));
		if (trackBindingTypeAttribute != null)
		{
			return trackBindingTypeAttribute.type == typeof(CutsceneInstance);
		}
		return false;
	}

	public void HMDEFCBIKCH(HCMEGELGGDA IOJPEFJHEJM)
	{
		KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(IOJPEFJHEJM.JEMOHMDKCNI.CIENNEBFEHB, 0u, IOJPEFJHEJM.JEMOHMDKCNI.KAALBFPOOKC, LMOPJIGCFHA, null);
		FCKGGPKMCCA.Add(item);
	}

	public void GBEFJFIPPFH()
	{
		JOAOEMDPGFI = false;
		if (CLNPIBNBKED.Count == 0 && EOAJPFMPHOC.state == PlayState.Paused && !JOAOEMDPGFI)
		{
			EOAJPFMPHOC.Resume();
		}
	}

	private void LMOPJIGCFHA(UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		((GameObject)BPNAMLNEDMJ).SetActive(value: false);
		LODCustomGroup componentInChildren = ((GameObject)BPNAMLNEDMJ).GetComponentInChildren<LODCustomGroup>();
		if (componentInChildren != null)
		{
			componentInChildren.FMIGCLBEFLP(1, BOGLNCMNGGG: false, EEDDFJCHJJD: false, KEPAAFBINGC);
		}
		else
		{
			KEPAAFBINGC();
		}
	}

	public long KOCNHOGHFBM()
	{
		return triggerRoleId;
	}

	public void LAMIKPIEFEE()
	{
		EOAJPFMPHOC = GetComponent<PlayableDirector>();
		PNOEHJKMNOM = 0;
		PlayableAsset playableAsset = EOAJPFMPHOC.playableAsset;
		isLoading = true;
		if (playableAsset != null)
		{
			foreach (PlayableBinding output in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output.sourceObject != null && output.sourceObject is ActorTrack { isRuntimeRole: false, m_SetActorNotActiveType: not HFFCHJANBHC.InternalGameObject })
				{
					PNOEHJKMNOM++;
				}
				if (output.sourceObject != null && output.sourceObject is NormalActionTrack normalActionTrack)
				{
					foreach (IMarker marker in normalActionTrack.GetMarkers())
					{
						if (!(marker is DialogueTask dialogueTask))
						{
							continue;
						}
						GAFOPEFOJHC gAFOPEFOJHC = new GAFOPEFOJHC(dialogueTask.Groupid);
						while (true)
						{
							ABLIPPCGLLA aBLIPPCGLLA = gAFOPEFOJHC.HGIFPOPNJNF();
							if (aBLIPPCGLLA == null)
							{
								break;
							}
							switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
							{
							case CKAPHICAFCE.Male:
								APCFNMEIDEM.NDHENKIILAO(aBLIPPCGLLA.FJFJHNBDGDA);
								break;
							case CKAPHICAFCE.Female:
								APCFNMEIDEM.NDHENKIILAO(aBLIPPCGLLA.FOBAMNDJMAL);
								break;
							}
						}
					}
				}
				if (output.sourceObject != null && GOGOKJEIDHK(output.sourceObject.GetType()))
				{
					EOAJPFMPHOC.SetGenericBinding(output.sourceObject, this);
				}
			}
		}
		EOAJPFMPHOC.stopped += DJBBNFFKGKF;
		if (PNOEHJKMNOM <= 0)
		{
			isLoading = false;
			m_Owner.IBHIFLPIEPG();
		}
		else
		{
			if (!(playableAsset != null) || PNOEHJKMNOM <= 0)
			{
				return;
			}
			foreach (PlayableBinding output2 in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output2.sourceObject != null && output2.sourceObject is ActorTrack { isRuntimeRole: false, m_SetActorNotActiveType: not HFFCHJANBHC.InternalGameObject } actorTrack2)
				{
					DOIEOPLAMOM(actorTrack2);
				}
			}
		}
	}

	[IteratorStateMachine(typeof(FPBBJIDPPKB))]
	private IEnumerator APIJKFHAINH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FPBBJIDPPKB(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(EBAKNHDCKME))]
	private IEnumerator MDAEMGHOEGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EBAKNHDCKME(0)
		{
			_003C_003E4__this = this
		};
	}

	public void FLKIAOBGPDO(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF == CBLFLBHHOFB)
		{
			return;
		}
		CBLFLBHHOFB = NMBFAHLNFFF;
		IFPMAHIOHMG.HBKKOLAMBNO(!NMBFAHLNFFF);
		foreach (LIHKKCJNFNI value in FFIBAIAHNCA.Values)
		{
			value.FELIHKPDNBG(NMBFAHLNFFF);
		}
	}

	private void DOIEOPLAMOM(ActorTrack BHNGHHPMHGC)
	{
		BHNGHHPMHGC.NCCIFHMDAGJ(this);
	}

	public void NKGMJBHOBEK()
	{
		Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
		if (EIDNMJOFNFF.FLICFJHGNAP(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB))
		{
			CGBMGEDJEOK.PEFGABHKBJH(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.LOCIMMIMIMO);
		}
		foreach (NHENHDLFBDA item in CLNPIBNBKED)
		{
			if (item is ActorTaskBase)
			{
				((ActorTaskBase)item).GHADIKFOCJJ(this);
			}
		}
		HOFPJEIKMGM = true;
		EOAJPFMPHOC.Stop();
	}

	public static void PPJGAIDNBAC()
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance?.PLIAKPIMEOB;
		if (hNOIJIAPLAD == null)
		{
			return;
		}
		int num = hNOIJIAPLAD.AINGHICAGKC;
		if (num > 0)
		{
			CGBMGEDJEOK.PEFGABHKBJH(num);
			return;
		}
		num = hNOIJIAPLAD.LOCIMMIMIMO;
		if (EIDNMJOFNFF.FLICFJHGNAP(hNOIJIAPLAD) && num > 0)
		{
			CGBMGEDJEOK.PEFGABHKBJH(num);
			return;
		}
		num = hNOIJIAPLAD.LNJDKNAAIAJ;
		if (num > 0)
		{
			CGBMGEDJEOK.PEFGABHKBJH(num);
		}
	}

	public void MLOELOEPCIB(float FFABEPFMOEI)
	{
		DebugCenter.Instance?.MLOELOEPCIB(FFABEPFMOEI);
	}

	public void PDNJDHNIIGA()
	{
		if (EOAJPFMPHOC.playableAsset != null)
		{
			foreach (PlayableBinding output in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output.sourceObject != null && output.sourceObject is ActorTrack bHNGHHPMHGC)
				{
					BPOGOPOFDDE(bHNGHHPMHGC);
				}
				if (output.sourceObject != null && output.sourceObject is CameraTrack dEGFHPMHJGJ)
				{
					HPGNMKNIMEH(dEGFHPMHJGJ);
				}
			}
			foreach (PlayableBinding output2 in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (!(output2.sourceObject != null) || !(output2.sourceObject is TrackAsset trackAsset))
				{
					continue;
				}
				Dictionary<string, object> dictionary = global::CBJBMMNFNCJ<Dictionary<string, object>>.BPNNBLKPKGL();
				foreach (IMarker item in from marker in trackAsset.GetMarkers()
					orderby marker.time
					select marker)
				{
					if (item is NHENHDLFBDA nHENHDLFBDA)
					{
						nHENHDLFBDA.MIOJLKOMEMC(this, dictionary);
					}
				}
				global::CBJBMMNFNCJ<Dictionary<string, object>>.ReleaseGlobal(dictionary);
			}
			foreach (PlayableBinding output3 in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output3.sourceObject is CutsceneAnimationTrack { ActorId: var actorId } && FHFEHEKBHML(actorId) is FOLIEOFGDCF fOLIEOFGDCF && fOLIEOFGDCF.JILALONNJLE.PPLFOJFOEFD is KMJEMIFKOOI kMJEMIFKOOI)
				{
					EOAJPFMPHOC.SetGenericBinding(output3.sourceObject, kMJEMIFKOOI.PPLFOJFOEFD);
				}
			}
		}
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(MDAEMGHOEGA());
	}

	public void PDOAEEFLCFM(List<LIHKKCJNFNI> AACBPBBMNOJ)
	{
		AACBPBBMNOJ.Clear();
		foreach (KeyValuePair<long, LIHKKCJNFNI> item in FFIBAIAHNCA)
		{
			AACBPBBMNOJ.Add(item.Value);
		}
	}

	public LIHKKCJNFNI FHFEHEKBHML(int IHCHOJFOAAJ)
	{
		if (FFIBAIAHNCA.ContainsKey(IHCHOJFOAAJ))
		{
			return FFIBAIAHNCA.get_Item((long)IHCHOJFOAAJ);
		}
		return null;
	}

	private void ELKDICGMOCP(ActorTrack BHNGHHPMHGC)
	{
		BHNGHHPMHGC.KKPBDACCBHF(this);
	}

	private void BPOGOPOFDDE(ActorTrack BHNGHHPMHGC)
	{
		LIHKKCJNFNI lIHKKCJNFNI = BHNGHHPMHGC.IOOEPIHMDFP(gameObject);
		if (lIHKKCJNFNI != null)
		{
			FFIBAIAHNCA.ContainsKey(lIHKKCJNFNI.GPNEDNDNELJ);
			FFIBAIAHNCA.Add(lIHKKCJNFNI.GPNEDNDNELJ, lIHKKCJNFNI);
			(lIHKKCJNFNI as MNLCOEFAPKJ)?.AAJIAFPCNLJ(BHNGHHPMHGC.BuffId);
		}
	}

	public void ODEFBMDNPBH()
	{
		PlayableAsset playableAsset = EOAJPFMPHOC.playableAsset;
		if (Camera.main != null)
		{
			IFPMAHIOHMG = Camera.main.gameObject.GetComponent<CameraOcclusion>();
		}
		isLoading = true;
		if (playableAsset != null)
		{
			foreach (PlayableBinding output in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output.sourceObject != null && output.sourceObject is ActorTrack { m_SetActorNotActiveType: not HFFCHJANBHC.InternalGameObject })
				{
					PNOEHJKMNOM++;
				}
			}
		}
		if (PNOEHJKMNOM <= 0)
		{
			isLoading = false;
			m_Owner.DHMBKPNGEHM();
		}
		else
		{
			if (!(playableAsset != null) || PNOEHJKMNOM <= 0)
			{
				return;
			}
			foreach (PlayableBinding output2 in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output2.sourceObject != null && output2.sourceObject is ActorTrack { m_SetActorNotActiveType: not HFFCHJANBHC.InternalGameObject } actorTrack2)
				{
					if (actorTrack2.isRuntimeRole)
					{
						ELKDICGMOCP(actorTrack2);
					}
					else
					{
						DOIEOPLAMOM(actorTrack2);
					}
				}
			}
		}
	}

	public void LDMECGJELCA()
	{
		JOAOEMDPGFI = true;
		EOAJPFMPHOC.Pause();
	}
}
