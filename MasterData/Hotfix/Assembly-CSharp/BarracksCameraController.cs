using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class BarracksCameraController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NCLPELGPBNJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BarracksCameraController _003C_003E4__this;

		public BKKAJGFFAHG type;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
				/*Error near IL_0003: Unknown opcode: 0xCD*/;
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
				_ = 3;
				/*Error near IL_0003: Unknown opcode: 0xCD*/;
			}
		}

		[DebuggerHidden]
		public NCLPELGPBNJ(int _003C_003E1__state)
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
			BarracksCameraController barracksCameraController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				float num2 = (float)barracksCameraController.m_Timelines[(int)type].duration;
				if (type == BKKAJGFFAHG.UpgradeToOverview)
				{
					barracksCameraController.JPBOHONDOEL = 0.65f;
					barracksCameraController.JKBPMNEDOHJ.m_DefaultBlend.m_Time = barracksCameraController.JPBOHONDOEL;
					_003C_003E2__current = new WaitForSeconds(num2 - barracksCameraController.JPBOHONDOEL);
					_003C_003E1__state = 1;
					return true;
				}
				if (type == BKKAJGFFAHG.GradeToOverview || type == BKKAJGFFAHG.TalentTreeToOverview || type == BKKAJGFFAHG.SettlementToOverview || type == BKKAJGFFAHG.ChangeSkinToOverview)
				{
					barracksCameraController.JPBOHONDOEL = 1f;
					barracksCameraController.JKBPMNEDOHJ.m_DefaultBlend.m_Time = barracksCameraController.JPBOHONDOEL;
					_003C_003E2__current = new WaitForSeconds(num2 - barracksCameraController.JPBOHONDOEL);
					_003C_003E1__state = 3;
					return true;
				}
				_003C_003E2__current = new WaitForSeconds(num2);
				_003C_003E1__state = 5;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				barracksCameraController.AIMBMNHBDAE.enabled = false;
				_003C_003E2__current = new WaitForSeconds(barracksCameraController.JPBOHONDOEL);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0180;
			case 3:
				_003C_003E1__state = -1;
				barracksCameraController.AIMBMNHBDAE.enabled = false;
				_003C_003E2__current = new WaitForSeconds(barracksCameraController.JPBOHONDOEL);
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				goto IL_0180;
			case 5:
				_003C_003E1__state = -1;
				goto IL_0180;
			case 6:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0180:
				barracksCameraController.GLMIDGKKEEE = false;
				barracksCameraController.PMOCOOEKAFN = null;
				_003C_003E2__current = 0;
				_003C_003E1__state = 6;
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

	[CompilerGenerated]
	private sealed class ECFKEEKADAA
	{
		public BarracksCameraController _003C_003E4__this;

		public Quaternion startLocalRotation;

		public Quaternion targetLocalRotation;

		public bool notBack;

		internal void HFLHLMOACGE(BarracksCameraController a)
		{
			_003C_003E4__this.FPHNKDEMCDG(startLocalRotation, targetLocalRotation, _003C_003E4__this.OLOGAJCFGGI(), notBack);
		}

		public ECFKEEKADAA()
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

	[SerializeField]
	public GameObject ParticleObj;

	private Camera NOBOLIFIBCB;

	private CinemachineVirtualCamera AIMBMNHBDAE;

	private PlayableDirector EOAJPFMPHOC;

	private bool GLMIDGKKEEE;

	private Coroutine PMOCOOEKAFN;

	private GameObject AGDGINMLKNJ;

	private float EPEFGPKFCAO;

	[SerializeField]
	private Transform m_YPosition;

	[SerializeField]
	private Transform m_ZPosition;

	[SerializeField]
	private TimelineAsset[] m_Timelines;

	private float JPBOHONDOEL;

	private TrainingLevelMaterialsDarkenTimelineUse PMDCDFCMKAM;

	[Header("In")]
	public AnimationCurve m_Curve;

	public float m_Duration;

	public float m_Delay;

	[Header("Out")]
	public AnimationCurve m_BackCurve;

	public float m_BackDuration;

	public float m_BackDelay;

	private bool GBEMFFPEMNO;

	private float KFPENCBOHID;

	private float MOODHJBAIGF;

	private float EGPAFLAIMMP;

	private Transform CCBCNPCFNDK;

	private Action<BarracksCameraController> DNNBCNHFHEF;

	public float AAHODAKPGEB
	{
		set
		{
			if (value <= 0f || EPEFGPKFCAO == value)
			{
				return;
			}
			EPEFGPKFCAO = value;
			TimelineAsset[] timelines = m_Timelines;
			for (int i = 0; i < timelines.Length; i++)
			{
				foreach (TrackAsset rootTrack in timelines[i].GetRootTracks())
				{
					foreach (TimelineClip clip in rootTrack.GetClips())
					{
						clip.timeScale = EPEFGPKFCAO;
					}
				}
			}
		}
	}

	private CinemachineBrain JKBPMNEDOHJ => Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.brain;

	private BarrackCharacterCameraCtrl ICLKLDALLPI => Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF;

	public void DECCGFMOFKA(BKKAJGFFAHG PAPJDGEPNMB, bool FFCKJDNJJJE = false)
	{
		if (FFCKJDNJJJE)
		{
			if (PMOCOOEKAFN != null)
			{
				StopCoroutine(PMOCOOEKAFN);
				GLMIDGKKEEE = false;
				PMOCOOEKAFN = null;
			}
			JKBPMNEDOHJ.m_DefaultBlend.m_Time = 0f;
			switch (PAPJDGEPNMB)
			{
			case BKKAJGFFAHG.UpgradeToOverview:
			case BKKAJGFFAHG.SettlementToOverview:
			case BKKAJGFFAHG.GradeToOverview:
			case BKKAJGFFAHG.TalentTreeToOverview:
			case BKKAJGFFAHG.ChangeSkinToOverview:
				AIMBMNHBDAE.enabled = false;
				return;
			case BKKAJGFFAHG.OverviewToChangeSkin:
				CCBCNPCFNDK = GameObject.Find("/[BarrackHelper]/BarrackCameraManager/BarrackCharacterCanvas(Clone)/VirtualCameraRoot/BaseVirtualCamera").transform;
				CCBCNPCFNDK.localRotation *= Quaternion.Euler(0f, -8f, 0f);
				return;
			}
			AIMBMNHBDAE.enabled = true;
			TimelineAsset timelineAsset = m_Timelines[(int)PAPJDGEPNMB];
			EOAJPFMPHOC.playableAsset = timelineAsset;
			List<double> list = new List<double>();
			foreach (TrackAsset outputTrack in ((TimelineAsset)EOAJPFMPHOC.playableAsset).GetOutputTracks())
			{
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (!list.Contains(clip.end))
					{
						list.Add(clip.end);
					}
				}
			}
			list.Sort();
			foreach (double item in list)
			{
				EOAJPFMPHOC.time = item;
				EOAJPFMPHOC.Evaluate();
			}
			EOAJPFMPHOC.time = (float)timelineAsset.duration;
			EOAJPFMPHOC.Evaluate();
			AIMBMNHBDAE.m_Lens.FieldOfView = NOBOLIFIBCB.fieldOfView;
			EOAJPFMPHOC.Play();
		}
		else if (PAPJDGEPNMB == BKKAJGFFAHG.OverviewToChangeSkin || PAPJDGEPNMB == BKKAJGFFAHG.ChangeSkinToOverview)
		{
			if (!GLMIDGKKEEE)
			{
				CCBCNPCFNDK = Camera.main.GetComponent<CinemachineBrain>().ActiveVirtualCamera.VirtualCameraGameObject.transform;
				if (PAPJDGEPNMB == BKKAJGFFAHG.OverviewToChangeSkin)
				{
					INEBGIIEAPC(CCBCNPCFNDK.localRotation, CCBCNPCFNDK.localRotation * Quaternion.Euler(0f, -8f, 0f), m_Duration, MOODHJBAIGF, CDDIEGPPJFL: true);
				}
				else
				{
					INEBGIIEAPC(CCBCNPCFNDK.localRotation, CCBCNPCFNDK.localRotation * Quaternion.Euler(0f, 8f, 0f), m_BackDuration, m_BackDelay);
				}
				GLMIDGKKEEE = true;
			}
		}
		else
		{
			NKMPHKBDLJK();
			if (PMOCOOEKAFN == null)
			{
				BKNOIINGGHK(PAPJDGEPNMB);
				return;
			}
			StopCoroutine(PMOCOOEKAFN);
			GLMIDGKKEEE = false;
			BKNOIINGGHK(PAPJDGEPNMB);
		}
	}

	[IteratorStateMachine(typeof(NCLPELGPBNJ))]
	private IEnumerator ELPOCOHDFCL(BKKAJGFFAHG PAPJDGEPNMB)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NCLPELGPBNJ(0)
		{
			_003C_003E4__this = this,
			type = PAPJDGEPNMB
		};
	}

	private void FPHNKDEMCDG(Quaternion IMPFDKAKCMF, Quaternion CJNEJFPCFEK, float HNCOOLDLPDC, bool CDDIEGPPJFL)
	{
		if (CDDIEGPPJFL)
		{
			CCBCNPCFNDK.localRotation = Quaternion.Lerp(IMPFDKAKCMF, CJNEJFPCFEK, m_Curve.Evaluate(HNCOOLDLPDC));
		}
		else
		{
			CCBCNPCFNDK.localRotation = Quaternion.Lerp(IMPFDKAKCMF, CJNEJFPCFEK, m_BackCurve.Evaluate(HNCOOLDLPDC));
		}
	}

	public void BMDACKBIMJD(float JNMGEKPDOCF, float DMDHHKAKIGL)
	{
		m_YPosition.localPosition = new Vector3(0f, JNMGEKPDOCF, 0f);
		m_ZPosition.localPosition = new Vector3(0f, 0f, DMDHHKAKIGL);
	}

	private void BKNOIINGGHK(BKKAJGFFAHG PAPJDGEPNMB)
	{
		if (GLMIDGKKEEE || (int)PAPJDGEPNMB > m_Timelines.Length - 1)
		{
			return;
		}
		TimelineAsset playableAsset = m_Timelines[(int)PAPJDGEPNMB];
		EOAJPFMPHOC.playableAsset = playableAsset;
		EOAJPFMPHOC.Evaluate();
		EOAJPFMPHOC.Play();
		GLMIDGKKEEE = true;
		if (PAPJDGEPNMB == BKKAJGFFAHG.OverviewToUpgrade || PAPJDGEPNMB == BKKAJGFFAHG.OverviewToGrade || PAPJDGEPNMB == BKKAJGFFAHG.OverviewToTalentTree || PAPJDGEPNMB == BKKAJGFFAHG.OverviewToChangeSkin)
		{
			AIMBMNHBDAE.enabled = true;
			ICLKLDALLPI.NLKKMMILAPI(BBBNMHJHDJO.Base.ToString());
			JKBPMNEDOHJ.m_DefaultBlend.m_Time = 0.3f;
			if (PAPJDGEPNMB == BKKAJGFFAHG.OverviewToChangeSkin)
			{
				JKBPMNEDOHJ.m_DefaultBlend.m_Time = 0.8f;
			}
		}
		PMOCOOEKAFN = StartCoroutine(ELPOCOHDFCL(PAPJDGEPNMB));
	}

	private void Update()
	{
		LHHNLIMKJJO(Time.deltaTime);
	}

	private void OnDisable()
	{
		if (PMOCOOEKAFN != null)
		{
			StopCoroutine(PMOCOOEKAFN);
			GLMIDGKKEEE = false;
			PMOCOOEKAFN = null;
		}
		AIMBMNHBDAE.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		AIMBMNHBDAE.enabled = false;
		PMDCDFCMKAM.MGCNEONMHEN();
		if (AGDGINMLKNJ != null)
		{
			AGDGINMLKNJ.SetActive(value: false);
		}
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / EGPAFLAIMMP;
		}
		return 0f;
	}

	public void NKMPHKBDLJK()
	{
		KIBBHKACAFD kIBBHKACAFD = Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ;
		if (kIBBHKACAFD != null)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(kIBBHKACAFD.LCGJGHODNLB);
			LHADPNKPPBN dataById2 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.MMLHFJHBGHG);
			if (dataById2 != null)
			{
				BMDACKBIMJD((float)dataById2.HNFCEGMCAJB, (float)dataById2.IEKCJBDIMAI);
			}
		}
	}

	public BarracksCameraController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public float GOKGANAIFGL(BKKAJGFFAHG PAPJDGEPNMB)
	{
		return (float)m_Timelines[(int)PAPJDGEPNMB].duration / EPEFGPKFCAO;
	}

	private void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (!GBEMFFPEMNO)
		{
			KFPENCBOHID += GCNNILCAMAF;
			if (KFPENCBOHID - MOODHJBAIGF - EGPAFLAIMMP > 0f)
			{
				GBEMFFPEMNO = true;
				GLMIDGKKEEE = false;
			}
			if (DNNBCNHFHEF != null)
			{
				DNNBCNHFHEF(this);
			}
		}
	}

	private void INEBGIIEAPC(Quaternion IMPFDKAKCMF, Quaternion CJNEJFPCFEK, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, bool CDDIEGPPJFL = false)
	{
		ECFKEEKADAA CS_0024_003C_003E8__locals10 = new ECFKEEKADAA();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.startLocalRotation = IMPFDKAKCMF;
		CS_0024_003C_003E8__locals10.targetLocalRotation = CJNEJFPCFEK;
		CS_0024_003C_003E8__locals10.notBack = CDDIEGPPJFL;
		DNNBCNHFHEF = (BarracksCameraController a) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.FPHNKDEMCDG(CS_0024_003C_003E8__locals10.startLocalRotation, CS_0024_003C_003E8__locals10.targetLocalRotation, CS_0024_003C_003E8__locals10._003C_003E4__this.OLOGAJCFGGI(), CS_0024_003C_003E8__locals10.notBack);
		};
		KFPENCBOHID = 0f;
		if (CS_0024_003C_003E8__locals10.notBack)
		{
			EGPAFLAIMMP = m_Duration;
			MOODHJBAIGF = m_Delay;
		}
		else
		{
			EGPAFLAIMMP = m_BackDuration;
			MOODHJBAIGF = m_BackDelay;
		}
		GBEMFFPEMNO = false;
	}

	private void LateUpdate()
	{
		if (GLMIDGKKEEE)
		{
			AIMBMNHBDAE.m_Lens.FieldOfView = NOBOLIFIBCB.fieldOfView;
		}
	}

	public void BKLFACCKGDF(bool HAGLNLAFGNA)
	{
		if (null != ParticleObj)
		{
			ParticleObj.gameObject.SetActive(HAGLNLAFGNA);
		}
	}

	private void Awake()
	{
		EOAJPFMPHOC = GetComponent<PlayableDirector>();
		NOBOLIFIBCB = GetComponentInChildren<Camera>();
		AIMBMNHBDAE = NOBOLIFIBCB.GetComponent<CinemachineVirtualCamera>();
		PMDCDFCMKAM = GetComponent<TrainingLevelMaterialsDarkenTimelineUse>();
		for (int i = 0; i < transform.parent.childCount; i++)
		{
			Transform child = transform.parent.GetChild(i);
			if (child.name == "mask")
			{
				AGDGINMLKNJ = child.gameObject;
			}
		}
		GLMIDGKKEEE = false;
		AAHODAKPGEB = 1f;
	}
}
