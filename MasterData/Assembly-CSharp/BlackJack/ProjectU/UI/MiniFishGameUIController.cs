using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameUIController : UIControllerBase
{
	private enum E_Spine_State
	{
		Idle,
		Touch,
		Fish
	}

	private ConfigDataFishInfo m_fishInfo;

	private int m_showLeftTime;

	public FishGameBlockActor m_blockActor;

	public FishGameFishActor m_fishActor;

	public FishGameProgressBar m_progressBar;

	private E_Spine_State m_eSpineState;

	public SpineActor m_spineFishActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./DetailPanel/Flash", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_flash;

	[AutoBind("./DetailPanel/Btn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./DetailPanel/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./DetailPanel/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_textNumCtrl;

	[AutoBind("./DetailPanel/LeftGroup/MoveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_handle;

	[AutoBind("./DetailPanel/LeftGroup/FishGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fishGroup;

	[AutoBind("./DetailPanel/RightSlider", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightSlider;

	[AutoBind("./DetailPanel/RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_remindGroup;

	[AutoBind("./DetailPanel/RemindGroup/SuccessGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_successGroup;

	[AutoBind("./DetailPanel/RemindGroup/SuccessGroup/LeftGroup/BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bG;

	[AutoBind("./DetailPanel/RemindGroup/SuccessGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./DetailPanel/RemindGroup/FailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_failGroup;

	[AutoBind("./DetailPanel/RemindGroup/SuccessGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DetailPanel/RemindGroup/SuccessGroup/LeftGroup/FishImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_fishImage;

	[AutoBind("./DetailPanel/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./DetailPanel/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_readyGroup;

	[AutoBind("./DetailPanel/ShuiboDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shuiboDummy;

	[AutoBind("./DetailPanel/DiaoYuDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_diaoYuDummy;

	[AutoBind("./DetailPanel/State/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fishIcon;

	[AutoBind("./DetailPanel/IndicatorToRightDown", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_indicatorToRightDown;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void ShowView(ConfigDataFishInfo _1)
	{
		m_fishInfo = _1;
		m_blockActor.Init(_1);
		m_fishActor.Init(_1);
		m_progressBar.Init(_1);
		m_flash.SetActiveSafely(_1: false);
		m_remindGroup.SetActiveSafely(_1: false);
		SetSpineState(false, true);
		m_fishIcon.SetActiveSafely(_1: false);
		m_readyGroup.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			StartFish();
		});
		m_indicatorToRightDown.SetToUIStateExtra("Show");
		m_showLeftTime = (int)Singleton<FishGameContext>.Instance.GetLeftTime();
	}

	public void StartFish()
	{
		m_blockActor.StartGame();
		m_fishActor.StartGame();
		m_progressBar.StartGame();
	}

	public void StopFish()
	{
		m_blockActor.Stop();
		m_fishActor.Stop();
		m_progressBar.Stop();
	}

	public void Tick(float _1)
	{
		if (Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Fishing)
		{
			TickTime();
			if (m_fishInfo != null && !(m_blockActor == null) && !(m_fishActor == null) && !(m_progressBar == null))
			{
				bool flag = m_blockActor.IsFishInRect(m_fishActor.m_transform);
				m_progressBar.SetIsAdd(flag);
				SetSpineState(flag);
				m_blockActor.SetState(flag);
				m_blockActor.Tick(_1);
				m_fishActor.Tick(_1);
				m_progressBar.Tick(_1);
			}
		}
	}

	private void SetSpineState(bool _1, bool _1 = false)
	{
		if (_1)
		{
			if ((m_eSpineState != E_Spine_State.Touch) | _1)
			{
				m_spineFishActor.Play("diaoyu_2", 0f, true);
			}
			m_eSpineState = E_Spine_State.Touch;
		}
		else
		{
			if ((m_eSpineState != E_Spine_State.Idle) | _1)
			{
				m_spineFishActor.Play("diaoyu_1", 0f, true);
			}
			m_eSpineState = E_Spine_State.Idle;
		}
	}

	private void TickTime()
	{
		m_textNum.text = ((int)Singleton<FishGameContext>.Instance.GetLeftTime()).ToString();
		m_textNum.color = ((Singleton<FishGameContext>.Instance.GetLeftTime() < 30f) ? Color.red : Color.white);
		if (m_showLeftTime > (int)Singleton<FishGameContext>.Instance.GetLeftTime() && Singleton<FishGameContext>.Instance.GetLeftTime() < 30f)
		{
			m_textNumCtrl.SetToUIStateExtra("Red");
			m_showLeftTime = (int)Singleton<FishGameContext>.Instance.GetLeftTime();
		}
	}

	public void ShowSuccess(Action _1)
	{
		m_remindGroup.SetToUIStateExtra("Success");
		m_numText.text = m_fishInfo.Score.ToString();
		m_nameText.text = m_fishInfo.Name;
		m_fishIcon.SetActiveSafely(_1: true);
		m_flash.SetToUIStateExtra("Show");
		if (m_fishInfo != null && !string.IsNullOrEmpty(m_fishInfo.Icon))
		{
			m_fishImage.sprite = AssetUtility.GetSprite(m_fishInfo.Icon);
			m_bG.sprite = FishGameUtils.GetFishSpriteByRarity(m_fishInfo.Rarity);
			m_fishIcon.sprite = AssetUtility.GetSprite(m_fishInfo.Icon);
		}
		LockUITask.ShowLockUI(LockUIType.GameLock);
		Singleton<TimerManager>.Instance.Start(1.5f, () =>
		{
			LockUITask.HideLockUI();
			if (_1 != null)
			{
				_1();
			}
			_1 = null;
		});
		m_spineFishActor.Play("diaoyu_3", 0f, _1: false, () =>
		{
		});
		m_state.SetToUIStateExtra("Hooked");
	}

	public void ShowFail(Action _1)
	{
		m_remindGroup.SetToUIStateExtra("Fail", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			_1 = null;
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.SetCanTriggerLongPress(_1: true);
		m_btn.onLongPressing.AddListener(OnLongPressStart);
		m_btn.onLongPressEnd.AddListener(OnLongPressEnd);
		EventTriggerDragListener eventTriggerDragListener = m_btn.gameObject.AddComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener != null)
		{
			eventTriggerDragListener.onDown = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onDown, new EventTriggerDragListener.VoidDelegate(OnPointDown));
		}
		m_blockActor = GameObjectUtility.AddControllerToGameObject<FishGameBlockActor>(m_handle.gameObject);
		m_fishActor = GameObjectUtility.AddControllerToGameObject<FishGameFishActor>(m_fishGroup.gameObject);
		m_progressBar = GameObjectUtility.AddControllerToGameObject<FishGameProgressBar>(m_rightSlider.gameObject);
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/diaoyu_ABS/Chunjie_shuibo_bg_Graphic_Prefab.prefab"), m_shuiboDummy.transform);
		SpineActor component = gameObject.GetComponent<SpineActor>();
		component.Init();
		component.Play("shuibo", 0f, true);
		gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/diaoyu_ABS/Chunjie_diaoyu_Graphic_Prefab.prefab"), m_diaoYuDummy.transform);
		m_spineFishActor = gameObject.GetComponent<SpineActor>();
		m_spineFishActor.Init();
		m_readyGroup.SetActiveSafely(_1: false);
	}

	private void OnPointDown(GameObject _1, PointerEventData _1)
	{
		OnClick();
	}

	private void OnClick()
	{
		m_indicatorToRightDown.SetToUIStateExtra("Close", false, false);
		m_blockActor.SetLongPress(_1: false);
		m_blockActor.AddPower();
	}

	private void OnLongPressStart()
	{
		m_indicatorToRightDown.SetToUIStateExtra("Close", false, false);
		m_blockActor.AddPower();
		m_blockActor.SetLongPress(_1: true);
	}

	private void OnLongPressEnd()
	{
		m_blockActor.SetLongPress(_1: false);
	}

	public void PlayAnimation(string _1, bool _1, Action _1 = null)
	{
		m_spineFishActor.Play(_1, 0f, _1, _1);
	}
}
