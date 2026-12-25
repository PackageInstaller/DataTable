using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiUICtrlBattleRoleUICtrl : UIControllerBase
{
	private const string StateNormal = "Normal";

	private const string StateEmpty = "Empty";

	private const string StateCover = "Cover";

	private const string StateWin = "Win";

	private const string StateLose = "Lose";

	private int m_index;

	private Action<int> m_onClick;

	private RectTransform m_spineRect;

	private Transform m_originalParent;

	private Vector2 m_originalAnchorMin;

	private Vector2 m_originalAnchorMax;

	private Vector2 m_originalPivot;

	private Vector2 m_originalPosition;

	private Vector2 m_originalSizeDelta;

	private Vector3 m_originalScale;

	private Quaternion m_originalRotation;

	private TaiWuXiShuaiCricketInfo m_cricketInfo;

	private TaiWuXiShuaiCricketSpine m_spine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button;

	[AutoBind("./NameGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameGroup;

	[AutoBind("./NameGroup/Group/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityState;

	[AutoBind("./NameGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_spineParent;

	[AutoBind("./WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_resultState;

	public bool IsSelf { get; private set; }

	public bool IsActiveFighter { get; private set; }

	public TaiWuXiShuaiBattleCricketSnapshot Snapshot { get; private set; }

	public TaiWuXiShuaiCricketSpine Spine => m_spine;

	public RectTransform SpineRect => m_spineRect;

	public Vector3 BattleScale { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EnsureSpine();
		m_button.onClick.AddListener(OnClick);
	}

	public void Initialize(bool p1, int p2, Action<int> p3)
	{
		IsSelf = p1;
		m_index = p2;
		m_onClick = p3;
	}

	public void ShowPrepare(TaiWuXiShuaiCricketInfo p1, bool p2)
	{
		EnsureSpine();
		Snapshot = null;
		IsActiveFighter = false;
		m_cricketInfo = p1;
		SetInteractable(IsSelf);
		CommonUIStateController state = m_state;
		string p3;
		if (p2)
		{
			p3 = "Normal";
		}
		else
		{
			p3 = (IsSelf ? "Empty" : "Cover");
		}
		state.SetToUIStateExtra(p3);
		m_resultState.SetActiveSafely(p2: false);
		m_nameGroup.SetActiveSafely(p2);
		m_spine.SetActiveSafely(p2);
		if (p2)
		{
			m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(p1);
			m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(p1.Grade));
			m_spine.SetAlpha(1f);
			m_spine.SetData(p1);
			m_spine.PlayIdle();
		}
	}

	public void ShowReplay(TaiWuXiShuaiBattleCricketSnapshot p1, bool p2)
	{
		EnsureSpine();
		Snapshot = p1;
		IsActiveFighter = false;
		SetInteractable(p1: false);
		m_resultState.SetActiveSafely(p2: false);
		if (p1 == null)
		{
			m_state.SetToUIStateExtra(IsSelf ? "Empty" : "Cover");
			m_nameGroup.SetActiveSafely(p2: false);
			m_spine.SetActiveSafely(p2: false);
			return;
		}
		m_state.SetToUIStateExtra("Normal");
		m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(p1);
		m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(p1.Grade));
		m_nameGroup.SetActiveSafely(!p2);
		m_spine.SetActiveSafely(!p2);
		m_spine.SetAlpha(1f);
		m_spine.SetData(p1);
		m_spine.PlayIdle();
	}

	public void MoveToBattle(Transform p1, Vector2 p2, float p3)
	{
		EnsureSpine();
		if (!(m_spineRect == null))
		{
			m_nameGroup.SetActiveSafely(p2: false);
			m_spine.SetActiveSafely(p2: true);
			m_spineRect.SetParent(p1, worldPositionStays: true);
			m_spineRect.anchorMin = new Vector2(0.5f, 0.5f);
			m_spineRect.anchorMax = new Vector2(0.5f, 0.5f);
			m_spineRect.pivot = new Vector2(0.5f, 0.5f);
			m_spineRect.anchoredPosition = p2;
			m_spineRect.localRotation = Quaternion.Euler(0f, 0f, p3);
			BattleScale = m_spineRect.localScale;
			m_spine.SetAlpha(1f);
			IsActiveFighter = true;
		}
	}

	public void Restore()
	{
		if (IsActiveFighter)
		{
			m_spineRect.SetParent(m_originalParent, worldPositionStays: false);
			m_spineRect.anchorMin = m_originalAnchorMin;
			m_spineRect.anchorMax = m_originalAnchorMax;
			m_spineRect.pivot = m_originalPivot;
			m_spineRect.anchoredPosition = m_originalPosition;
			m_spineRect.sizeDelta = m_originalSizeDelta;
			m_spineRect.localScale = m_originalScale;
			m_spineRect.localRotation = m_originalRotation;
			m_spine.SetAlpha(1f);
			m_spine.PlayIdle();
			m_spine.SetActiveSafely(p2: true);
			m_nameGroup.SetActiveSafely(p2: true);
			IsActiveFighter = false;
		}
	}

	public void SetResult(bool p1)
	{
		m_resultState.SetActiveSafely(p2: true);
		m_resultState.SetToUIStateExtra(p1 ? "Win" : "Lose", p2: true);
	}

	public void SetInteractable(bool p1)
	{
		m_button.interactable = p1;
	}

	public void SetAnimationSpeed(float p1)
	{
		m_spine.SetAnimationSpeed(p1);
	}

	public override void Clear()
	{
		m_button.onClick.RemoveListener(OnClick);
		m_onClick = null;
		DeSpawnSpine();
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		if (!(m_spine == null))
		{
			TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, m_spine.transform);
			m_spine = null;
			m_spineRect = null;
			m_originalParent = null;
			IsActiveFighter = false;
		}
	}

	private void EnsureSpine()
	{
		if (m_spine == null)
		{
			m_spine = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(m_spineParent);
		}
		if (!(m_spine == null) && !(m_spineRect != null))
		{
			m_spineRect = m_spine.transform as RectTransform;
			if (!(m_spineRect == null))
			{
				m_originalParent = m_spineRect.parent;
				m_originalAnchorMin = m_spineRect.anchorMin;
				m_originalAnchorMax = m_spineRect.anchorMax;
				m_originalPivot = m_spineRect.pivot;
				m_originalPosition = m_spineRect.anchoredPosition;
				m_originalSizeDelta = m_spineRect.sizeDelta;
				m_originalScale = m_spineRect.localScale;
				m_originalRotation = m_spineRect.localRotation;
			}
		}
	}

	private void OnClick()
	{
		if (!IsSelf && m_spine.gameObject.activeSelf)
		{
			if (m_spine.gameObject.activeSelf)
			{
				TaiWuXiShuaiDescUITask.StartUITask(m_cricketInfo, gameObject);
			}
		}
		else
		{
			m_onClick?.Invoke(m_index);
		}
	}
}
