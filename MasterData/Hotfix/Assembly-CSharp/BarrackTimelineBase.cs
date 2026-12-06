using System;
using System.Collections.Generic;
using Barrack.TimelineTool.TimelineBase;
using Cinemachine;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Framework.Model;
using GF2.Message;
using LogEngine;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

public abstract class BarrackTimelineBase : MonoBehaviour
{
	protected List<GameObject> CCJJFEICGBO = new List<GameObject>();

	protected List<GameObject> JNLCGEAMOMI = new List<GameObject>();

	protected PlayableDirector GJLMNAGABCP;

	protected CinemachineVirtualCamera HJIKOCEMOAI;

	protected Volume NGIIIJKBPKB;

	private PlanarReflectionsRenderer MIOCELNABFM;

	private bool AKKKCINDIGC;

	private bool HFAHEEAAPJM;

	private bool ELOCOEAJDHH;

	private bool JECAKNPGAFP;

	private bool JBCDOBIAPDD;

	private Action<bool> AHHMGLGONMN;

	private Action<bool> OMNOLBPBBCD;

	private Action<bool> OPDCIFJBMAB;

	private Action<bool> OCLBDNDDPKL;

	private GameObject MHLHPEMJBLH;

	protected void NJGKEBFBJGB(UnityEngine.Object KNKKOKLLMCC, string EEOJANDGDGI, UnityEngine.Object KCMKIOGOHGL)
	{
		if (!KNKKOKLLMCC)
		{
			LoggerHelper.Error("没有Character!");
			return;
		}
		if (!GJLMNAGABCP)
		{
			LoggerHelper.Error("没有playableDirector!");
			return;
		}
		if (!GJLMNAGABCP.playableAsset)
		{
			LoggerHelper.Error("playableDirector.playableAsset is null!");
			return;
		}
		FEBFGMODJPK.NAPEBHPKMDG(GJLMNAGABCP, KNKKOKLLMCC, EEOJANDGDGI, MOOEAIDOGJM: false, JECAKNPGAFP, JBCDOBIAPDD);
		FEBFGMODJPK.MBAGHKDEMIK(GJLMNAGABCP, KNKKOKLLMCC as GameObject);
		FEBFGMODJPK.MGKBIIJEBHN(GJLMNAGABCP, KNKKOKLLMCC as GameObject);
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (output.streamName.Contains("Load Effect Track") || output.streamName.Contains("PlayerCostumeEffect"))
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, KCMKIOGOHGL);
			}
			else if (output.streamName.Contains("BulletDropEffect"))
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, KCMKIOGOHGL);
			}
			else if (output.streamName == "CM vcam3")
			{
				UnityEngine.Object genericBinding = GJLMNAGABCP.GetGenericBinding(output.sourceObject);
				MHLHPEMJBLH = (genericBinding as Animator)?.gameObject;
			}
			else if (output.streamName.Contains("Camera"))
			{
				UnityEngine.Object genericBinding2 = GJLMNAGABCP.GetGenericBinding(output.sourceObject);
				UnityEngine.Object sourceObject = output.sourceObject;
				if (sourceObject.GetType() == typeof(AnimationTrack) && !((AnimationTrack)sourceObject).muted)
				{
					MHLHPEMJBLH = (genericBinding2 as Animator)?.gameObject;
				}
			}
		}
	}

	protected virtual void MEFOFNCONJB()
	{
	}

	private CinemachineVirtualCamera BEBNPAPJHKL()
	{
		return transform.GetComponentInChildren<CinemachineVirtualCamera>();
	}

	private PlanarReflectionsRenderer JIEJNOHDJFD()
	{
		return transform.GetComponentInChildren<PlanarReflectionsRenderer>();
	}

	protected virtual void ACMCJCLEPDC()
	{
		if (GJLMNAGABCP != null)
		{
			FEBFGMODJPK.CBBIOKLAKDP(GJLMNAGABCP);
		}
		gameObject.SetActive(value: false);
	}

	protected virtual void BGAMEHBEONP()
	{
	}

	public void ILLIIPANEOH()
	{
		enabled = false;
		GJLMNAGABCP.enabled = false;
		if ((bool)HJIKOCEMOAI)
		{
			HJIKOCEMOAI.enabled = false;
		}
		if ((bool)NGIIIJKBPKB)
		{
			NGIIIJKBPKB.enabled = false;
		}
		if ((bool)MIOCELNABFM)
		{
			MIOCELNABFM.gameObject.SetActive(value: false);
		}
	}

	public async void AAFDDMEGGNE()
	{
		if (!AKKKCINDIGC)
		{
			AKKKCINDIGC = true;
			MEFOFNCONJB();
			OMNOLBPBBCD?.Invoke(obj: true);
			OMNOLBPBBCD = null;
		}
		if (!HFAHEEAAPJM)
		{
			HFAHEEAAPJM = true;
			KBDEPBOIKAL();
			OPDCIFJBMAB?.Invoke(obj: true);
			OPDCIFJBMAB = null;
			await UniTask.Delay(200);
			if (!ELOCOEAJDHH)
			{
				ELOCOEAJDHH = true;
				JLGDHGAPNNJ(null);
				ACMCJCLEPDC();
				OCLBDNDDPKL?.Invoke(obj: true);
				OCLBDNDDPKL = null;
			}
		}
	}

	protected void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(30001u, MDMKJLBOFPN);
		Singleton<MessageSystemEx>.Instance.AddListener(30002u, AMAKGPDBBNM);
	}

	public void PADJHECFOCO(Action<bool> ELNELOIKKMB = null, Action<bool> MEFOFNCONJB = null, Action<bool> KBDEPBOIKAL = null, Action<bool> ACMCJCLEPDC = null)
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		AKKKCINDIGC = false;
		AHHMGLGONMN = ELNELOIKKMB;
		OMNOLBPBBCD = MEFOFNCONJB;
		OPDCIFJBMAB = KBDEPBOIKAL;
		OCLBDNDDPKL = ACMCJCLEPDC;
		GJLMNAGABCP.played += BLCEMLAOICO;
		GJLMNAGABCP.Play();
		gameObject.SetActive(value: true);
	}

	protected void NJGKEBFBJGB(UnityEngine.Object KNKKOKLLMCC, UnityEngine.Object KCMKIOGOHGL, OOEDOMCFFAM OKOHJMONMDH, bool HGJBNJAKENI, bool DMMEEGPIEGH)
	{
		if (OKOHJMONMDH != null)
		{
			DAAANPFEANC(HGJBNJAKENI, DMMEEGPIEGH);
			NJGKEBFBJGB(KNKKOKLLMCC, OKOHJMONMDH.HACANAMJBIG, KCMKIOGOHGL);
			BMMDFPOMILL.EAFKFOIONPD(GJLMNAGABCP.gameObject, OKOHJMONMDH.IHCHOJFOAAJ, Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(OKOHJMONMDH.IHCHOJFOAAJ, 2u));
		}
	}

	private Volume BFEOLILAKEP()
	{
		return transform.GetComponentInChildren<Volume>();
	}

	private void Update()
	{
		if ((bool)GJLMNAGABCP)
		{
			double num = GJLMNAGABCP.duration - GJLMNAGABCP.time;
			if (!AKKKCINDIGC && num <= 1.0)
			{
				AKKKCINDIGC = true;
				MEFOFNCONJB();
				OMNOLBPBBCD?.Invoke(obj: true);
				OMNOLBPBBCD = null;
			}
			if (!HFAHEEAAPJM && num <= 0.15)
			{
				HFAHEEAAPJM = true;
				KBDEPBOIKAL();
				OPDCIFJBMAB?.Invoke(obj: true);
				OPDCIFJBMAB = null;
			}
			if (!ELOCOEAJDHH && num == 0.0)
			{
				ELOCOEAJDHH = true;
				JLGDHGAPNNJ(null);
				ACMCJCLEPDC();
				OCLBDNDDPKL?.Invoke(obj: true);
				OCLBDNDDPKL = null;
			}
		}
	}

	protected void MDMKJLBOFPN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!GJLMNAGABCP)
		{
			LoggerHelper.Error("没有playableDirector!");
			return;
		}
		if (!GJLMNAGABCP.playableAsset)
		{
			LoggerHelper.Error("playableDirector.playableAsset is null!");
			return;
		}
		if (BarrackHelper.JNODPEICECO.HAFOJLFGHPJ == null)
		{
			LoggerHelper.Error("当前军营角色为空");
			return;
		}
		ModelLgpBehaviour component = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		Transform transform = component.EDMBEPIGOKE(PIMILFHPNJI.RightMuzzleNode);
		if (null == transform)
		{
			transform = component.EDMBEPIGOKE(PIMILFHPNJI.LeftMuzzleNode);
		}
		if (null == component || null == transform)
		{
			LoggerHelper.Error("当前角色火花口为空");
			return;
		}
		if (null == MHLHPEMJBLH)
		{
			LoggerHelper.Error("当前虚拟相机为空");
			return;
		}
		int num = 1;
		Vector3 vector = new Vector3(0f, 0f, transform.localPosition.x);
		BarrackFrameMessageTimelineCameraEvent barrackFrameMessageTimelineCameraEvent = null;
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			barrackFrameMessageTimelineCameraEvent = (BarrackFrameMessageTimelineCameraEvent)DKMPBDOFJNA.NGKDJOAJPGD;
			if (barrackFrameMessageTimelineCameraEvent.Reverse)
			{
				num = -1;
			}
		}
		if (barrackFrameMessageTimelineCameraEvent != null)
		{
			vector += barrackFrameMessageTimelineCameraEvent.Offset;
			if (barrackFrameMessageTimelineCameraEvent.UseEase)
			{
				if (barrackFrameMessageTimelineCameraEvent.UseCurve)
				{
					MHLHPEMJBLH.transform.parent.DOLocalMove(vector * num, barrackFrameMessageTimelineCameraEvent.Duration).SetEase(barrackFrameMessageTimelineCameraEvent.AnimationCurve);
				}
				else
				{
					MHLHPEMJBLH.transform.parent.DOLocalMove(vector * num, barrackFrameMessageTimelineCameraEvent.Duration).SetEase(barrackFrameMessageTimelineCameraEvent.Ease);
				}
			}
			else
			{
				MHLHPEMJBLH.transform.parent.localPosition = vector * num;
			}
		}
		else
		{
			MHLHPEMJBLH.transform.parent.localPosition = vector * num;
		}
	}

	protected void AMAKGPDBBNM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (null == MHLHPEMJBLH)
		{
			LoggerHelper.Error("当前虚拟相机为空");
			return;
		}
		BarrackFrameMessageTimelineCameraEvent barrackFrameMessageTimelineCameraEvent = null;
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			barrackFrameMessageTimelineCameraEvent = (BarrackFrameMessageTimelineCameraEvent)DKMPBDOFJNA.NGKDJOAJPGD;
		}
		if (barrackFrameMessageTimelineCameraEvent != null && barrackFrameMessageTimelineCameraEvent.UseEase)
		{
			MHLHPEMJBLH.transform.parent.DOLocalMove(Vector3.zero, barrackFrameMessageTimelineCameraEvent.Duration).SetEase(barrackFrameMessageTimelineCameraEvent.Ease);
		}
		else
		{
			MHLHPEMJBLH.transform.parent.localPosition = Vector3.zero;
		}
	}

	private Camera CKNBKGOILGO()
	{
		return transform.GetComponentInChildren<Camera>();
	}

	private void Awake()
	{
		FLAMEJAMMIM();
	}

	protected virtual void KBDEPBOIKAL()
	{
	}

	private PlayableDirector PGJHDDCPIOG()
	{
		PlayableDirector[] componentsInChildren = transform.GetComponentsInChildren<PlayableDirector>();
		if (componentsInChildren.Length > 1)
		{
			LoggerHelper.Error("存在多个PlayableDirector! " + gameObject.name);
		}
		PlayableDirector[] array = componentsInChildren;
		foreach (PlayableDirector playableDirector in array)
		{
			if (playableDirector.playableAsset != null)
			{
				return playableDirector;
			}
			LoggerHelper.Error("存在PlayableAsset为空的PlayableDirector! " + gameObject.name);
		}
		return null;
	}

	public void DAAANPFEANC(bool HGJBNJAKENI, bool DMMEEGPIEGH)
	{
		JECAKNPGAFP = HGJBNJAKENI;
		JBCDOBIAPDD = DMMEEGPIEGH;
	}

	public void GCOIBHGFMOC()
	{
		if (GJLMNAGABCP != null)
		{
			FEBFGMODJPK.CBBIOKLAKDP(GJLMNAGABCP);
		}
		foreach (GameObject item in CCJJFEICGBO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		CCJJFEICGBO.Clear();
		foreach (GameObject item2 in JNLCGEAMOMI)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2);
		}
		JNLCGEAMOMI.Clear();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		MODICEEOPPK();
	}

	public double FPLLBKMMGMJ()
	{
		if (GJLMNAGABCP == null)
		{
			LoggerHelper.Error("playableDirector is null!");
			return 0.0;
		}
		return GJLMNAGABCP.duration;
	}

	private void FLAMEJAMMIM()
	{
		GJLMNAGABCP = PGJHDDCPIOG();
		if (!GJLMNAGABCP)
		{
			LoggerHelper.Error("PlayableDirector is null! " + gameObject.name);
			return;
		}
		NGIIIJKBPKB = BFEOLILAKEP();
		if ((bool)NGIIIJKBPKB)
		{
			NGIIIJKBPKB.enabled = false;
		}
		GJLMNAGABCP.timeUpdateMode = DirectorUpdateMode.GameTime;
		GJLMNAGABCP.extrapolationMode = DirectorWrapMode.Hold;
		GJLMNAGABCP.initialTime = 0.02;
		GJLMNAGABCP.playOnAwake = false;
		GJLMNAGABCP.Pause();
		HJIKOCEMOAI = BEBNPAPJHKL();
		if ((bool)HJIKOCEMOAI)
		{
			HJIKOCEMOAI.enabled = false;
		}
		MIOCELNABFM = JIEJNOHDJFD();
		if ((bool)MIOCELNABFM)
		{
			MIOCELNABFM.gameObject.SetActive(value: false);
		}
		gameObject.SetActive(value: false);
	}

	protected void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(30001u, MDMKJLBOFPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(30002u, AMAKGPDBBNM);
	}

	private void JLGDHGAPNNJ(PlayableDirector DGHDEHALJAN)
	{
		bool active = (enabled = GJLMNAGABCP.extrapolationMode == DirectorWrapMode.Loop);
		GJLMNAGABCP.enabled = active;
		if ((bool)HJIKOCEMOAI)
		{
			HJIKOCEMOAI.enabled = active;
		}
		if ((bool)NGIIIJKBPKB)
		{
			NGIIIJKBPKB.enabled = active;
		}
		if ((bool)MIOCELNABFM)
		{
			MIOCELNABFM.gameObject.SetActive(active);
		}
	}

	private void BLCEMLAOICO(PlayableDirector DGHDEHALJAN)
	{
		if ((bool)HJIKOCEMOAI)
		{
			HJIKOCEMOAI.enabled = true;
			HJIKOCEMOAI.Priority = 20;
			HJIKOCEMOAI.MoveToTopOfPrioritySubqueue();
		}
		if ((bool)NGIIIJKBPKB)
		{
			NGIIIJKBPKB.enabled = true;
		}
		if ((bool)MIOCELNABFM)
		{
			MIOCELNABFM.gameObject.SetActive(value: true);
		}
		BGAMEHBEONP();
		AHHMGLGONMN?.Invoke(obj: true);
		AHHMGLGONMN = null;
	}
}
