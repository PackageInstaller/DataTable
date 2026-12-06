using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;

public class CGJEPCKAEGG : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class FPHJJBMELEF
	{
		public bool turnDone;

		public float turnElapsed;

		public float turnDuration;

		public Transform container;

		public Quaternion turnStartRot;

		public Quaternion turnTargetRot;

		public CGJEPCKAEGG _003C_003E4__this;

		public CinemachineSmoothPath trackPath;

		public HashSet<uint> workedPoints;

		public Dictionary<uint, AVG3DCharacterPathMovePoint> pointsDict;

		public AVG3DEngine engine;

		public string targetGunName;

		public string targetGunShortName;

		public GameObject targetGun;

		public FPHJJBMELEF()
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

		internal void JJBCKOIFLGH()
		{
			if (!turnDone)
			{
				turnElapsed += Time.deltaTime;
				float num = Mathf.Clamp01(turnElapsed / turnDuration);
				float t = (1f - Mathf.Cos(num * (float)Math.PI)) * 0.5f;
				container.rotation = Quaternion.Slerp(turnStartRot, turnTargetRot, t);
				if (num >= 1f)
				{
					container.rotation = turnTargetRot;
					turnDone = true;
					_003C_003E4__this.FNHCIAKJILA.enabled = true;
				}
				return;
			}
			_003C_003E4__this.FNHCIAKJILA.m_Speed = Mathf.SmoothDamp(_003C_003E4__this.FNHCIAKJILA.m_Speed, _003C_003E4__this.LHHJNCHBKPH, ref _003C_003E4__this.HEIAOIKKPOO, 0.3f);
			uint num2 = (uint)math.floor(trackPath.ToNativePathUnits(_003C_003E4__this.FNHCIAKJILA.m_Position, CinemachinePathBase.PositionUnits.Distance));
			if (workedPoints.Add(num2) && pointsDict.TryGetValue(num2, out var value))
			{
				if (!trackPath.m_Looped && (float)num2 >= trackPath.MaxPos)
				{
					_003C_003E4__this.OJLILNHNNAI(engine, targetGunName, targetGunShortName);
				}
				else
				{
					_003C_003E4__this.HIKLIBIBKCB(engine, value, targetGun, targetGunName);
				}
			}
		}
	}

	private AVG3DCommand_CharacterPathMove JNFGNKKGPHP;

	private const float EFMOOIKLNGI = 0.3f;

	private const float HPFECCOCIFJ = 0.35f;

	private float LHHJNCHBKPH;

	private float HEIAOIKKPOO;

	public string EEOJANDGDGI;

	public uint GLMHFKJLMDP;

	public string JANFKIIFBHG;

	public List<AVG3DCharacterPathMovePoint> MGGAMAAKFEI;

	public bool NADNIHHCNMN;

	private bool OJLEIAEELEK;

	private CinemachineDollyCart FNHCIAKJILA;

	private AVG3DCharacterPathMovePoint OIEABOAELNM;

	private LobbyCharacterParams DNCCMPPBFAL;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		FPHJJBMELEF CS_0024_003C_003E8__locals65 = new FPHJJBMELEF();
		CS_0024_003C_003E8__locals65._003C_003E4__this = this;
		CS_0024_003C_003E8__locals65.engine = KABEFJGNOMD;
		base.IDELALHLBFE(CS_0024_003C_003E8__locals65.engine);
		LoggerHelper.Info($"[AVG3D] BeginPathMove: trackName[{JANFKIIFBHG}] gunName[{EEOJANDGDGI}] gunId[{GLMHFKJLMDP}]");
		CS_0024_003C_003E8__locals65.trackPath = CS_0024_003C_003E8__locals65.engine.IEMJPCPOJKP.FPAIKGBHDKI(JANFKIIFBHG);
		if (CS_0024_003C_003E8__locals65.trackPath == null)
		{
			LoggerHelper.Error("[AVG3D] 没有找到对应轨道: Track Name[" + JANFKIIFBHG + "]");
			return;
		}
		CS_0024_003C_003E8__locals65.targetGun = CS_0024_003C_003E8__locals65.engine.IEMJPCPOJKP.JIPOHBMMHEL(EEOJANDGDGI);
		if (CS_0024_003C_003E8__locals65.targetGun == null)
		{
			LoggerHelper.Error("[AVG3D] 获取人形模型失败: gunName:[" + EEOJANDGDGI + "]");
			return;
		}
		CS_0024_003C_003E8__locals65.targetGunName = CS_0024_003C_003E8__locals65.targetGun.name.Replace("(Clone)", "");
		CS_0024_003C_003E8__locals65.targetGunShortName = BIMHIAPDNGO.PIMONAKJDED(CS_0024_003C_003E8__locals65.targetGun.name);
		DNCCMPPBFAL = CS_0024_003C_003E8__locals65.targetGun.GetComponent<LobbyCharacterParams>();
		CS_0024_003C_003E8__locals65.container = CS_0024_003C_003E8__locals65.targetGun.transform.parent;
		FNHCIAKJILA = CS_0024_003C_003E8__locals65.engine.IEMJPCPOJKP.FIACFGCJONI(CS_0024_003C_003E8__locals65.container.gameObject);
		FNHCIAKJILA.enabled = false;
		FNHCIAKJILA.m_Speed = 0f;
		FNHCIAKJILA.m_Position = 0f;
		FNHCIAKJILA.transform.position = CS_0024_003C_003E8__locals65.trackPath.EvaluatePositionAtUnit(0f, CinemachinePathBase.PositionUnits.Distance);
		LHHJNCHBKPH = 0f;
		HEIAOIKKPOO = 0f;
		FNHCIAKJILA.m_PositionUnits = CinemachinePathBase.PositionUnits.Distance;
		FNHCIAKJILA.m_Path = CS_0024_003C_003E8__locals65.trackPath;
		CS_0024_003C_003E8__locals65.workedPoints = new HashSet<uint>();
		CS_0024_003C_003E8__locals65.pointsDict = new Dictionary<uint, AVG3DCharacterPathMovePoint>();
		foreach (AVG3DCharacterPathMovePoint item in MGGAMAAKFEI)
		{
			if (CS_0024_003C_003E8__locals65.pointsDict.ContainsKey(item.index))
			{
				LoggerHelper.Error($"[AVG3D] 发现重复的轨道点位配置: trackName:[{JANFKIIFBHG}] pointIndex:[{item.index}]");
			}
			CS_0024_003C_003E8__locals65.pointsDict.set_Item(item.index, item);
			if (OIEABOAELNM == null || item.index > OIEABOAELNM.index)
			{
				OIEABOAELNM = item;
			}
		}
		CS_0024_003C_003E8__locals65.turnStartRot = CS_0024_003C_003E8__locals65.container.rotation;
		CS_0024_003C_003E8__locals65.turnTargetRot = CS_0024_003C_003E8__locals65.trackPath.EvaluateOrientationAtUnit(0f, CinemachinePathBase.PositionUnits.Distance);
		CS_0024_003C_003E8__locals65.turnElapsed = 0f;
		float num = Quaternion.Angle(CS_0024_003C_003E8__locals65.turnStartRot, CS_0024_003C_003E8__locals65.turnTargetRot);
		CS_0024_003C_003E8__locals65.turnDuration = num / 180f;
		CS_0024_003C_003E8__locals65.turnDone = num < 1f;
		CS_0024_003C_003E8__locals65.engine.IEMJPCPOJKP.JAKEBIAHLDN(EEOJANDGDGI, () =>
		{
			if (!CS_0024_003C_003E8__locals65.turnDone)
			{
				CS_0024_003C_003E8__locals65.turnElapsed += Time.deltaTime;
				float num2 = Mathf.Clamp01(CS_0024_003C_003E8__locals65.turnElapsed / CS_0024_003C_003E8__locals65.turnDuration);
				float t = (1f - Mathf.Cos(num2 * (float)Math.PI)) * 0.5f;
				CS_0024_003C_003E8__locals65.container.rotation = Quaternion.Slerp(CS_0024_003C_003E8__locals65.turnStartRot, CS_0024_003C_003E8__locals65.turnTargetRot, t);
				if (num2 >= 1f)
				{
					CS_0024_003C_003E8__locals65.container.rotation = CS_0024_003C_003E8__locals65.turnTargetRot;
					CS_0024_003C_003E8__locals65.turnDone = true;
					CS_0024_003C_003E8__locals65._003C_003E4__this.FNHCIAKJILA.enabled = true;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals65._003C_003E4__this.FNHCIAKJILA.m_Speed = Mathf.SmoothDamp(CS_0024_003C_003E8__locals65._003C_003E4__this.FNHCIAKJILA.m_Speed, CS_0024_003C_003E8__locals65._003C_003E4__this.LHHJNCHBKPH, ref CS_0024_003C_003E8__locals65._003C_003E4__this.HEIAOIKKPOO, 0.3f);
				uint num3 = (uint)math.floor(CS_0024_003C_003E8__locals65.trackPath.ToNativePathUnits(CS_0024_003C_003E8__locals65._003C_003E4__this.FNHCIAKJILA.m_Position, CinemachinePathBase.PositionUnits.Distance));
				if (CS_0024_003C_003E8__locals65.workedPoints.Add(num3) && CS_0024_003C_003E8__locals65.pointsDict.TryGetValue(num3, out var value))
				{
					if (!CS_0024_003C_003E8__locals65.trackPath.m_Looped && (float)num3 >= CS_0024_003C_003E8__locals65.trackPath.MaxPos)
					{
						CS_0024_003C_003E8__locals65._003C_003E4__this.OJLILNHNNAI(CS_0024_003C_003E8__locals65.engine, CS_0024_003C_003E8__locals65.targetGunName, CS_0024_003C_003E8__locals65.targetGunShortName);
					}
					else
					{
						CS_0024_003C_003E8__locals65._003C_003E4__this.HIKLIBIBKCB(CS_0024_003C_003E8__locals65.engine, value, CS_0024_003C_003E8__locals65.targetGun, CS_0024_003C_003E8__locals65.targetGunName);
					}
				}
			}
		});
		if (!NADNIHHCNMN)
		{
			CS_0024_003C_003E8__locals65.engine.IEMJPCPOJKP.PANGNBKHLDF(EEOJANDGDGI, MGEGKPGABOE);
		}
		FNHCIAKJILA.m_Position = 0f;
		FNHCIAKJILA.m_Speed = 0f;
		LHHJNCHBKPH = 0f;
		HEIAOIKKPOO = 0f;
		if (CS_0024_003C_003E8__locals65.turnDone)
		{
			FNHCIAKJILA.enabled = true;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DPathMoveManualEnd, APNFCCCIFPG);
	}

	private void HIKLIBIBKCB(AVG3DEngine KABEFJGNOMD, AVG3DCharacterPathMovePoint PLBJLNMMDCI, GameObject LCMEBCKIGLP, string KKECMLEGODA)
	{
		if (PLBJLNMMDCI == null)
		{
			return;
		}
		List<AnimationParam> list = new List<AnimationParam>();
		if (LCMEBCKIGLP != null)
		{
			AnimationParam[] animationParams = PLBJLNMMDCI.animationParams;
			if (animationParams.Length != 0)
			{
				AnimationParam animationParam = new AnimationParam();
				AnimationParam animationParam2 = animationParams[0];
				animationParam.animationName = animationParam2.animationName;
				animationParam.delay = animationParam2.delay;
				animationParam.isLoop = animationParam2.isLoop;
				animationParam.animationCandidates = animationParam2.animationCandidates;
				list.Add(animationParam);
				animationParam.animationName = BIMHIAPDNGO.ECGLOGBBDMB(this, animationParam2, KKECMLEGODA);
				bool flag = animationParam2.animationName.Contains("Walk");
				if (DNCCMPPBFAL != null)
				{
					LHHJNCHBKPH = (flag ? DNCCMPPBFAL.MoveSpeed : DNCCMPPBFAL.SprintSpeed);
				}
				else
				{
					LHHJNCHBKPH = (flag ? 1f : 4f);
				}
			}
		}
		AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI = new AVG3DCharacterManager.NMHEAHMIGMN(EEOJANDGDGI, GLMHFKJLMDP, list, null, LKAHMMGPCIF: false, KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.Count != 0);
		KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(bLBAOLKJKLI);
	}

	private void APNFCCCIFPG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is uint num && num == GLMHFKJLMDP)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DPathMoveManualEnd, APNFCCCIFPG);
			MGEGKPGABOE();
		}
	}

	private void OJLILNHNNAI(AVG3DEngine KABEFJGNOMD, string KKECMLEGODA, string NEAHGOLFGOO)
	{
		if (!OJLEIAEELEK)
		{
			OJLEIAEELEK = true;
			LHHJNCHBKPH = 0f;
			FNHCIAKJILA.m_Speed = 0f;
			FNHCIAKJILA.enabled = false;
			KABEFJGNOMD.IEMJPCPOJKP.OECNENIDECO(EEOJANDGDGI);
			KABEFJGNOMD.IEMJPCPOJKP.CBDEFOAKJEP(EEOJANDGDGI);
			BIMHIAPDNGO metaData = KABEFJGNOMD.IBLHFEPPAHI.MetaData;
			if (metaData != null && metaData.HMNOGEMOGHA.TryGetValue(EEOJANDGDGI, out var value))
			{
				KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(value, BNOPMGHLOHL: true, IINHHHNKGOE: true);
				return;
			}
			AnimationParam animationParam = new AnimationParam();
			animationParam.animationName = NEAHGOLFGOO + "/{0}Control/Control_{0}_Idle_0_Loop";
			animationParam.delay = 0f;
			animationParam.isLoop = true;
			animationParam.animationCandidates = null;
			animationParam.animationName = BIMHIAPDNGO.ECGLOGBBDMB(this, animationParam, KKECMLEGODA);
			AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI = new AVG3DCharacterManager.NMHEAHMIGMN(EEOJANDGDGI, GLMHFKJLMDP, new List<AnimationParam> { animationParam }, null, LKAHMMGPCIF: false, KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.Count != 0);
			KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(bLBAOLKJKLI);
		}
	}

	private void MGEGKPGABOE()
	{
		if (!OJLEIAEELEK && !(HEKHEAHDAFN == null) && !(FNHCIAKJILA == null))
		{
			AVG3DEngine aVG3DEngine = HEKHEAHDAFN;
			GameObject gameObject = HEKHEAHDAFN.IEMJPCPOJKP.JIPOHBMMHEL(EEOJANDGDGI);
			if (!(gameObject == null))
			{
				CinemachineSmoothPath cinemachineSmoothPath = aVG3DEngine.IEMJPCPOJKP.FPAIKGBHDKI(JANFKIIFBHG);
				string kKECMLEGODA = gameObject.name.Replace("(Clone)", "");
				string nEAHGOLFGOO = BIMHIAPDNGO.PIMONAKJDED(gameObject.name);
				FNHCIAKJILA.m_Position = cinemachineSmoothPath.PathLength;
				FNHCIAKJILA.transform.position = cinemachineSmoothPath.EvaluatePositionAtUnit(cinemachineSmoothPath.PathLength, CinemachinePathBase.PositionUnits.Distance);
				FNHCIAKJILA.transform.rotation = cinemachineSmoothPath.EvaluateOrientationAtUnit(cinemachineSmoothPath.PathLength, CinemachinePathBase.PositionUnits.Distance);
				HIKLIBIBKCB(aVG3DEngine, OIEABOAELNM, gameObject, kKECMLEGODA);
				OJLILNHNNAI(aVG3DEngine, kKECMLEGODA, nEAHGOLFGOO);
			}
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	public CGJEPCKAEGG(AVG3DCommandBase MDBDANPOIGA)
		: base(MDBDANPOIGA)
	{
		if (KILDIENPFIK != null)
		{
			JNFGNKKGPHP = KILDIENPFIK as AVG3DCommand_CharacterPathMove;
			EEOJANDGDGI = JNFGNKKGPHP.characterName;
			GLMHFKJLMDP = JNFGNKKGPHP.gunId;
			JANFKIIFBHG = JNFGNKKGPHP.trackName;
			MGGAMAAKFEI = JNFGNKKGPHP.points;
			if (MGGAMAAKFEI == null)
			{
				MGGAMAAKFEI = new List<AVG3DCharacterPathMovePoint>();
			}
			NADNIHHCNMN = JNFGNKKGPHP.keepMovingToNextPage;
		}
	}
}
