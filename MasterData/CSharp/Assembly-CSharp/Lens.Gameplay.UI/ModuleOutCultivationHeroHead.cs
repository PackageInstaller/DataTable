using System;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleOutCultivationHeroHead : UIModule
{
	protected const string TXT_HEAD = "txt_head";

	protected const string GO_LOCK = "go_lock";

	protected const string BTN_CLICK = "btn_click";

	protected const string TXT_LV = "txt_lv";

	protected const string TXT_NAME = "txt_name";

	protected const string COTNENT = "cotnent";

	protected const string GO_INFO = "go_info";

	protected const string GO_LV = "go_lv";

	protected const string GO_DEC_TEXT = "go_decText";

	protected GameObjectBinderWrapBool m_goLock;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected CanvasGroupBinderWrapFloat m_cotnent;

	protected GameObjectBinderWrapBool m_goInfo;

	protected GameObjectBinderWrapBool m_goLv;

	protected GameObjectBinderWrapBool m_goDecText;

	protected const string OUT_ROOT = "out_root";

	protected const string IMG_HEAD_MAIN = "img_headMain";

	protected const string IMG_HEAD = "img_head";

	protected const string ANIMATION = "animation";

	protected const string ROOT = "root";

	protected const string STATE_TEXT = "state_text";

	protected RectTransform m_outRoot;

	protected RectTransform m_imgHeadMain;

	protected RectTransform m_imgHead;

	protected Animation m_animation;

	protected Animator m_root;

	protected LUIStateController m_stateText;

	private const string NORMAL_STATE = "Normal";

	private const string NO_LV_STATE = "NoLv";

	private int m_type;

	private int m_index;

	private int m_activityID;

	private Action<int> m_click;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_outRoot = bind.GetComponent<RectTransform>("out_root");
		m_imgHeadMain = bind.GetComponent<RectTransform>("img_headMain");
		m_imgHead = bind.GetComponent<RectTransform>("img_head");
		m_animation = bind.GetComponent<Animation>("animation");
		m_root = bind.GetComponent<Animator>("root");
		m_stateText = bind.GetComponent<LUIStateController>("state_text");
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_cotnent = new CanvasGroupBinderWrapFloat("cotnent", bind);
		m_goInfo = new GameObjectBinderWrapBool("go_info", bind);
		if (bind.uiBinding.BindComponentMap.ContainsKey("go_lv"))
		{
			m_goLv = new GameObjectBinderWrapBool("go_lv", bind);
		}
		if (bind.uiBinding.BindComponentMap.ContainsKey("go_decText"))
		{
			m_goDecText = new GameObjectBinderWrapBool("go_decText", bind);
		}
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_btnClick.Add = Click;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnClick.Remove = Click;
	}

	public void InitData(int index, int id, bool isLocked)
	{
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetData(id);
		if (!(data == null))
		{
			m_index = index;
			m_type = data.type;
			m_activityID = data.eventsid;
			if (data.showcharid == 1)
			{
				AzurWorld.scenarioManager.SetHeroIcon(m_imgHeadMain?.GetComponent<LPhotoImage>(), data.showcharid);
			}
			else if (data.showcharid != 0)
			{
				AzurWorld.scenarioManager.SetHeroIcon(m_imgHead?.GetComponent<LPhotoImage>(), data.showcharid);
			}
			else
			{
				string path = ((data.icon.Length != 0) ? data.icon[0] : string.Empty);
				m_imgHead?.GetComponent<LPhotoImage>().LoadSprite(path);
			}
			m_txtName.Value = data.name.value;
			m_txtLv.Value = "LV." + data.lvl;
			if (m_stateText != null)
			{
				m_stateText.SetToUIState((data.lvl == 0) ? "NoLv" : "Normal");
			}
			SetLockState(isShow: true);
			if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60001)
			{
				ShowUnlockAnim(isLocked, showImmediate: false);
			}
			else if (!isLocked && IsUnlockAnimPlayed())
			{
				SetLockState(isShow: false);
			}
		}
	}

	public int GetIndex()
	{
		return m_index;
	}

	public void SetLvlVisible(bool isVisible)
	{
		m_goLv.Value = isVisible;
		m_goDecText.Value = isVisible;
	}

	public void ChangeButtonState()
	{
		m_root?.Play("Normal");
	}

	public void SetClick(Action<int> click)
	{
		m_click = click;
	}

	public RectTransform GetOutRoot()
	{
		return m_outRoot;
	}

	private void Unlock(float t = 0f)
	{
		m_animation?.Play("anim_OutCultivationHeroHead_unlock");
		m_timer.AddTimerOnce((float _) =>
		{
			SetLockState(isShow: false);
		}, 1.6f);
		if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60001)
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Cul_Unlock");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_104001_Friend_Unlock");
		}
	}

	public void ShowUnlockAnim(bool isLocked, bool showImmediate)
	{
		if (!isLocked)
		{
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			string text = $"{myPlayerId}_Scenario_Excultivation_Unlock_{m_activityID}_{m_type}";
			if (!PlayerPrefsUtility.GetBool(text))
			{
				if (showImmediate)
				{
					Unlock();
				}
				else
				{
					m_timer.AddTimerOnce(text, Unlock, 2f);
				}
				PlayerPrefsUtility.SetBool(text, state: true);
			}
			else
			{
				SetLockState(isShow: false);
			}
		}
		else
		{
			SetLockState(isShow: true);
		}
	}

	public bool IsUnlockAnimPlayed()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetBool($"{myPlayerId}_Scenario_Excultivation_Unlock_{m_activityID}_{m_type}");
	}

	private void Click()
	{
		m_click?.Invoke(m_index);
	}

	public void SetLockState(bool isShow)
	{
		m_goLock.Value = isShow;
		m_goInfo.Value = !isShow;
		if (isShow)
		{
			m_cotnent.Value = 0.5f;
		}
		else
		{
			m_cotnent.Value = 1f;
		}
	}
}
