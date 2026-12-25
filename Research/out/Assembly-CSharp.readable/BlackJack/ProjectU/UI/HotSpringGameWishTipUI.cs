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

	public void Init(int p1, GameInstance p2)
	{
		m_charId = p1;
		m_gameInstance = p2;
		HotSpringActor hotSpringActor = m_gameInstance._0024iXc(p1);
		if (hotSpringActor == null || !hotSpringActor.m_currentWishData.HasValue)
		{
			Debug.LogError($"HotSpringGameWishTipUI Init error charId:{p1}");
			return;
		}
		SetWishIcon(hotSpringActor.m_currentWishData.Value.m_wishType, hotSpringActor.m_currentWishData.Value.m_teaType);
		if (hotSpringActor.m_state == HotSpringActor.State.HasWishCombo)
		{
			SwitchUIState(State.RequireWithProgressbar, p2: false);
			SetWishComboLeftProgress((float)hotSpringActor.m_canComboLeftTimeProgress);
		}
		else
		{
			SwitchUIState(State.Require, p2: false);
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

	public void SwitchUIState(State p1, bool p2)
	{
		switch (p1)
		{
		case State.NormalGet:
			m_mainUIState.SetToUIStateExtra("NormalGet", p2);
			break;
		case State.Perfect:
			m_mainUIState.SetToUIStateExtra("Perfect", p2);
			break;
		case State.NotSatisfied:
			m_mainUIState.SetToUIStateExtra("NotSatisfied", p2);
			break;
		case State.Require:
			m_mainUIState.SetToUIStateExtra("Require", p2);
			break;
		case State.RequireWithProgressbar:
			m_mainUIState.SetToUIStateExtra("RequireWithProgressbar", p2);
			break;
		}
	}

	public void SetScoreValue(int p1)
	{
		m_scoreNumText1.text = $"+{p1.ToString()}";
		m_scoreNumText2.text = $"+{p1.ToString()}";
	}

	public void SetWishIcon(HotSpringGameWishType p1, TeaCup.TeaType? p2)
	{
		string p3 = null;
		switch (p1)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Tea:
			switch (p2)
			{
			case TeaCup.TeaType.Lemon:
				p3 = ConfigableConstId.ConfigableConstId_HotSpringLemonTealWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Green:
				p3 = ConfigableConstId.ConfigableConstId_HotSpringGreenTeaWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Flower:
				p3 = ConfigableConstId.ConfigableConstId_HotSpringFlowerTeaWishTipIconPath.GetString();
				break;
			case TeaCup.TeaType.Oolong:
				p3 = ConfigableConstId.ConfigableConstId_HotSpringOolongTeaWishTipIconPath.GetString();
				break;
			}
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
			p3 = ConfigableConstId.ConfigableConstId_HotSpringTowelWishTipIconPath.GetString();
			break;
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
			p3 = ConfigableConstId.ConfigableConstId_HotSpringZaoDouWishTipIconPath.GetString();
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
			p3 = ConfigableConstId.ConfigableConstId_HotSpringFlowerWishTipIconPath.GetString();
			break;
		}
		m_wishImage1.sprite = AssetUtility.GetSprite(p3);
		m_wishImage2.sprite = AssetUtility.GetSprite(p3);
	}

	public void SetWishComboLeftProgress(float p1)
	{
		m_wishComboProgressImage.fillAmount = p1;
	}

	public void HandleAngry()
	{
		StopAllCoroutines();
		StartCoroutine(HandleAngryCoroutine());
	}

	public void HandleWishComplete(bool p1, int p2, GameObjectPool<HotSpringGameWishTipUI> p3)
	{
		StopAllCoroutines();
		StartCoroutine(HandleWishCompleteCoroutine(p1, p2, p3));
	}

	private IEnumerator HandleAngryCoroutine()
	{
		SwitchUIState(State.NotSatisfied, p2: false);
		yield return new WaitForSeconds(2f);
		Init(m_charId, m_gameInstance);
	}

	private IEnumerator HandleWishCompleteCoroutine(bool p1, int p2, GameObjectPool<HotSpringGameWishTipUI> p3)
	{
		m_isWaitForRelease = true;
		if (p1)
		{
			SetScoreValue(p2);
			SwitchUIState(State.Perfect, p2: false);
		}
		else
		{
			SetScoreValue(p2);
			SwitchUIState(State.NormalGet, p2: false);
		}
		yield return new WaitForSeconds(2f);
		Release();
		p3.DeactiveGoByComp(this);
	}
}
