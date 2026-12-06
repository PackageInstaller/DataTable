using System;
using Barrack.TimelineTool.BarrackTimelineCamera;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[KLHOELNDKEP]
public class ArtsDiscardRoot : MonoBehaviour
{
	public Transform ModelRoot;

	public Transform TimelineRoot;

	public Transform WeaponRoot;

	public Transform BararckCanvasRoot;

	public GameObject CurModel;

	public GameObject CurWeaponModel;

	public GameObject ToolsCamera;

	public GameObject MainCamera;

	[HideInInspector]
	public Animator CharacterAnimator;

	[HideInInspector]
	public KAMKPIPINNP ModelAnimatorClipChangeHelper;

	private RuntimeAnimatorController GMFEGMJOEHP;

	private PlayableDirector PIKFLFDEKEP;

	public PlayableDirector CurTimelinePlayableDirector;

	public GameObject CurTimelinePlayableDirectorObj;

	public GameObject BarrackCharacterCanvas;

	public BarrackCharacterCameraCtrl BarrackCharacterCameraCtrl;

	public GameObject ArtNode;

	public GameObject LightSetting;

	private OHMMAICBLIO BKBEIHBGCJK;

	public PlayableDirector BAEPCJHPAAN
	{
		get
		{
			if (null == PIKFLFDEKEP)
			{
				AEOCJGOEJGN();
			}
			return PIKFLFDEKEP;
		}
	}

	public void AIIMBCCBAFK()
	{
	}

	public void JNONLBEGMOG()
	{
		CCPACBKBIMC(WeaponRoot);
		CCPACBKBIMC(ModelRoot);
		CCPACBKBIMC(TimelineRoot);
		CCPACBKBIMC(BararckCanvasRoot);
		LDBJHLBDMND(OHMMAICBLIO.Role);
	}

	private void DNOKEFJFPGD()
	{
	}

	public void AHPOIHBCFBP(GameObject GOACBOPDBFI)
	{
		LightSetting = GOACBOPDBFI;
	}

	public ArtsDiscardRoot()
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

	private void Start()
	{
	}

	public void FIOADLOBHOA(UIWeaponModelParameters NOOGFFPKHEL)
	{
		Vector3 localPosition = new Vector3(0f, 0f, NOOGFFPKHEL.data.modelViewRange);
		Vector3 localPosition2 = NOOGFFPKHEL.data.modelPosition;
		Quaternion quaternion = Quaternion.Euler(NOOGFFPKHEL.data.modelEuler);
		Transform transform = CurWeaponModel.transform.Find("lgp_axis");
		if (null != transform)
		{
			localPosition2 = -(quaternion * transform.localPosition) + NOOGFFPKHEL.data.modelPosition;
		}
		WeaponRoot.localPosition = localPosition;
		CurWeaponModel.transform.localPosition = localPosition2;
		CurWeaponModel.transform.localRotation = quaternion;
	}

	public void GFAJPGGIDLO(GameObject IGGGAMCABOJ)
	{
		if (!(null == IGGGAMCABOJ))
		{
			CCPACBKBIMC(TimelineRoot);
			IGGGAMCABOJ.transform.SetParent(TimelineRoot, worldPositionStays: false);
			CurTimelinePlayableDirectorObj = IGGGAMCABOJ;
			CurTimelinePlayableDirector = IGGGAMCABOJ.GetComponent<PlayableDirector>();
		}
	}

	private void OnApplicationQuit()
	{
	}

	public void CFPLPPJHHFG(GameObject BPHHALPPCME)
	{
		MainCamera = BPHHALPPCME;
	}

	public void OBDBNNJGOEP()
	{
		if (!(null == CurTimelinePlayableDirectorObj))
		{
			UnityEngine.Object.DestroyImmediate(CurTimelinePlayableDirectorObj);
			CurTimelinePlayableDirectorObj = null;
		}
	}

	public void JLKCLNKNGPK(GameObject GOACBOPDBFI)
	{
		ArtNode = GOACBOPDBFI;
	}

