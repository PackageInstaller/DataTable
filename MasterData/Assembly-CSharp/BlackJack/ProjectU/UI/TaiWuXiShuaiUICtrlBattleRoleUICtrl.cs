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

	public void Initialize(bool _1, int _1, Action<int> _1)
	{
		IsSelf = _1;
		m_index = _1;
		m_onClick = _1;
	}

	public void ShowPrepare(TaiWuXiShuaiCricketInfo _1, bool _1)
	{
		EnsureSpine();
		Snapshot = null;
		IsActiveFighter = false;
		m_cricketInfo = _1;
		SetInteractable(IsSelf);
		CommonUIStateController state = m_state;
		string text;
		if (_1)
		{
			text = "Normal";
		}
		else
		{
			text = (IsSelf ? "Empty" : "Cover");
		}
		state.SetToUIStateExtra(text);
		m_resultState.SetActiveSafely(_1: false);
		m_nameGroup.SetActiveSafely(_1);
		m_spine.SetActiveSafely(_1);
		if (_1)
		{
			m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(_1);
			m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade));
			m_spine.SetAlpha(1f);
			m_spine.SetData(_1);
			m_spine.PlayIdle();
		}
	}

	public void ShowReplay(TaiWuXiShuaiBattleCricketSnapshot _1, bool _1)
	{
		EnsureSpine();
		Snapshot = _1;
		IsActiveFighter = false;
		SetInteractable(_1: false);
		m_resultState.SetActiveSafely(_1: false);
		if (_1 == null)
		{
			m_state.SetToUIStateExtra(IsSelf ? "Empty" : "Cover");
			m_nameGroup.SetActiveSafely(_1: false);
			m_spine.SetActiveSafely(_1: false);
			return;
		}
		m_state.SetToUIStateExtra("Normal");
		m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(_1);
		m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade));
		m_nameGroup.SetActiveSafely(!_1);
		m_spine.SetActiveSafely(!_1);
		m_spine.SetAlpha(1f);
		m_spine.SetData(_1);
		m_spine.PlayIdle();
	}

	public void MoveToBattle(Transform _1, Vector2 _1, float _1)
	{
		EnsureSpine();
		if (!(m_spineRect == null))
		{
			m_nameGroup.SetActiveSafely(_1: false);
			m_spine.SetActiveSafely(_1: true);
			m_spineRect.SetParent(_1, worldPositionStays: true);
			m_spineRect.anchorMin = new Vector2(0.5f, 0.5f);
			m_spineRect.anchorMax = new Vector2(0.5f, 0.5f);
			m_spineRect.pivot = new Vector2(0.5f, 0.5f);
			m_spineRect.anchoredPosition = _1;
			m_spineRect.localRotation = Quaternion.Euler(0f, 0f, _1);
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
			m_spine.SetActiveSafely(_1: true);
			m_nameGroup.SetActiveSafely(_1: true);
			IsActiveFighter = false;
		}
	}

	public void SetResult(bool _1)
	{
		m_resultState.SetActiveSafely(_1: true);
		m_resultState.SetToUIStateExtra(_1 ? "Win" : "Lose", true);
	}

	public void SetInteractable(bool _1)
	{
		m_button.interactable = _1;
	}

	public void SetAnimationSpeed(float _1)
	{
		m_spine.SetAnimationSpeed(_1);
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
