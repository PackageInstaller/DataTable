using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using Framework.Model;
using Google.Protobuf.Collections;
using LogEngine;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;

public class DarkZoneTeamCameraCtrl : MonoBehaviour
{
	public class PLAPAKBJICJ : UnityEvent<CinemachineVirtualCameraBase>
	{
	}

	[CompilerGenerated]
	private sealed class ECKIFKCOBOK
	{
		public bool needLookAt;

		public DarkZoneTeamCameraCtrl _003C_003E4__this;

		public ECKIFKCOBOK()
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

		internal void MNMNHMEEDDF()
		{
			if (_003C_003E4__this.BAENNCJPODH != null && !needLookAt)
			{
				_003C_003E4__this.BAENNCJPODH.enabled = false;
			}
		}
	}

	[CompilerGenerated]
	private sealed class KPHMFBCDAHA
	{
		public float to;

		public ECKIFKCOBOK CS_0024_003C_003E8__locals1;

		internal float IJGBKEFJMHP()
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null)
			{
				return CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.solver.IKPositionWeight;
			}
			return to;
		}

		public KPHMFBCDAHA()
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

	public CinemachineVirtualCameraBase captainCamera;

	public CinemachineVirtualCameraBase prepareCamera;

	public CinemachineVirtualCameraBase camera1;

	public CinemachineVirtualCameraBase camera2;

	public CinemachineVirtualCameraBase camera3;

	public CinemachineVirtualCameraBase camera4;

	public CinemachineVirtualCameraBase camera5;

	public float lookAtTransitionTime = 0.5f;

	public float cameraTargetDistance = 1.6f;

	private CinemachineVirtualCameraBase[] NJLEOHMFOEM;

	private CinemachineVirtualCameraBase[] IEOACMJIGIG;

	private GameObject[] GLGAHNKKCIM;

	private Tweener MOHENNJJHLB;

	private LookAtIK BAENNCJPODH;

	private GameObject NBJAKDNBEJJ;

	private Camera KPADMDOFCMJ;

	private CinemachineBrain PBEJFEMAHBK;

	private RotationConstraint CIJMHPALJJK;

	private GameObject IPBJCJALGGB;

	private GameObject EFDOEMFPAJH;

	public bool test;

	public uint testGunId;

	public GameObject testCaptainModel;

	public FDHHFHFDMNC testType;

	private uint AJMPJOKEEOM;

	private FDHHFHFDMNC FMCBHFHLAEP;

	public PLAPAKBJICJ cameraBlendFinished;

	private bool KGEKFBDLADF;

	public RepeatedField<uint> gunList;

	private static DarkZoneTeamCameraCtrl HIBKCGELMJI;

	public float colorDuration = 0.3f;

	public Color darkColor = new Color(0.1f, 0.1f, 0.1f);

	private static readonly int JKDHCKNDHDH = Shader.PropertyToID("_FinalTint");

	private List<Material>[] GCHHKDPLKDL = new List<Material>[5];

	private List<Tweener>[] OMDMACHFKNJ;

	private const int NKPDGJNLCJG = 5;

	public static DarkZoneTeamCameraCtrl IMEHFOJFKKB => HIBKCGELMJI;

	public void LDHDCIHLNME(int LMOJOLOLOCJ, Color DEMILDDLMBN)
	{
		if (GCHHKDPLKDL.Length <= LMOJOLOLOCJ || GCHHKDPLKDL[LMOJOLOLOCJ] == null)
		{
			return;
		}
		foreach (Material item in GCHHKDPLKDL[LMOJOLOLOCJ])
		{
			GCFILGHFDMN.ACADNFGLFPG(item, DEMILDDLMBN);
		}
	}

	public void PMLHPOMFPFA(int LMOJOLOLOCJ, bool BLHOPCOFODM = true)
	{
		Color dEMILDDLMBN = (BLHOPCOFODM ? Color.white : darkColor);
		LDHDCIHLNME(LMOJOLOLOCJ, dEMILDDLMBN);
	}

	private void EILFOHAFMPJ()
	{
		if (gunList == null)
		{
			return;
		}
		if (gunList.Count > 5)
		{
			LoggerHelper.Error("暗区编队角色数量不正确！镜头配置错误！");
			return;
		}
		for (int i = 0; i < gunList.Count; i++)
		{
			bool flag = true;
			uint num = gunList[i];
			LHADPNKPPBN dataById = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				GDACGAEBKJM dataById2 = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(dataById.FDBEKJELOLI);
				if (dataById2 != null)
				{
					APNNAJEBNFO aPNNAJEBNFO = Singleton<PLDIEMHMMEP>.Instance.JHKPHGIPHAL(num);
					if (aPNNAJEBNFO != null && aPNNAJEBNFO.HKIAHPPIIPP)
					{
						ModelLgpBehaviour component = aPNNAJEBNFO.LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
						if ((bool)component)
						{
							Transform transform = component.EDMBEPIGOKE(PIMILFHPNJI.DzTeamCamera);
							if (transform != null)
							{
								float kIAGKGPHNBA = (float)dataById2.JNFKBNOIFBM[0];
								float gLIIOGCCCEC = (float)dataById2.JNFKBNOIFBM[1];
								float eMEKJLEKDKN = (float)dataById2.JNFKBNOIFBM[2];
								float oODDKKMIAIL = (float)dataById2.JNFKBNOIFBM[3];
								float jABFAKFAPAF = (float)dataById2.JNFKBNOIFBM[4];
								Vector3 eulerAngles = Quaternion.LookRotation(aPNNAJEBNFO.PPJGFEAOAKE.forward).eulerAngles;
								NCDBFFJEOKI(i, transform.position, eulerAngles, kIAGKGPHNBA, gLIIOGCCCEC, eMEKJLEKDKN, oODDKKMIAIL, jABFAKFAPAF);
								flag = false;
							}
							else
							{
								LoggerHelper.Error($"角色{aPNNAJEBNFO.LLJMDMEOLKJ.name}的Lgp节点{PIMILFHPNJI.DzTeamCamera}为空！");
							}
						}
						else
						{
							LoggerHelper.Error("角色" + aPNNAJEBNFO.LLJMDMEOLKJ.name + "不存在LgpBehaviour脚本！");
						}
					}
				}
			}
			if (flag)
			{
				uint num2 = LKPKEOCIFAI.FNDKCHDODEH.NMNOIKMOOOB;
				if (LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(num2) != null)
				{
					float kIAGKGPHNBA2 = 0f;
					float gLIIOGCCCEC2 = 0f;
					float eMEKJLEKDKN2 = 0f;
					float oODDKKMIAIL2 = 0f;
					float jABFAKFAPAF2 = 0f;
					int jFDBEBMJNEE = i;
					Vector3 aFEANGCIHIP = OMIGPBFOIEO(jFDBEBMJNEE);
					Vector3 pGLCAPKNPGF = KJFKOLBABJB(jFDBEBMJNEE);
					NCDBFFJEOKI(i, aFEANGCIHIP, pGLCAPKNPGF, kIAGKGPHNBA2, gLIIOGCCCEC2, eMEKJLEKDKN2, oODDKKMIAIL2, jABFAKFAPAF2);
				}
			}
		}
		HLONILHDGIL();
	}

	public int LIKLPCKDONI()
	{
		if (NJLEOHMFOEM != null)
		{
			return NJLEOHMFOEM.Length;
		}
		return 0;
	}

	public static float LALAILDFBII(float DHGMFPJDFNG)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xF0*/;
	}

	private void GPMAGHGFMNF(GameObject FPGEFLMBLHH, FDHHFHFDMNC PAPJDGEPNMB)
	{
		if (!(FPGEFLMBLHH != null))
		{
			return;
		}
		ECKIFKCOBOK eCKIFKCOBOK = new ECKIFKCOBOK();
		eCKIFKCOBOK._003C_003E4__this = this;
		eCKIFKCOBOK.needLookAt = PAPJDGEPNMB == FDHHFHFDMNC.Captain || PAPJDGEPNMB == FDHHFHFDMNC.TeamPanel;
		if (BAENNCJPODH == null || NBJAKDNBEJJ != FPGEFLMBLHH)
		{
			BAENNCJPODH = FPGEFLMBLHH.GetComponent<LookAtIK>();
			CinemachineBrain cinemachineBrain = CinemachineCore.Instance.FindPotentialTargetBrain(captainCamera);
			if (cinemachineBrain != null)
			{
				BAENNCJPODH.solver.target = cinemachineBrain.transform;
			}
			BAENNCJPODH.solver.IKPositionWeight = 0f;
			BAENNCJPODH.enabled = true;
		}
		if (!(BAENNCJPODH != null))
		{
			return;
		}
		KPHMFBCDAHA CS_0024_003C_003E8__locals11 = new KPHMFBCDAHA();
		CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = eCKIFKCOBOK;
		MOHENNJJHLB?.Pause();
		CS_0024_003C_003E8__locals11.to = (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt ? 1 : 0);
		if (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt)
		{
			BAENNCJPODH.solver.IKPositionWeight = 0f;
		}
		BAENNCJPODH.enabled = true;
		MOHENNJJHLB = DOTween.To(() => (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null) ? CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.solver.IKPositionWeight : CS_0024_003C_003E8__locals11.to, (float NECKPKCEBJM) =>
		{
			if (BAENNCJPODH != null)
			{
				BAENNCJPODH.solver.IKPositionWeight = NECKPKCEBJM;
			}
		}, CS_0024_003C_003E8__locals11.to, lookAtTransitionTime);
		Tweener mOHENNJJHLB = MOHENNJJHLB;
		mOHENNJJHLB.onComplete = (TweenCallback)Delegate.Combine(mOHENNJJHLB.onComplete, (TweenCallback)(() =>
		{
			if (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null && !CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt)
			{
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.enabled = false;
			}
		}));
		MOHENNJJHLB.Play();
	}

	private void DNGJEEOEGJA(CinemachineVirtualCameraBase AEILFKFIJHP)
	{
		cameraBlendFinished?.Invoke(AEILFKFIJHP);
		cameraBlendFinished.RemoveAllListeners();
	}

	public void FBDHCJNKKOB(GameObject PJIBLJBPEAO, int LMOJOLOLOCJ)
	{
		List<Material> list = new List<Material>();
		SkinnedMeshRenderer[] componentsInChildren = PJIBLJBPEAO.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			list.AddRange(skinnedMeshRenderer.materials);
		}
		GCHHKDPLKDL[LMOJOLOLOCJ] = list;
		OMDMACHFKNJ[LMOJOLOLOCJ].Clear();
		foreach (Material item in list)
		{
			_ = item;
			OMDMACHFKNJ[LMOJOLOLOCJ].Add(null);
		}
	}

	private void Start()
	{
		if (gunList != null && gunList.Count > 0)
		{
			uint num = gunList[0];
			if (num != 0)
			{
				PKMCADKMLAF(num, FDHHFHFDMNC.Captain, null);
			}
		}
		if (test)
		{
			PKMCADKMLAF(testGunId, testType, testCaptainModel);
		}
	}

	private void HLONILHDGIL()
	{
		RepeatedField<uint> repeatedField = gunList;
		if (repeatedField == null || repeatedField.Count <= 4)
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = IEOACMJIGIG[0];
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = IEOACMJIGIG[1];
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase3 = IEOACMJIGIG[2];
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase4 = IEOACMJIGIG[3];
			Vector3 eulerAngles = cinemachineVirtualCameraBase.transform.eulerAngles;
			Vector3 eulerAngles2 = cinemachineVirtualCameraBase2.transform.eulerAngles;
			Vector3 eulerAngles3 = cinemachineVirtualCameraBase3.transform.eulerAngles;
			Vector3 eulerAngles4 = cinemachineVirtualCameraBase4.transform.eulerAngles;
			float num = Mathf.Abs(LALAILDFBII(eulerAngles.y) - LALAILDFBII(eulerAngles3.y));
			float num2 = Mathf.Abs(LALAILDFBII(eulerAngles2.y) - LALAILDFBII(eulerAngles4.y));
			if (Mathf.Abs(num - 180f) < Mathf.Epsilon)
			{
				eulerAngles3.y += 0.5f;
				cinemachineVirtualCameraBase3.transform.eulerAngles = eulerAngles3;
			}
			if (Mathf.Abs(num2 - 180f) < Mathf.Epsilon)
			{
				eulerAngles4.y += 0.5f;
				cinemachineVirtualCameraBase4.transform.eulerAngles = eulerAngles4;
			}
		}
	}

	private Vector3 KJFKOLBABJB(int JFDBEBMJNEE)
	{
		int count = gunList.Count;
		string empty = string.Empty;
		switch (count)
		{
		case 3:
		case 4:
			switch (JFDBEBMJNEE)
			{
			case 0:
				empty = LKPKEOCIFAI.FNDKCHDODEH.HOKHDMNEOPM;
				break;
			case 1:
				empty = LKPKEOCIFAI.FNDKCHDODEH.NCFLAPAJBKE;
				break;
			case 2:
				empty = LKPKEOCIFAI.FNDKCHDODEH.JOKNANAINJC;
				break;
			case 3:
				empty = LKPKEOCIFAI.FNDKCHDODEH.FFPGGMCENDK;
				break;
			default:
				empty = LKPKEOCIFAI.FNDKCHDODEH.HOKHDMNEOPM;
				LoggerHelper.Error("index error...");
				break;
			}
			break;
		case 5:
			switch (JFDBEBMJNEE)
			{
			case 0:
				empty = LKPKEOCIFAI.FNDKCHDODEH.NAOHIOHMHEM;
				break;
			case 1:
				empty = LKPKEOCIFAI.FNDKCHDODEH.FJDMNJKOENG;
				break;
			case 2:
				empty = LKPKEOCIFAI.FNDKCHDODEH.MDGGKKFHFCC;
				break;
			case 3:
				empty = LKPKEOCIFAI.FNDKCHDODEH.ALONEANKDBK;
				break;
			case 4:
				empty = LKPKEOCIFAI.FNDKCHDODEH.OCILDEADAAM;
				break;
			default:
				empty = LKPKEOCIFAI.FNDKCHDODEH.NAOHIOHMHEM;
				LoggerHelper.Error("index error...");
				break;
			}
			break;
		default:
			LoggerHelper.ErrorFormat("预期外的长度:{0}", count);
			return Vector3.zero;
		}
		string[] array = empty.Split(',');
		if (array.Length < 3)
		{
			LoggerHelper.Error("Length error...");
			return Vector3.zero;
		}
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		LoggerHelper.ErrorFormat("Parse error,X:{0},Y:{1},Z:{2}...", array[0], array[1], array[2]);
		return Vector3.zero;
	}

	public void PKMCADKMLAF(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, GameObject PLLEJDJOAOE, bool HPMKKJHLDFO = true)
	{
		if (!HPMKKJHLDFO)
		{
			PBEJFEMAHBK.enabled = false;
		}
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		RepeatedField<double> repeatedField = null;
		RepeatedField<double> repeatedField2 = null;
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = NJLEOHMFOEM[(int)PAPJDGEPNMB];
		float fieldOfView = 60f;
		switch (PAPJDGEPNMB)
		{
		case FDHHFHFDMNC.Captain:
		{
			LHADPNKPPBN dataById3 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(GLMHFKJLMDP);
			if (dataById3 == null)
			{
				return;
			}
			GDACGAEBKJM dataById4 = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(dataById3.FDBEKJELOLI, ignoreEmpty: true);
			if (dataById4 != null)
			{
				return;
			}
			repeatedField = dataById4.LBNFHIHCMEJ;
			repeatedField2 = dataById4.GMIGBGDFGIC;
			zero = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
			zero2 = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
			IPBJCJALGGB.transform.position = zero + (Quaternion.Euler(zero2) * Vector3.forward).normalized * cameraTargetDistance;
			BMDACKBIMJD(cinemachineVirtualCameraBase, zero, zero2);
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.ONAHCNLNMNP;
			break;
		}
		case FDHHFHFDMNC.TeamPanel:
		case FDHHFHFDMNC.Weapon:
		{
			LHADPNKPPBN dataById = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(GLMHFKJLMDP);
			if (dataById == null)
			{
				return;
			}
			GDACGAEBKJM dataById2 = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(dataById.FDBEKJELOLI, ignoreEmpty: true);
			if (dataById2 != null)
			{
				return;
			}
			repeatedField = dataById2.GAGCCBFHEKJ;
			repeatedField2 = dataById2.BIEHCENIDAC;
			zero = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
			zero2 = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
			EFDOEMFPAJH.transform.position = zero + (Quaternion.Euler(zero2) * Vector3.forward).normalized * cameraTargetDistance;
			BMDACKBIMJD(cinemachineVirtualCameraBase, zero, zero2);
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.ONAHCNLNMNP;
			break;
		}
		case FDHHFHFDMNC.Position1:
		case FDHHFHFDMNC.Position2:
		case FDHHFHFDMNC.Position3:
		case FDHHFHFDMNC.Position4:
		case FDHHFHFDMNC.Position5:
			EILFOHAFMPJ();
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.EGJJKPNHEKG;
			break;
		}
		for (int i = 0; i < NJLEOHMFOEM.Length; i++)
		{
			if (i != (int)PAPJDGEPNMB)
			{
				NJLEOHMFOEM[i].gameObject.SetActive(value: false);
			}
		}
		cinemachineVirtualCameraBase.gameObject.SetActive(value: true);
		(cinemachineVirtualCameraBase as CinemachineVirtualCamera).m_Lens.FieldOfView = fieldOfView;
		if (test)
		{
			FMCBHFHLAEP = testType;
			AJMPJOKEEOM = testGunId;
		}
		NBJAKDNBEJJ = PLLEJDJOAOE;
		if (!HPMKKJHLDFO)
		{
			PBEJFEMAHBK.enabled = true;
		}
	}

	public void KAIDPLLIMEO(Light PKNAHFFHCKO)
	{
		if (KPADMDOFCMJ == null)
		{
			return;
		}
		CIJMHPALJJK = PKNAHFFHCKO.GetComponent<RotationConstraint>();
		if (CIJMHPALJJK != null)
		{
			for (int i = 0; i < CIJMHPALJJK.sourceCount; i++)
			{
				CIJMHPALJJK.RemoveSource(0);
			}
			CIJMHPALJJK.AddSource(new ConstraintSource
			{
				sourceTransform = KPADMDOFCMJ.transform,
				weight = 1f
			});
			CIJMHPALJJK.rotationOffset = new Vector3(0f, BarrackCharacterCameraCtrl.FGCKBAEJHIM.y - captainCamera.transform.eulerAngles.y, 0f);
			CIJMHPALJJK.constraintActive = true;
			CIJMHPALJJK.rotationAxis = UnityEngine.Animations.Axis.Y;
		}
	}

	private void BMDACKBIMJD(CinemachineVirtualCameraBase NKAHKKJICGA, Vector3 HIBJHKBGELE, Vector3 NHLPKFFGLCK)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ > (int)checked((byte)/*Error near IL_000f: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ > /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
		cameraBlendFinished = new PLAPAKBJICJ();
		KPADMDOFCMJ = GetComponent<Camera>();
		PBEJFEMAHBK = GetComponent<CinemachineBrain>();
		NJLEOHMFOEM = new CinemachineVirtualCameraBase[7] { captainCamera, prepareCamera, camera1, camera2, camera3, camera4, camera5 };
		IPBJCJALGGB = new GameObject("CM_Target_Captain");
		captainCamera.LookAt = IPBJCJALGGB.transform;
		EFDOEMFPAJH = new GameObject("CM_Target_Prepare");
		prepareCamera.LookAt = EFDOEMFPAJH.transform;
		OMDMACHFKNJ = new List<Tweener>[5];
		for (int i = 0; i < 5; i++)
		{
			OMDMACHFKNJ[i] = new List<Tweener>();
		}
		IEOACMJIGIG = new CinemachineVirtualCameraBase[5] { camera1, camera2, camera3, camera4, camera5 };
		GLGAHNKKCIM = new GameObject[IEOACMJIGIG.Length];
		for (int j = 0; j < IEOACMJIGIG.Length; j++)
		{
			GameObject gameObject = new GameObject($"CM_Target_{j + 1}");
			GLGAHNKKCIM[j] = gameObject;
			IEOACMJIGIG[j].Follow = gameObject.transform;
			IEOACMJIGIG[j].LookAt = gameObject.transform;
		}
		CinemachineVirtualCameraBase[] nJLEOHMFOEM = NJLEOHMFOEM;
		for (int k = 0; k < nJLEOHMFOEM.Length; k++)
		{
			CmBlendFinishedNotifier cmBlendFinishedNotifier = nJLEOHMFOEM[k].gameObject.AddComponent<CmBlendFinishedNotifier>();
			if (cmBlendFinishedNotifier.OnBlendFinished == null)
			{
				cmBlendFinishedNotifier.OnBlendFinished = new CmBlendFinishedNotifier.MDKHDNMLILA();
			}
			cmBlendFinishedNotifier.OnBlendFinished.AddListener(DNGJEEOEGJA);
		}
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.DGCELFCAHAH();
	}

	public void ANGBPAOJLPO()
	{
		List<Tweener>[] oMDMACHFKNJ = OMDMACHFKNJ;
		for (int i = 0; i < oMDMACHFKNJ.Length; i++)
		{
			foreach (Tweener item in oMDMACHFKNJ[i])
			{
				item?.Pause();
			}
		}
	}

	private Vector3 OMIGPBFOIEO(int JFDBEBMJNEE)
	{
		int count = gunList.Count;
		string empty = string.Empty;
		switch (count)
		{
		case 3:
		case 4:
			switch (JFDBEBMJNEE)
			{
			case 0:
				empty = LKPKEOCIFAI.FNDKCHDODEH.PBMFGKOCPAB;
				break;
			case 1:
				empty = LKPKEOCIFAI.FNDKCHDODEH.EGJPNHIHMNK;
				break;
			case 2:
				empty = LKPKEOCIFAI.FNDKCHDODEH.OAAMHDIBHPM;
				break;
			case 3:
				empty = LKPKEOCIFAI.FNDKCHDODEH.KFKDPLOJAPM;
				break;
			default:
				empty = LKPKEOCIFAI.FNDKCHDODEH.PBMFGKOCPAB;
				LoggerHelper.Error("index error...");
				break;
			}
			break;
		case 5:
			switch (JFDBEBMJNEE)
			{
			case 0:
				empty = LKPKEOCIFAI.FNDKCHDODEH.MIADKBPOPDM;
				break;
			case 1:
				empty = LKPKEOCIFAI.FNDKCHDODEH.MMFJEIJDKDP;
				break;
			case 2:
				empty = LKPKEOCIFAI.FNDKCHDODEH.PBEGOJCDJAA;
				break;
			case 3:
				empty = LKPKEOCIFAI.FNDKCHDODEH.OEDHHLINADI;
				break;
			case 4:
				empty = LKPKEOCIFAI.FNDKCHDODEH.CHFMOMKCOPM;
				break;
			default:
				empty = LKPKEOCIFAI.FNDKCHDODEH.MIADKBPOPDM;
				LoggerHelper.Error("index error...");
				break;
			}
			break;
		default:
			LoggerHelper.InfoFormat("预期外的长度:{0}", count);
			return Vector3.zero;
		}
		string[] array = empty.Split(',');
		if (array.Length < 3)
		{
			LoggerHelper.Error("Length error...");
			return Vector3.zero;
		}
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		LoggerHelper.ErrorFormat("Parse error,X:{0},Y:{1},Z:{2}...", array[0], array[1], array[2]);
		return Vector3.zero;
	}

	private void Update()
	{
		if (test && (testGunId != AJMPJOKEEOM || testType != FMCBHFHLAEP))
		{
			PKMCADKMLAF(testGunId, testType, testCaptainModel);
		}
	}

	private void OnDestroy()
	{
		HIBKCGELMJI = null;
		MOHENNJJHLB?.Pause();
		MOHENNJJHLB = null;
		UnityEngine.Object.Destroy(IPBJCJALGGB);
		IPBJCJALGGB = null;
		UnityEngine.Object.Destroy(EFDOEMFPAJH);
		EFDOEMFPAJH = null;
		GameObject[] gLGAHNKKCIM = GLGAHNKKCIM;
		for (int i = 0; i < gLGAHNKKCIM.Length; i++)
		{
			UnityEngine.Object.Destroy(gLGAHNKKCIM[i]);
		}
		GLGAHNKKCIM = null;
		if (CIJMHPALJJK != null)
		{
			CIJMHPALJJK.constraintActive = false;
		}
	}

	public void JBIPKAJILCK()
	{
		for (int i = 0; i < 5; i++)
		{
			MJHOOKNFGMM(i);
		}
	}

	public void MJLBJEAIBEP(int JFDBEBMJNEE)
	{
		for (int i = 0; i < 5; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				MJHOOKNFGMM(i);
			}
			else
			{
				MJHOOKNFGMM(i, MCHCBNJDIDL: false);
			}
		}
	}

	private void MJHOOKNFGMM(int LMOJOLOLOCJ, bool MCHCBNJDIDL = true)
	{
		Color dEMILDDLMBN = (MCHCBNJDIDL ? Color.white : darkColor);
		if (GCHHKDPLKDL.Length > LMOJOLOLOCJ && GCHHKDPLKDL[LMOJOLOLOCJ] != null)
		{
			for (int i = 0; i < GCHHKDPLKDL[LMOJOLOLOCJ].Count; i++)
			{
				Material gBHHJDCNCLH = GCHHKDPLKDL[LMOJOLOLOCJ].get_Item(i);
				OMDMACHFKNJ[LMOJOLOLOCJ].get_Item(i)?.Pause();
				OMDMACHFKNJ[LMOJOLOLOCJ].set_Item(i, GCFILGHFDMN.EDOJJKACDAO(gBHHJDCNCLH, dEMILDDLMBN, colorDuration));
			}
		}
	}

	private void NCDBFFJEOKI(int LMOJOLOLOCJ, Vector3 AFEANGCIHIP, Vector3 PGLCAPKNPGF, float KIAGKGPHNBA, float GLIIOGCCCEC, float EMEKJLEKDKN, float OODDKKMIAIL, float JABFAKFAPAF)
	{
		if (LMOJOLOLOCJ >= 0 && !(LMOJOLOLOCJ >= IEOACMJIGIG?.Length))
		{
			CinemachineVirtualCamera obj = IEOACMJIGIG[LMOJOLOLOCJ] as CinemachineVirtualCamera;
			obj.LookAt.position = AFEANGCIHIP;
			Vector3 vector = PGLCAPKNPGF;
			vector.y += 180f;
			float x = vector.x + GLIIOGCCCEC;
			float y = vector.y + EMEKJLEKDKN;
			CinemachineFramingTransposer cinemachineComponent = obj.GetCinemachineComponent<CinemachineFramingTransposer>();
			cinemachineComponent.m_CameraDistance = KIAGKGPHNBA;
			cinemachineComponent.m_ScreenX = OODDKKMIAIL;
			cinemachineComponent.m_ScreenY = JABFAKFAPAF;
			obj.transform.eulerAngles = new Vector3(x, y, 0f);
		}
	}

	[CompilerGenerated]
	private void KMFCFGMBDKF(float NECKPKCEBJM)
	{
		if (BAENNCJPODH != null)
		{
			BAENNCJPODH.solver.IKPositionWeight = NECKPKCEBJM;
		}
	}
}