	public void CCPACBKBIMC(Transform MICPCICMKBC)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and F4
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0028->IL005d: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0003: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/<< (int)/*Error near IL_0004: Stack underflow*/)
			{
				if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_003c: Stack underflow*/ == /*Error near IL_003c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked(/*Error near IL_0040: Stack underflow*/ + /*Error near IL_003e: ldarg 2 (out-of-bounds)*/) >= 859708990)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004c: Stack underflow*/ > /*Error near IL_004c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_004c;
		}
		if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
		{
			if (/*Error near IL_0024: Stack underflow*/ <= /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0026: Stack underflow*/ <= /*Error near IL_0026: Stack underflow*/)
			{
				if (/*Error near IL_0028: Stack underflow*/ <= /*Error near IL_0028: Stack underflow*/)
				{
					if (/*Error near IL_0029: Stack underflow*/ * /*Error near IL_0029: Stack underflow*/!= 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = /*Error near IL_002e: Stack underflow*/& /*Error near IL_002e: Stack underflow*/;
					if (!((float)/*Error near IL_0031: Stack underflow*/ < ((float[])/*Error near IL_002f: Stack underflow*/)[val]))
					{
						if (/*Error near IL_0036: Stack underflow*/ >= /*Error near IL_0036: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_003b: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_003d: Stack underflow*/ > /*Error near IL_003d: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0042: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0048: Stack underflow*/ <= 8)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_004a: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_004c: Stack underflow*/ > /*Error near IL_004c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_004c;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
			else
			{
				if (/*Error near IL_005c: Stack underflow*/ <= /*Error near IL_005c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_005d: Stack underflow*/* /*Error near IL_005d: Stack underflow*/;
			}
			/*Error near IL_005d: Unknown opcode: 0xFE35*/;
		}
		_003F val2 = checked(/*Error near IL_0056: Stack underflow*/ * this);
		goto IL_0056;
		IL_0056:
		if (/*Error near IL_0058: Stack underflow*/ >= val2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0058: Unknown opcode: 0xAF*/;
		IL_004c:
		if (/*Error near IL_0051: Stack underflow*/ == /*Error near IL_0051: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
		{
			if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error near IL_000f: Invalid branch target*/;
			}
			if (/*Error near IL_0046: Stack underflow*/ != /*Error near IL_0046: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0046: Unknown opcode: 0xAE*/;
		}
		checked
		{
			val2 = unchecked(/*Error near IL_0054: Stack underflow*/ % /*Error near IL_0054: Stack underflow*/) * this;
			goto IL_0056;
		}
	}

	private void Awake()
	{
	}

	public void LDBJHLBDMND(OHMMAICBLIO MKCOPLHNHFG)
	{
		BKBEIHBGCJK = MKCOPLHNHFG;
		if (null == BarrackCharacterCanvas)
		{
			AIIMBCCBAFK();
		}
		BarrackCharacterCanvas.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Weapon);
		BarrackCharacterCameraCtrl.BarrackWeaponLight.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Weapon);
		if (null != CurWeaponModel)
		{
			CurWeaponModel.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Weapon);
		}
		if (null != CurModel)
		{
			CurModel.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Role || BKBEIHBGCJK == OHMMAICBLIO.Dorm);
		}
		if (null != ArtNode)
		{
			ArtNode.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Role || BKBEIHBGCJK == OHMMAICBLIO.Dorm);
		}
		if (null != LightSetting)
		{
			LightSetting.SetActive(BKBEIHBGCJK == OHMMAICBLIO.Role || BKBEIHBGCJK == OHMMAICBLIO.Dorm);
		}
		if (null != MainCamera)
		{
			MainCamera.SetActive(BKBEIHBGCJK != OHMMAICBLIO.Command);
		}
		if (null != ToolsCamera)
		{
			ToolsCamera.SetActive(BKBEIHBGCJK != OHMMAICBLIO.Command);
		}
		ModelRoot.localEulerAngles = new Vector3(0f, 180f, 0f);
		switch (BKBEIHBGCJK)
		{
		case OHMMAICBLIO.Weapon:
			BarrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
			break;
		case OHMMAICBLIO.Dorm:
			ModelRoot.localEulerAngles = new Vector3(0f, 0f, 0f);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case OHMMAICBLIO.Role:
		case OHMMAICBLIO.Command:
			break;
		}
	}

	public void AEOCJGOEJGN()
	{
	}

	public void BKKMOGLLMNO(string FIKNBIHIBGG, AnimationClip OGJBIGNIFEL)
	{
		if (ModelAnimatorClipChangeHelper != null)
		{
			ModelAnimatorClipChangeHelper.BKKMOGLLMNO(FIKNBIHIBGG, OGJBIGNIFEL);
		}
	}

	public void KPBDCIIHDEA(string NAGFLLICFPB)
	{
	}

	private void CGHNFICKFND()
	{
		foreach (TrackAsset outputTrack in ((TimelineAsset)BAEPCJHPAAN.playableAsset).GetOutputTracks())
		{
			foreach (IMarker marker in outputTrack.GetMarkers())
			{
				if (marker is BarrackFrameMessageMaker && marker is BarrackTimelineResetIdleMaker barrackTimelineResetIdleMaker)
				{
					barrackTimelineResetIdleMaker.time = 0.0;
					return;
				}
			}
		}
	}

	public void KOGCIKIANFG(GameObject BPHHALPPCME)
	{
		ToolsCamera = BPHHALPPCME;
	}

	public void DPFICIBAILK(GameObject BPHHALPPCME)
	{
		CurModel = BPHHALPPCME;
		CCPACBKBIMC(ModelRoot);
		if (null != BPHHALPPCME)
		{
			BPHHALPPCME.transform.SetParent(ModelRoot, worldPositionStays: false);
			BPHHALPPCME.transform.localPosition = Vector3.zero;
			DNOKEFJFPGD();
		}
	}
}
