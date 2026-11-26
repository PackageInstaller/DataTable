using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BreakBarComponent3D : CommonBarComponent3D
{
	private enum PetBreakLinkStatus
	{
		None,
		Disable,
		Init,
		Ready
	}

	protected enum AnimationType
	{
		None,
		Add,
		Reduce
	}

	public Animation breakLinkAnim;

	public RectTransform preBreakIcon;

	public RectTransform breakNode;

	public Animation breakValueChangeAnimation;

	public string anim_battle_hud_breakbar_hurt = "anim_battle_hud_breakbar_hurt";

	public string anim_battle_hud_breakbar_hurt_reset = "anim_battle_hud_breakbar_hurt_reset";

	public string anim_battle_hud_break_limit_can = "anim_battle_hud_break_limit_can";

	public string anim_battle_hud_break_limit_cannot = "anim_battle_hud_break_limit_cannot";

	public LImage breakFilImage;

	public LText breakText;

	public LText breakTextBg;

	public Animation breakTextAnimation;

	public Animation breakIconAnimation;

	public RectTransform kinsAtkIconTemplate;

	private const string dmgUpFormat = "x{0}%";

	private const string BREAK_ICON_CHILD_NAME = "Line";

	private const string BREAK_VX_CHILD_NAME = "pre_HUDpetlinkpar_large";

	private const string KINS_ATK_ICON_CHILD_NAME = "LineKinsAtk";

	private const string KINS_ATK_VX_CHILD_NAME = "pre_HUDpetlinkpar_small";

	private int m_HideBreakTimerId;

	private int m_HideBreakIconTimerId;

	private bool m_useBreakBar;

	private float m_breakDmgUp;

	private int m_breakPointConfig;

	private List<int> m_kinsAtkPointConfigs = new List<int>();

	private List<RectTransform> m_kinsAtkIcons = new List<RectTransform>();

	private List<PetBreakLinkStatus> m_kinsAtkLinkStatuses = new List<PetBreakLinkStatus>();

	private PetBreakLinkStatus m_breakPointLinkStatus;

	private GameObject m_breakIconObj;

	private GameObject m_breakVxObj;

	private List<GameObject> m_kinsAtkIconObjs = new List<GameObject>();

	private List<GameObject> m_kinsAtkVxObjs = new List<GameObject>();

	private EWeakBreakState m_state;

	protected AnimationType m_animationType;

	protected float m_currentHealth = -1f;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		m_breakPointLinkStatus = PetBreakLinkStatus.None;
		m_useBreakBar = IsNeedBreak();
		gameObject.SetActive(m_useBreakBar);
		breakValueChangeAnimation.Play(anim_battle_hud_breakbar_hurt_reset);
		AliveData aliveData = m_aliveEntity.entity.data as AliveData;
		RefreshBreakText(aliveData.aliveProperty.breakDmgUp, force: true);
		breakTextAnimation.gameObject.SetActive(aliveData != null && aliveData.controlProperty?.GetWeakState() == EWeakBreakState.WeakBreaking);
		if ((bool)breakIconAnimation)
		{
			breakIconAnimation.gameObject.SetActive(aliveData != null && aliveData.controlProperty?.GetWeakState() == EWeakBreakState.WeakBreaking);
		}
		m_state = aliveData.controlProperty.GetWeakState();
		m_currentHealth = 1f;
		InitBreakTriggerPoints(aliveData);
		MonoUpdate();
	}

	private void RefreshBreakText(float breakDmgUp, bool force = false)
	{
		if (force || !m_breakDmgUp.Equals(breakDmgUp))
		{
			m_breakDmgUp = breakDmgUp;
			string text = $"x{breakDmgUp * 100f + 100f}%";
			breakText.text = text;
			breakTextBg.text = text;
		}
	}

	protected void PlayChangeAnimation(AnimationType animType = AnimationType.None)
	{
		switch (animType)
		{
		case AnimationType.None:
			HurtAnimReset();
			break;
		case AnimationType.Add:
			HurtAnimReset();
			break;
		case AnimationType.Reduce:
			HurtAnimPlay();
			break;
		}
	}

	protected void HurtAnimReset()
	{
		breakValueChangeAnimation.Stop();
		breakValueChangeAnimation.Play(anim_battle_hud_breakbar_hurt_reset);
	}

	protected void HurtAnimPlay()
	{
		breakValueChangeAnimation.Stop();
		breakValueChangeAnimation.Play(anim_battle_hud_breakbar_hurt);
	}

	public override void Release()
	{
		TimerMgr.instance.Stop(m_HideBreakTimerId);
		TimerMgr.instance.Stop(m_HideBreakIconTimerId);
		m_HideBreakTimerId = 0;
		m_HideBreakIconTimerId = 0;
		m_breakPointLinkStatus = PetBreakLinkStatus.None;
		ClearKinsAtkIcons();
		base.Release();
	}

	private void OnEnterBreak(BaseTriggerParams obj)
	{
		breakTextAnimation.gameObject.SetActive(value: true);
		breakTextAnimation.Play("anim_damagemult_show");
		if ((bool)breakIconAnimation)
		{
			breakIconAnimation.gameObject.SetActive(value: true);
			breakIconAnimation.Play("anim_battle_bossBreak_icon_show");
		}
	}

	private void OnExitBreak(BaseTriggerParams obj)
	{
		breakTextAnimation.Play("anim_damagemult_hide");
		TimerMgr.instance.Stop(m_HideBreakTimerId);
		m_HideBreakTimerId = TimerMgr.instance.Once((float time) =>
		{
			breakTextAnimation.gameObject.SetActive(value: false);
		}, 0.2f);
		if (breakIconAnimation != null)
		{
			breakIconAnimation.Play("anim_battle_bossBreak_icon_hide");
			TimerMgr.instance.Stop(m_HideBreakIconTimerId);
			m_HideBreakIconTimerId = TimerMgr.instance.Once((float time) =>
			{
				breakIconAnimation.gameObject.SetActive(value: false);
			}, 0.35f);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected void OnValueChange(float targetValue)
	{
		if (!Mathf.Approximately(targetValue, m_currentHealth))
		{
			m_animationType = AnimationType.None;
			if (targetValue > m_currentHealth)
			{
				m_animationType = AnimationType.Add;
			}
			else if (targetValue < m_currentHealth)
			{
				m_animationType = AnimationType.Reduce;
			}
			m_currentHealth = Mathf.Clamp01(targetValue);
			PlayChangeAnimation(m_animationType);
		}
	}

	public override void MonoUpdate()
	{
		if (!m_useBreakBar)
		{
			return;
		}
		AliveEntity aliveEntity = m_aliveEntity.entity as AliveEntity;
		RefreshBreakText(aliveEntity.data.aliveProperty.breakDmgUp);
		EWeakBreakState weakState = aliveEntity.data.controlProperty.GetWeakState();
		if (m_state != weakState)
		{
			switch (weakState)
			{
			case EWeakBreakState.WeakBreaking:
				OnEnterBreak(null);
				break;
			case EWeakBreakState.WeakBreakEnding:
				if (m_state == EWeakBreakState.WeakBreaking)
				{
					OnExitBreak(null);
				}
				break;
			case EWeakBreakState.None:
				if (m_state == EWeakBreakState.WeakBreaking)
				{
					breakTextAnimation.gameObject.SetActive(value: false);
					if ((bool)breakIconAnimation)
					{
						breakIconAnimation.gameObject.SetActive(value: false);
					}
				}
				break;
			}
			m_state = weakState;
		}
		float weaknessPointMax = aliveEntity.data.aliveProperty.weaknessPointMax;
		float num = aliveEntity.data.aliveProperty.weaknessPoint / weaknessPointMax;
		if (num >= 1f)
		{
			breakFilImage.fillAmount = 1f;
		}
		else
		{
			breakFilImage.fillAmount = num * 0.95f + 0.035f;
		}
		Vector2 vector = Vector2.one * 0.5f;
		vector.x = breakFilImage.fillAmount;
		breakNode.anchorMax = vector;
		breakNode.anchorMin = vector;
		breakNode.anchoredPosition = Vector2.zero;
		OnValueChange(num);
		ControlProperty controlProperty = aliveEntity.data.controlProperty;
		RefreshBreakTriggerPoints(num, controlProperty.inWeakState);
	}

	private void InitBreakTriggerPoints(AliveData aliveData)
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(aliveData.configId);
		if (data == null)
		{
			return;
		}
		m_breakPointConfig = data.breakPoint;
		m_kinsAtkPointConfigs.Clear();
		List<int> kinsAtkPoint = data.kinsAtkPoint;
		if (kinsAtkPoint != null)
		{
			foreach (int item in kinsAtkPoint)
			{
				if (item > m_breakPointConfig)
				{
					m_kinsAtkPointConfigs.Add(item);
				}
			}
		}
		m_kinsAtkPointConfigs.Sort((int a, int b) => b.CompareTo(a));
		ClearKinsAtkIcons();
		m_kinsAtkLinkStatuses.Clear();
		if (kinsAtkIconTemplate != null)
		{
			for (int num = 0; num < m_kinsAtkPointConfigs.Count; num++)
			{
				RectTransform rectTransform = Object.Instantiate(kinsAtkIconTemplate, kinsAtkIconTemplate.parent);
				rectTransform.gameObject.SetActive(value: false);
				m_kinsAtkIcons.Add(rectTransform);
				m_kinsAtkLinkStatuses.Add(PetBreakLinkStatus.None);
				m_kinsAtkIconObjs.Add(rectTransform.Find("LineKinsAtk")?.gameObject);
				m_kinsAtkVxObjs.Add(rectTransform.Find("pre_HUDpetlinkpar_small")?.gameObject);
			}
		}
		if (m_breakPointConfig > 0)
		{
			Vector2 vector = Vector2.one * 0.5f;
			float num2 = (float)m_breakPointConfig / 10000f;
			if (num2 >= 1f)
			{
				vector.x = 1f;
			}
			else
			{
				vector.x = num2 * 0.95f + 0.035f;
			}
			preBreakIcon.anchorMin = vector;
			preBreakIcon.anchorMax = vector;
			preBreakIcon.anchoredPosition = Vector2.zero;
		}
		m_breakIconObj = preBreakIcon.Find("Line")?.gameObject;
		m_breakVxObj = preBreakIcon.Find("pre_HUDpetlinkpar_large")?.gameObject;
	}

	private void ClearKinsAtkIcons()
	{
		for (int i = 0; i < m_kinsAtkIcons.Count; i++)
		{
			if (m_kinsAtkIcons.get_Item(i) != null)
			{
				Object.Destroy(m_kinsAtkIcons.get_Item(i).gameObject);
			}
		}
		m_kinsAtkIcons.Clear();
		m_kinsAtkIconObjs.Clear();
		m_kinsAtkVxObjs.Clear();
	}

	private void RefreshBreakTriggerPoints(float weakRatio, bool inWeakState)
	{
		if (m_breakPointConfig <= 0 && m_kinsAtkPointConfigs.Count == 0)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
			return;
		}
		if (inWeakState)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
			SetAllKinsAtkIconStatus(PetBreakLinkStatus.Disable);
			return;
		}
		MonsterData monsterData = (m_aliveEntity.entity as AliveEntity)?.data as MonsterData;
		bool flag = monsterData?.IsWeaknessPointBreak ?? false;
		int num = -1;
		float num2 = 0f;
		if (monsterData != null && monsterData.WeaknessPointIdx >= 0 && monsterData.WeaknessIdxCoolDownTime > 0f)
		{
			TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(monsterData.configId);
			List<int> list = ((data.id > 0) ? data.kinsAtkPoint : null);
			if (list != null && monsterData.WeaknessPointIdx < list.Count)
			{
				List<int> list2 = new List<int>(list);
				list2.Sort((int a, int b) => b.CompareTo(a));
				int item = list2.get_Item(monsterData.WeaknessPointIdx);
				num = m_kinsAtkPointConfigs.IndexOf(item);
			}
			num2 = monsterData.WeaknessIdxCoolDownTime;
		}
		if ((m_breakPointConfig > 0) & flag)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Ready);
			SetAllKinsAtkIconStatus(PetBreakLinkStatus.Disable);
			return;
		}
		if (m_breakPointConfig > 0)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Init);
		}
		else
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
		}
		for (int num3 = 0; num3 < m_kinsAtkPointConfigs.Count; num3++)
		{
			float num4 = (float)m_kinsAtkPointConfigs.get_Item(num3) / 10000f;
			if (num3 == num && num2 > 0f)
			{
				ChangeKinsAtkIconStatus(num3, PetBreakLinkStatus.Ready);
			}
			else if (weakRatio >= num4)
			{
				ChangeKinsAtkIconStatus(num3, PetBreakLinkStatus.Init);
			}
			else
			{
				ChangeKinsAtkIconStatus(num3, PetBreakLinkStatus.Disable);
			}
		}
	}

	private void ChangeBreakPointStatus(PetBreakLinkStatus status)
	{
		if (m_breakPointLinkStatus == status)
		{
			return;
		}
		switch (status)
		{
		case PetBreakLinkStatus.Disable:
			preBreakIcon.gameObject.SetActive(value: false);
			if (m_breakIconObj != null)
			{
				m_breakIconObj.SetActive(value: false);
			}
			if (m_breakVxObj != null)
			{
				m_breakVxObj.SetActive(value: false);
			}
			breakLinkAnim.Play(anim_battle_hud_break_limit_cannot);
			break;
		case PetBreakLinkStatus.Init:
			preBreakIcon.gameObject.SetActive(value: true);
			if (m_breakIconObj != null)
			{
				m_breakIconObj.SetActive(value: true);
			}
			if (m_breakVxObj != null)
			{
				m_breakVxObj.SetActive(value: false);
			}
			breakLinkAnim.Play(anim_battle_hud_break_limit_cannot);
			break;
		case PetBreakLinkStatus.Ready:
			preBreakIcon.gameObject.SetActive(value: true);
			if (m_breakIconObj != null)
			{
				m_breakIconObj.SetActive(value: false);
			}
			if (m_breakVxObj != null)
			{
				m_breakVxObj.SetActive(value: true);
			}
			breakLinkAnim.Play(anim_battle_hud_break_limit_can);
			break;
		}
		m_breakPointLinkStatus = status;
	}

	private void ChangeKinsAtkIconStatus(int index, PetBreakLinkStatus status)
	{
		if (index < 0 || index >= m_kinsAtkIcons.Count || m_kinsAtkLinkStatuses.get_Item(index) == status)
		{
			return;
		}
		RectTransform rectTransform = m_kinsAtkIcons.get_Item(index);
		float num = (float)m_kinsAtkPointConfigs.get_Item(index) / 10000f;
		Vector2 vector = Vector2.one * 0.5f;
		if (num >= 1f)
		{
			vector.x = 1f;
		}
		else
		{
			vector.x = num * 0.95f + 0.035f;
		}
		rectTransform.anchorMin = vector;
		rectTransform.anchorMax = vector;
		rectTransform.anchoredPosition = Vector2.zero;
		switch (status)
		{
		case PetBreakLinkStatus.Disable:
			rectTransform.gameObject.SetActive(value: false);
			if (index < m_kinsAtkIconObjs.Count && m_kinsAtkIconObjs.get_Item(index) != null)
			{
				m_kinsAtkIconObjs.get_Item(index).SetActive(value: false);
			}
			if (index < m_kinsAtkVxObjs.Count && m_kinsAtkVxObjs.get_Item(index) != null)
			{
				m_kinsAtkVxObjs.get_Item(index).SetActive(value: false);
			}
			break;
		case PetBreakLinkStatus.Init:
			rectTransform.gameObject.SetActive(value: true);
			if (index < m_kinsAtkIconObjs.Count && m_kinsAtkIconObjs.get_Item(index) != null)
			{
				m_kinsAtkIconObjs.get_Item(index).SetActive(value: true);
			}
			if (index < m_kinsAtkVxObjs.Count && m_kinsAtkVxObjs.get_Item(index) != null)
			{
				m_kinsAtkVxObjs.get_Item(index).SetActive(value: false);
			}
			break;
		case PetBreakLinkStatus.Ready:
			rectTransform.gameObject.SetActive(value: true);
			if (index < m_kinsAtkIconObjs.Count && m_kinsAtkIconObjs.get_Item(index) != null)
			{
				m_kinsAtkIconObjs.get_Item(index).SetActive(value: false);
			}
			if (index < m_kinsAtkVxObjs.Count && m_kinsAtkVxObjs.get_Item(index) != null)
			{
				m_kinsAtkVxObjs.get_Item(index).SetActive(value: true);
			}
			break;
		}
		m_kinsAtkLinkStatuses.set_Item(index, status);
	}

	private void SetAllKinsAtkIconStatus(PetBreakLinkStatus status)
	{
		for (int i = 0; i < m_kinsAtkIcons.Count; i++)
		{
			ChangeKinsAtkIconStatus(i, status);
		}
	}
}
