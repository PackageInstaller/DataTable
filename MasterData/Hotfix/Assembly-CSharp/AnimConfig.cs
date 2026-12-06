using UnityEngine;

[DisallowMultipleComponent]
public class AnimConfig : MonoBehaviour
{
	public float RoleRadius = 0.3f;

	public float LeaningOffset = 0.5f;

	public float MaxWalkDistance = 2.55f;

	public float MinRunStartDistance = 0.9f;

	public float RunStopDistance = 1.192f;

	public float ChargeStopDistance = 0.9f;

	public float HCRunStopDistance = 0.9f;

	public float LCRunStopDistance = 0.9f;

	public float WalkStopDistance = 0.1f;

	public uint ClimbUpMatchFrameIndex = 15u;

	public float ClimbUpMatchOffset = 0.4f;

	public float DzClimbUpMatchOffset = 0.4f;

	public float ClimbDownMatchOffset = 1.2f;

	public float DzClimbDownMatchOffset = 1.2f;

	public float TabbingStartOffset = 0.8f;

	public float TabbingMatchEndNormalizedTime = 0.3f;

	public AnimationCurve TabbingMatchCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public float HCMatchStartNormalizedTime;

	public float HCMatchEndNormalizedTime = 0.5f;

	public float LCMatchStartNormalizedTime;

	public float LCMatchEndNormalizedTime = 0.5f;

	public float IKWeightTransitionDuration = 0.25f;

	public float IKRotateAngleLimit = 90f;

	public float BackCoverMchTgtNormalizedTime = 0.75f;

	public DLKCFCPAFPC LookAtTransitionCurve = DLKCFCPAFPC.easeInOutCubic;

	public float LookAtTransitionDuration = 0.25f;

	public float IkMinDistance = 2f;

	public bool IsFreeAimIk;

	public bool StandSuppressIKEnabled = true;

	public Vector2 SwitchCoverMatchNormalizedTime = new Vector2(0.35f, 0.5f);

	public float CorneringSpeedAttenuation = 0.75f;

	public float MaxTurnOffset = 1.25f;

	public float TurnOffsetScale = 0.55f;

	public int[] ForceStandSkill;

	public bool HideModelCoverRender;

	private bool PMNCGOFDLFH;

	public void CHOPFKJAGKG(bool NMBFAHLNFFF)
	{
		PMNCGOFDLFH = NMBFAHLNFFF;
	}

	public float ENKHEDFMEMH()
	{
		if (PMNCGOFDLFH)
		{
			PMNCGOFDLFH = false;
			return DzClimbUpMatchOffset;
		}
		return ClimbUpMatchOffset;
	}

	public float AEFBLOOHDLJ(Animator JODIKCJCEIP, string AFBJJHNDMON, string DEPGFKOPPOH, string PMOLGFMCCEH, string ADFAFGDMBLM, float ILCDJPJKMIA, int DBCJOJGIAGB = 0, int HDCGHBFHGMJ = 500)
	{
		if (JODIKCJCEIP == null)
		{
			return ILCDJPJKMIA;
		}
		if (JODIKCJCEIP.runtimeAnimatorController == null)
		{
			return ILCDJPJKMIA;
		}
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= JODIKCJCEIP.layerCount)
		{
			return ILCDJPJKMIA;
		}
		if (string.IsNullOrEmpty(DEPGFKOPPOH) || string.IsNullOrEmpty(PMOLGFMCCEH) || string.IsNullOrEmpty(ADFAFGDMBLM))
		{
			return ILCDJPJKMIA;
		}
		if (HDCGHBFHGMJ <= 0)
		{
			HDCGHBFHGMJ = 500;
		}
		JODIKCJCEIP.Play(DEPGFKOPPOH, DBCJOJGIAGB, 0f);
		JODIKCJCEIP.Update(1f);
		JODIKCJCEIP.SetTrigger(ADFAFGDMBLM);
		JODIKCJCEIP.Update(1E-05f);
		Vector3 position = JODIKCJCEIP.transform.position;
		float deltaTime = 1f / 60f;
		bool flag = false;
		for (int i = 0; i < HDCGHBFHGMJ; i++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(DBCJOJGIAGB);
			_ = currentAnimatorStateInfo.fullPathHash;
			_ = currentAnimatorStateInfo.normalizedTime;
			if (currentAnimatorStateInfo.IsName(PMOLGFMCCEH))
			{
				flag = true;
				break;
			}
			if (JODIKCJCEIP.IsInTransition(DBCJOJGIAGB))
			{
				AnimatorStateInfo nextAnimatorStateInfo = JODIKCJCEIP.GetNextAnimatorStateInfo(DBCJOJGIAGB);
				_ = nextAnimatorStateInfo.fullPathHash;
				_ = nextAnimatorStateInfo.normalizedTime;
				nextAnimatorStateInfo.IsName(PMOLGFMCCEH);
			}
			JODIKCJCEIP.Update(deltaTime);
		}
		if (!flag)
		{
			return ILCDJPJKMIA;
		}
		Vector3 vector = JODIKCJCEIP.transform.position - position;
		_ = $"{JODIKCJCEIP.gameObject.name} {AFBJJHNDMON} 实际位移为{vector.magnitude}";
		return vector.magnitude;
	}

	public float BCKANLHAOPK()
	{
		if (PMNCGOFDLFH)
		{
			PMNCGOFDLFH = false;
			return DzClimbDownMatchOffset;
		}
		return ClimbDownMatchOffset;
	}
}
