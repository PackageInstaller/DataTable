using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameWishTipUI : UIControllerBase
{
	public enum State
	{
		NormalGet,
		Perfect,
		NotSatisfied,
		Require,
		RequireWithProgressbar
	}

	public int m_charId;

	public GameInstance m_gameInstance;

	public bool m_isWaitForRelease;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./NormalGet/PointGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreNumText1;

	[AutoBind("./Perfect/PointGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreNumText2;

	[AutoBind("./Require/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_wishImage1;

	[AutoBind("./RequireWithProgressbar/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_wishImage2;

	[AutoBind("./RequireWithProgressbar/ProgressBar/FillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_wishComboProgressImage;

	public void Release()
	{
		m_charId = -1;
		m_gameInstance = null;
		m_isWaitForRelease = false;
		StopAllCoroutines();
	}

	public void Init(int _1, GameInstance _1)
	{
		m_charId = _1;
		m_gameInstance = _1;
		HotSpringActor hotSpringActor = m_gameInstance._0024nWc(_1);
		if (hotSpringActor == null || !hotSpringActor.m_currentWishData.HasValue)
		{
			Debug.LogError($"HotSpringGameWishTipUI Init error charId:{_1}");
			return;
		}
		SetWishIcon(hotSpringActor.m_currentWishData.Value.m_wishType, hotSpringActor.m_currentWishData.Value.m_teaType);
		if (hotSpringActor.m_state == HotSpringActor.State.HasWishCombo)
		{
			SwitchUIState(State.RequireWithProgressbar, _1: false);
			SetWishComboLeftProgress((float)hotSpringActor.m_canComboLeftTimeProgress);
		}
		else
		{
			SwitchUIState(State.Require, _1: false);
		}
	}

	public void Tick()
	{
		HotSpringActor value;
		if (m_gameInstance == null)
		{
			Debug.LogError("gameInstance is null");
		}
		else if (!m_gameInstance.m_gameContext.m_actorDict.TryGetValue(m_charId, out value))
		{
			Debug.LogError("actor is null");
		}
		else if (value.m_state == HotSpringActor.State.HasWishCombo)
		{
			float wishComboLeftProgress = (float)value.m_canComboLeftTimeProgress;
			SetWishComboLeftProgress(wishComboLeftProgress);
		}
	}

	public void SwitchUIState(State _1, bool _1)
	{
		switch (_1)
		{
		case State.NormalGet:
			m_mainUIState.SetToUIStateExtra("NormalGet", _1);
			break;
		case State.Perfect:
			m_mainUIState.SetToUIStateExtra("Perfect", _1);
			break;
		case State.NotSatisfied:
			m_mainUIState.SetToUIStateExtra("NotSatisfied", _1);
			break;
		case State.Require:
			m_mainUIState.SetToUIStateExtra("Require", _1);
			break;
		case State.RequireWithProgressbar:
			m_mainUIState.SetToUIStateExtra("RequireWithProgressbar", _1);
			break;
		}
	}

	public void SetScoreValue(int _1)
	{
		m_scoreNumText1.text = $"+{_1.ToString()}";
		m_scoreNumText2.text = $"+{_1.ToString()}";
	}

	public void SetWishIcon(HotSpringGameWishType _1, TeaCup.TeaType? _1)
	{
		string text = null;
		switch (_1)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Tea:
			switch (_1)
			{
			case TeaCup.TeaType.Lemon:
				text = ConfigableConstId.ConfigableConstId_HotSpringLemonTealWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Green:
				text = ConfigableConstId.ConfigableConstId_HotSpringGreenTeaWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Flower:
				text = ConfigableConstId.ConfigableConstId_HotSpringFlowerTeaWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Oolong:
				text = ConfigableConstId.ConfigableConstId_HotSpringOolongTeaWishTipIconPath.GetString();
				break;
			}
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
			text = ConfigableConstId.ConfigableConstId_HotSpringTowelWishTipIconPath.GetString();
			break;
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
			text = ConfigableConstId.ConfigableConstId_HotSpringZaoDouWishTipIconPath.GetString();
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
			text = ConfigableConstId.ConfigableConstId_HotSpringFlowerWishTipIconPath.GetString();
			break;
		}
		m_wishImage1.sprite = AssetUtility.GetSprite(text);
		m_wishImage2.sprite = AssetUtility.GetSprite(text);
	}

	public void SetWishComboLeftProgress(float _1)
	{
		m_wishComboProgressImage.fillAmount = _1;
	}

	public void HandleAngry()
	{
		StopAllCoroutines();
		StartCoroutine(HandleAngryCoroutine());
	}

	public void HandleWishComplete(bool _1, int _1, GameObjectPool<HotSpringGameWishTipUI> _1)
	{
		StopAllCoroutines();
		StartCoroutine(HandleWishCompleteCoroutine(_1, _1, _1));
	}

	private IEnumerator HandleAngryCoroutine()
	{
		SwitchUIState(State.NotSatisfied, _1: false);
		yield return new WaitForSeconds(2f);
		Init(m_charId, m_gameInstance);
	}

	private IEnumerator HandleWishCompleteCoroutine(bool _1, int _1, GameObjectPool<HotSpringGameWishTipUI> _1)
	{
		m_isWaitForRelease = true;
		if (_1)
		{
			SetScoreValue(_1);
			SwitchUIState(State.Perfect, _1: false);
		}
		else
		{
			SetScoreValue(_1);
			SwitchUIState(State.NormalGet, _1: false);
		}
		yield return new WaitForSeconds(2f);
		Release();
		_1.DeactiveGoByComp(this);
	}
}
