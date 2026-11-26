using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRealTimePetCatchHud : UIModule
{
	public enum RefreshReason
	{
		CatchInfoChange,
		HeldStateChange,
		SelectBallChange
	}

	private struct AimStateObjects
	{
		public GameObject goRoot;

		public GameObject stateNormal;

		public GameObject stateHold;

		public GameObject stateAlignDefault;

		public GameObject stateAlign;

		public GameObject stateAlignLow;

		public GameObject stateAlignMiddle;

		public GameObject stateAlignHigh;

		public AimStateObjects(GameObject root)
		{
			goRoot = root;
			if (root == null)
			{
				stateNormal = null;
				stateHold = null;
				stateAlignDefault = null;
				stateAlign = null;
				stateAlignLow = null;
				stateAlignMiddle = null;
				stateAlignHigh = null;
			}
			else
			{
				stateNormal = FindChildGo(root.transform, "state_normal");
				stateHold = FindChildGo(root.transform, "state_hold");
				stateAlignDefault = FindChildGo(root.transform, "state_align_default");
				stateAlign = FindChildGo(root.transform, "state_align");
				stateAlignLow = FindChildGo(root.transform, "state_align_low");
				stateAlignMiddle = FindChildGo(root.transform, "state_align_middle");
				stateAlignHigh = FindChildGo(root.transform, "state_align_high");
			}
		}

		private static GameObject FindChildGo(Transform parent, string name)
		{
			Transform transform = parent.Find(name);
			if (!(transform != null))
			{
				return null;
			}
			return transform.gameObject;
		}
	}

	private class ProbabilityNode
	{
		public GameObject go;

		public TextMeshProUGUI txtRate;

		public Animator animator;

		public LImage imgAnnoy;

		public int timerId;
	}

	private const string BIND_AIM_COMMONCARD = "aim_commoncard";

	private const string BIND_AIM_STARSHINECARD = "aim_starshinecard";

	private const string BIND_AIM_SHINECARD = "aim_shinecard";

	private const string BIND_PROBABILITY_ROOT = "probability_root";

	private static readonly float[] ZeroCatchRateInfos = new float[8];

	private GameObject m_probabilityRootGo;

	private AimStateObjects m_aimCommon;

	private AimStateObjects m_aimStarshine;

	private AimStateObjects m_aimShine;

	private ProbabilityNode m_probLow;

	private ProbabilityNode m_probMiddle;

	private ProbabilityNode m_probHigh;

	private ProbabilityNode m_probStarshine;

	private ProbabilityNode m_probShine;

	private Animator m_animatorCommon;

	private Animator m_animatorStarshine;

	private Animator m_animatorShine;

	private const float RateTweenSpeed = 60f;

	private const float RateTweenMinDuration = 0.08f;

	private const float RateTweenMaxDuration = 0.3f;

	private const float RateTweenEpsilon = 0.005f;

	private ProbabilityNode m_rateTweenNode;

	private float m_rateTweenFrom;

	private float m_rateTweenTo;

	private float m_rateTweenShown;

	private float m_rateTweenElapsed;

	private float m_rateTweenDuration;

	private bool m_rateTweenRunning;

	private int m_rateTweenGeneration;

	public override void BindComponent()
	{
		base.BindComponent();
		GameObject gameObject = bind.GetComponent<RectTransform>("aim_commoncard")?.gameObject;
		GameObject gameObject2 = bind.GetComponent<RectTransform>("aim_starshinecard")?.gameObject;
		GameObject gameObject3 = bind.GetComponent<RectTransform>("aim_shinecard")?.gameObject;
		m_probabilityRootGo = bind.GetComponent<RectTransform>("probability_root")?.gameObject;
		m_aimCommon = new AimStateObjects(gameObject);
		m_aimStarshine = new AimStateObjects(gameObject2);
		m_aimShine = new AimStateObjects(gameObject3);
		if (gameObject != null && gameObject.transform.childCount > 0)
		{
			m_animatorCommon = gameObject.transform.GetChild(0).GetComponent<Animator>();
		}
		if (gameObject2 != null && gameObject2.transform.childCount > 0)
		{
			m_animatorStarshine = gameObject2.transform.GetChild(0).GetComponent<Animator>();
		}
		if (gameObject3 != null && gameObject3.transform.childCount > 0)
		{
			m_animatorShine = gameObject3.transform.GetChild(0).GetComponent<Animator>();
		}
		InitProbabilityNodes(m_probabilityRootGo);
	}

	public override void Created()
	{
		UpdateAimCrosshairState(hasTarget: false, 0f, isPressed: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ForceHideAllProbability();
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			realTimePetCatchInstance.OnShoot += PlayShootAnimation;
			bool hasAimedTarget = realTimePetCatchInstance.HasAimedTarget;
			float[] currentCatchRateInfos = realTimePetCatchInstance.CurrentCatchRateInfos;
			MonsterData monsterData = realTimePetCatchInstance.AimedMonster?.GetEntity<MonsterEntity>()?.data;
			bool flag = hasAimedTarget && (PetCatchManager.CheckCatchRejectReason(monsterData) != PetCatchManager.ECatchRejectReason.None || PetCatchManager.CheckStarshineCatchRejectReason(monsterData, realTimePetCatchInstance.CurrentBallType) != PetCatchManager.EStarshineCatchRejectReason.None);
			Refresh(hasAimedTarget, flag ? ZeroCatchRateInfos : currentCatchRateInfos, realTimePetCatchInstance.IsFireButtonHeld, RefreshReason.CatchInfoChange, flag);
		}
	}

	private void ForceHideAllProbability()
	{
		ForceHideNode(m_probLow);
		ForceHideNode(m_probMiddle);
		ForceHideNode(m_probHigh);
		ForceHideNode(m_probStarshine);
		ForceHideNode(m_probShine);
	}

	private void ForceHideNode(ProbabilityNode node)
	{
		if (node != null && !(node.go == null))
		{
			CancelNodeTimer(node);
			if (node.animator != null)
			{
				node.animator.SetBool("Show", value: false);
			}
			node.go.SetActive(value: false);
		}
	}

	public override void OnClose()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			realTimePetCatchInstance.OnShoot -= PlayShootAnimation;
		}
		StopRateTween();
		ForceHideAllProbability();
		base.OnClose();
	}

	public void PlayShootAnimation()
	{
		Animator activeAnimator = GetActiveAnimator();
		if (activeAnimator != null && activeAnimator.gameObject.activeInHierarchy)
		{
			activeAnimator.SetTrigger("Shoot");
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.LaunchCatchCardSound);
		}
	}

	private Animator GetActiveAnimator()
	{
		int num = 0;
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			num = realTimePetCatchInstance.CurrentBallType;
		}
		return num switch
		{
			10 => m_animatorStarshine, 
			11 => m_animatorShine, 
			_ => m_animatorCommon, 
		};
	}

	public void Refresh(bool hasTarget, float[] infos, bool isPressed, RefreshReason reason, bool forceZero = false)
	{
		int ballType = 0;
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			ballType = realTimePetCatchInstance.CurrentBallType;
		}
		bool isAnnoyed = false;
		if (hasTarget && realTimePetCatchInstance != null && realTimePetCatchInstance.AimedMonster != null && realTimePetCatchInstance.AimedMonster.IsValid())
		{
			MonsterEntity entity = realTimePetCatchInstance.AimedMonster.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				int level = entity.data.level;
				EMonsterType monsterType = entity.data.monsterType;
				isAnnoyed = AzurWorld.PetCatchManagerMgr.GetPetCatchAnnoy(level, monsterType);
			}
			else
			{
				KiBoBossEntity entity2 = realTimePetCatchInstance.AimedMonster.GetEntity<KiBoBossEntity>();
				if (entity2 != null)
				{
					int level2 = entity2.data.level;
					EMonsterType enemyType = (EMonsterType)entity2.data.config.enemyType;
					isAnnoyed = AzurWorld.PetCatchManagerMgr.GetPetCatchAnnoy(level2, enemyType);
				}
			}
		}
		if (!hasTarget || infos == null || infos.Length == 0)
		{
			StopRateTween();
			UpdateProbabilityUI(ballType, 0f, hasRate: false, isAnnoyed: false);
			UpdateAimCrosshairState(hasTarget: false, 0f, isPressed, ballType);
			return;
		}
		float ratePercent = (forceZero ? 0f : GetSuccessRatePercent(infos));
		if (m_probabilityRootGo != null && !m_probabilityRootGo.activeSelf)
		{
			m_probabilityRootGo.SetActive(value: true);
		}
		UpdateProbabilityUI(ballType, ratePercent, hasRate: true, isAnnoyed);
		bool playSound = reason == RefreshReason.CatchInfoChange;
		UpdateAimCrosshairState(hasTarget: true, ratePercent, isPressed, ballType, playSound);
	}

	private void TweenNodeRate(ProbabilityNode node, float target)
	{
		if (node == null || node.txtRate == null)
		{
			return;
		}
		if (m_rateTweenNode == null)
		{
			LogRateTweenDiag(node, target, "first-show");
			m_rateTweenNode = node;
			m_rateTweenShown = target;
			node.txtRate.text = GetSuccessRateText(target);
			return;
		}
		m_rateTweenNode = node;
		float num = Mathf.Abs(target - m_rateTweenShown);
		if (num <= 0.005f)
		{
			m_rateTweenGeneration++;
			m_rateTweenRunning = false;
			m_rateTweenShown = target;
			node.txtRate.text = GetSuccessRateText(target);
			return;
		}
		m_rateTweenFrom = m_rateTweenShown;
		m_rateTweenTo = target;
		m_rateTweenElapsed = 0f;
		m_rateTweenDuration = Mathf.Clamp(num / 60f, 0.08f, 0.3f);
		if (num >= 1f)
		{
			LogRateTweenDiag(node, target, $"tween-start dist={num:F2} dur={m_rateTweenDuration:F2}s");
		}
		if (!m_rateTweenRunning)
		{
			m_rateTweenRunning = true;
			RateTweenLoop(++m_rateTweenGeneration).Forget();
		}
	}

	private void LogRateTweenDiag(ProbabilityNode node, float target, string tag)
	{
	}

	private async UniTaskVoid RateTweenLoop(int gen)
	{
		try
		{
			while (gen == m_rateTweenGeneration)
			{
				ProbabilityNode rateTweenNode = m_rateTweenNode;
				if (rateTweenNode == null || rateTweenNode.txtRate == null)
				{
					break;
				}
				m_rateTweenElapsed += Time.deltaTime;
				float num = ((m_rateTweenDuration > 0f) ? Mathf.Clamp01(m_rateTweenElapsed / m_rateTweenDuration) : 1f);
				m_rateTweenShown = Mathf.Lerp(m_rateTweenFrom, m_rateTweenTo, num);
				rateTweenNode.txtRate.text = GetSuccessRateText(m_rateTweenShown);
				if (num >= 1f)
				{
					break;
				}
				await UniTask.Yield();
			}
			if (gen == m_rateTweenGeneration && m_rateTweenNode?.txtRate != null)
			{
				m_rateTweenShown = m_rateTweenTo;
				m_rateTweenNode.txtRate.text = GetSuccessRateText(m_rateTweenShown);
			}
		}
		finally
		{
			if (gen == m_rateTweenGeneration)
			{
				m_rateTweenRunning = false;
			}
		}
	}

	private void StopRateTween()
	{
		m_rateTweenGeneration++;
		m_rateTweenRunning = false;
		m_rateTweenNode = null;
	}

	private void InitProbabilityNodes(GameObject root)
	{
		if (!(root == null))
		{
			m_probLow = CreateProbabilityNode(root.transform, "probability_low", "img_low");
			m_probMiddle = CreateProbabilityNode(root.transform, "probability_middle", "img_middle");
			m_probHigh = CreateProbabilityNode(root.transform, "probability_high", "img_high");
			m_probStarshine = CreateProbabilityNode(root.transform, "probability_starshine", "img_starshine");
			m_probShine = CreateProbabilityNode(root.transform, "probability_shine", "img_shine");
		}
	}

	private ProbabilityNode CreateProbabilityNode(Transform parent, string name, string imgBindName)
	{
		ProbabilityNode probabilityNode = new ProbabilityNode();
		Transform transform = parent.Find(name);
		if (transform != null)
		{
			probabilityNode.go = transform.gameObject;
			probabilityNode.txtRate = transform.GetComponentInChildren<TextMeshProUGUI>();
			if (transform.childCount > 0)
			{
				probabilityNode.animator = transform.GetChild(0).GetComponent<Animator>();
			}
		}
		probabilityNode.imgAnnoy = bind.GetComponent<LImage>(imgBindName);
		return probabilityNode;
	}

	private void UpdateProbabilityUI(int ballType, float ratePercent, bool hasRate, bool isAnnoyed)
	{
		bool active = false;
		bool active2 = false;
		bool active3 = false;
		bool active4 = false;
		bool active5 = false;
		if (hasRate)
		{
			switch (ballType)
			{
			case 10:
				active4 = true;
				break;
			case 11:
				active5 = true;
				break;
			default:
				if (ratePercent <= 40f)
				{
					active = true;
				}
				else if (ratePercent <= 60f)
				{
					active2 = true;
				}
				else
				{
					active3 = true;
				}
				break;
			}
		}
		SetProbabilityNodeActive(m_probLow, active, ratePercent, hasRate, isAnnoyed);
		SetProbabilityNodeActive(m_probMiddle, active2, ratePercent, hasRate, isAnnoyed);
		SetProbabilityNodeActive(m_probHigh, active3, ratePercent, hasRate, isAnnoyed);
		SetProbabilityNodeActive(m_probStarshine, active4, ratePercent, hasRate, isAnnoyed);
		SetProbabilityNodeActive(m_probShine, active5, ratePercent, hasRate, isAnnoyed);
	}

	private void SetProbabilityNodeActive(ProbabilityNode node, bool active, float ratePercent, bool hasRate, bool isAnnoyed)
	{
		if (node == null || node.go == null)
		{
			return;
		}
		if (node.timerId != 0)
		{
			TimerMgr.instance.Stop(node.timerId);
			node.timerId = 0;
		}
		if (active)
		{
			node.go.SetActive(value: true);
			if (node.animator != null)
			{
				node.animator.gameObject.SetActive(value: true);
				node.animator.SetBool("Show", value: true);
			}
			if ((node.txtRate != null) & hasRate)
			{
				TweenNodeRate(node, ratePercent);
			}
			if (node.imgAnnoy != null)
			{
				node.imgAnnoy.gameObject.SetActive(isAnnoyed);
			}
		}
		else
		{
			if (!node.go.activeSelf)
			{
				return;
			}
			if (node.animator != null)
			{
				node.animator.SetBool("Show", value: false);
				node.timerId = TimerMgr.instance.Once((float dt) =>
				{
					node.go.SetActive(value: false);
					node.timerId = 0;
				}, 0.166f);
			}
			else
			{
				node.go.SetActive(value: false);
			}
		}
	}

	private void CancelNodeTimer(ProbabilityNode node)
	{
		if (node != null && node.timerId != 0)
		{
			TimerMgr.instance.Stop(node.timerId);
			node.timerId = 0;
		}
	}

	private void UpdateAimCrosshairState(bool hasTarget, float ratePercent, bool isPressed, int ballType = 0, bool playSound = false)
	{
		SetAimRootActive(m_aimCommon, ballType != 10 && ballType != 11);
		SetAimRootActive(m_aimStarshine, ballType == 10);
		SetAimRootActive(m_aimShine, ballType == 11);
		bool aimMode = !AppConfigManager.IsPcPlatformForUI & isPressed;
		bool isLocked = hasTarget;
		UpdateAnimatorParams(m_animatorCommon, aimMode, isLocked, ratePercent);
		UpdateAnimatorParams(m_animatorStarshine, aimMode, isLocked, ratePercent);
		UpdateAnimatorParams(m_animatorShine, aimMode, isLocked, ratePercent);
		if (!hasTarget)
		{
			SetAimStates(m_aimCommon, normal: true, hold: false, def: false);
			SetAimStates(m_aimStarshine, normal: true, hold: false, def: false);
			SetAimStates(m_aimShine, normal: true, hold: false, def: false);
			return;
		}
		if (playSound)
		{
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.HasAimTargetSound);
		}
		switch (ballType)
		{
		case 10:
			if (isPressed)
			{
				SetAimStates(m_aimStarshine, normal: false, hold: true, def: false);
			}
			else
			{
				SetAimStates(m_aimStarshine, normal: false, hold: false, def: false, align: true);
			}
			return;
		case 11:
			if (isPressed)
			{
				SetAimStates(m_aimShine, normal: false, hold: true, def: false);
			}
			else
			{
				SetAimStates(m_aimShine, normal: false, hold: false, def: false, align: true);
			}
			return;
		}
		if (isPressed)
		{
			SetAimStates(m_aimCommon, normal: false, hold: true, def: false);
			return;
		}
		bool low = ratePercent <= 40f;
		bool mid = ratePercent > 40f && ratePercent <= 60f;
		bool high = ratePercent > 60f;
		SetAimStates(m_aimCommon, normal: false, hold: false, def: false, align: false, low, mid, high);
	}

	private void UpdateAnimatorParams(Animator animator, bool aimMode, bool isLocked, float ratePercent)
	{
		if (!(animator == null) && animator.gameObject.activeInHierarchy)
		{
			animator.SetBool("AimMode", aimMode);
			animator.SetBool("Lock", isLocked);
			if (animator == m_animatorCommon)
			{
				int num = 0;
				num = ((!(ratePercent <= 40f)) ? ((ratePercent <= 60f) ? 1 : 2) : 0);
				animator.SetInteger("ColorType", num);
			}
		}
	}

	private void SetAimRootActive(AimStateObjects aim, bool active)
	{
		if (aim.goRoot != null && aim.goRoot.activeSelf != active)
		{
			aim.goRoot.SetActive(active);
		}
	}

	private void SetAimStates(AimStateObjects aim, bool normal, bool hold, bool def, bool align = false, bool low = false, bool mid = false, bool high = false)
	{
		if (!(aim.goRoot == null))
		{
			SetGoActive(aim.stateNormal, normal);
			SetGoActive(aim.stateHold, hold);
			SetGoActive(aim.stateAlignDefault, def);
			SetGoActive(aim.stateAlign, align);
			SetGoActive(aim.stateAlignLow, low);
			SetGoActive(aim.stateAlignMiddle, mid);
			SetGoActive(aim.stateAlignHigh, high);
		}
	}

	private void SetGoActive(GameObject go, bool active)
	{
		if (go != null && go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}

	private float GetSuccessRatePercent(float[] infos)
	{
		if (infos == null || infos.Length == 0)
		{
			return 0f;
		}
		if (PetCatchManager.TryGetFixedCatchSuccessRate((AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance())?.CurrentBallType ?? 0, out var successRate))
		{
			return successRate;
		}
		return Mathf.Clamp(infos[0], 0f, 100f);
	}

	private string GetSuccessRateText(float ratePercent)
	{
		float num = Mathf.Clamp(ratePercent, 0f, 100f);
		if (num <= 0f)
		{
			return "0";
		}
		return PetCatchRateDisplayUtil.FormatRateText(num);
	}
}
