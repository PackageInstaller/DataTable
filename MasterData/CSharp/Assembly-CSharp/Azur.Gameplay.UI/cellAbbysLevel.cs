using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("cellAbbysLevel")]
public class cellAbbysLevel : UIModule
{
	protected const string LIST_STAR_LIST = "list_starList";

	protected const string POS_CONTENT = "pos_content";

	protected const string TXT_LEVEL_NAME = "txt_levelName";

	protected const string IMG_ROMA_NUM = "img_romaNum";

	protected const string BTN_REWARD = "btn_reward";

	protected const string IMG_REWARD_STATE = "img_rewardState";

	protected const string IMG_BG = "img_bg";

	protected const string BTN_LEVEL_HIT = "btn_levelHit";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string GO_LOCK_POINT = "go_lockPoint";

	protected const string GO_UNLOCK_POINT = "go_unlockPoint";

	protected const string IMG_POINT_OFF_LINE = "img_pointOffLine";

	protected const string IMG_POINT_OFF_FINAL_LINE = "img_pointOffFinalLine";

	protected const string IMG_POINT_ON_LINE = "img_pointOnLine";

	protected const string IMG_POINT_ON_FINAL_LINE = "img_pointOnFinalLine";

	protected const string GO_POINT_ON_FINAL_LINE = "go_pointOnFinalLine";

	protected const string COLOR_POINT_ON = "color_pointOn";

	protected const string GO_FX_ROOT = "go_fxRoot";

	protected const string GO_REDDOT_REWARD = "go_reddotReward";

	protected LListBinderModuleWrap<cellNormalStar> m_listStarList;

	protected RectTransformBinderWrapVector2 m_posContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelName;

	protected LImageBinderWrap<string> m_imgRomaNum;

	protected LButtonBinderWrap<UnityAction> m_btnReward;

	protected LImageBinderWrap<string> m_imgRewardState;

	protected LImageBinderWrap<string> m_imgBg;

	protected LButtonBinderWrap<UnityAction> m_btnLevelHit;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected GameObjectBinderWrapBool m_goLockPoint;

	protected GameObjectBinderWrapBool m_goUnlockPoint;

	protected LImageBinderWrap<string> m_imgPointOffLine;

	protected LImageBinderWrap<string> m_imgPointOffFinalLine;

	protected LImageBinderWrap<string> m_imgPointOnLine;

	protected LImageBinderWrap<string> m_imgPointOnFinalLine;

	protected LImageBinderWrap<string> m_goPointOnFinalLine;

	protected LImageBinderWrapColor m_colorPointOn;

	protected GameObjectBinderWrapBool m_goFxRoot;

	protected GameObjectBinderWrapBool m_goReddotReward;

	protected const string IMG_LEVELCOUNT = "img_levelcount";

	protected const string UI_DARKEN = "ui_darken";

	protected const string ANIM = "anim";

	protected const string FX_UI_ACTIVE_GLOW = "fx_uiActiveGlow";

	protected LImage m_imgLevelcount;

	protected UIDarkenSafeHelper m_uiDarken;

	protected Animator m_anim;

	protected MeshRenderer m_fxUiActiveGlow;

	private TDAbbysLevel m_levelCfg;

	private AbbysLevelItemData m_protoData;

	private Action<List<RewardData>, Transform, DataConst.RewardState> m_showRewardsCb;

	private TimerComponent m_timer;

	private string localKey;

	private int index;

	private bool isAnimPlay;

	private const int REWARD_CANVAS_ADDITION = 2;

	private const string ROMA_IMG_MODEL = "UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_word_0{0}.png";

	private const string ROMA_IMG_LIN = "UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_image_modelineoff_0{0}.png";

	private List<RewardData> m_rewardList;

	private static readonly int[] Lookup = new int[4] { 0, -102, 0, 91 };

	private readonly Dictionary<DataConst.RewardState, string> m_rewardIcon = new Dictionary<DataConst.RewardState, string>
	{
		{
			DataConst.RewardState.CanReward,
			"UI/Page/AbyssMainInterface/tex_abyss_level_icon_02.png"
		},
		{
			DataConst.RewardState.UnReached,
			"UI/Page/AbyssMainInterface/tex_abyss_level_icon_06.png"
		},
		{
			DataConst.RewardState.HasRewarded,
			"UI/Page/AbyssMainInterface/tex_abyss_level_icon_05.png"
		}
	};

	public int Index => index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgLevelcount = bind.GetComponent<LImage>("img_levelcount");
		m_uiDarken = bind.GetComponent<UIDarkenSafeHelper>("ui_darken");
		m_anim = bind.GetComponent<Animator>("anim");
		m_fxUiActiveGlow = bind.GetComponent<MeshRenderer>("fx_uiActiveGlow");
		m_listStarList = new LListBinderModuleWrap<cellNormalStar>("list_starList", bind, this);
		m_posContent = new RectTransformBinderWrapVector2("pos_content", bind);
		m_txtLevelName = new LTextMeshProUGUIBinderWrap<string>("txt_levelName", bind);
		m_imgRomaNum = new LImageBinderWrap<string>("img_romaNum", bind);
		m_btnReward = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
		m_imgRewardState = new LImageBinderWrap<string>("img_rewardState", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_btnLevelHit = new LButtonBinderWrap<UnityAction>("btn_levelHit", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goLockPoint = new GameObjectBinderWrapBool("go_lockPoint", bind);
		m_goUnlockPoint = new GameObjectBinderWrapBool("go_unlockPoint", bind);
		m_imgPointOffLine = new LImageBinderWrap<string>("img_pointOffLine", bind);
		m_imgPointOffFinalLine = new LImageBinderWrap<string>("img_pointOffFinalLine", bind);
		m_imgPointOnLine = new LImageBinderWrap<string>("img_pointOnLine", bind);
		m_imgPointOnFinalLine = new LImageBinderWrap<string>("img_pointOnFinalLine", bind);
		m_goPointOnFinalLine = new LImageBinderWrap<string>("go_pointOnFinalLine", bind);
		m_colorPointOn = new LImageBinderWrapColor("color_pointOn", bind);
		m_goFxRoot = new GameObjectBinderWrapBool("go_fxRoot", bind);
		m_goReddotReward = new GameObjectBinderWrapBool("go_reddotReward", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStarList.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		LButton lButton = m_btnLevelHit.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.onSelected.RemoveListener(OnSelectGamepad);
			lButton.onDeselected.RemoveListener(OnDeselectGamepad);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_listStarList.SetOnAddAction(OnRefreshStarList);
		m_btnLevelHit.Add = EnterLevel;
		m_btnReward.Add = OnClickReward;
		LButton lButton = m_btnLevelHit.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.onSelected.AddListener(OnSelectGamepad);
			lButton.onDeselected.AddListener(OnDeselectGamepad);
		}
	}

	public void InitData(TDAbbysLevel data, AbbysLevelItemData protoData, int index, bool isPlayAnim, Action<List<RewardData>, Transform, DataConst.RewardState> showRewardsCb)
	{
		if (data.id != 0)
		{
			m_levelCfg = data;
			m_protoData = protoData;
			m_showRewardsCb = showRewardsCb;
			isAnimPlay = isPlayAnim;
			this.index = index;
			localKey = $"{m_levelCfg.mode}{index}LevelCellUnLcokAnim";
			if (GetLocalLevelUnlockAnim())
			{
				InitUnlockUI();
			}
			CacheRewardInfo();
			InitLevelShow();
		}
	}

	private void OnRefreshStarList(GameObject go, int index, bool isAnim, cellNormalStar cell)
	{
		bool bActive = false;
		if (m_protoData != null)
		{
			int maxStar = (int)m_protoData.maxStar;
			bActive = index + 1 <= maxStar;
		}
		cell.Refresh(bActive);
	}

	private void EnterLevel()
	{
		if (!GetLevelUnlocked())
		{
			string value = TDWordsTable.GetValue("ui_notice_abbys_tip1");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
		}
		else
		{
			UIManager.Open("pageAbbysLevelPreparation", new ArgsCellAbbysLevelOptions
			{
				levelCfg = m_levelCfg,
				level = index + 1
			});
		}
	}

	public bool GetLevelUnlocked()
	{
		if (m_levelCfg == null)
		{
			return false;
		}
		return StoreManager.GetStore<AbbysStore>().HasLevelUnlocked(m_levelCfg.id);
	}

	public bool GetLocalLevelUnlockAnim()
	{
		return GameUtil.GetLocalBoolValue(localKey);
	}

	public void SetLocalLevelUnlockAnim()
	{
		GameUtil.SetLocalBoolValue(localKey, flag: true);
	}

	private void OnClickReward()
	{
		if (m_protoData != null && m_protoData.CanReward())
		{
			StoreManager.GetStore<AbbysStore>().ReqLevelPassReward((AbyssModeType)m_levelCfg.mode, m_levelCfg.id, null);
		}
		else
		{
			ShowRewardPreview();
		}
	}

	private void ShowRewardPreview()
	{
		if (m_rewardList != null && m_rewardList.Count != 0)
		{
			m_showRewardsCb?.Invoke(m_rewardList, bind.Get<LButton>("btn_reward").transform, GetRewardState());
		}
	}

	private void CacheRewardInfo()
	{
		if (m_rewardList == null)
		{
			m_rewardList = new List<RewardData>();
		}
		m_rewardList.Clear();
		if (m_levelCfg == null)
		{
			return;
		}
		string levelReward = m_levelCfg.levelReward;
		if (!string.IsNullOrEmpty(levelReward))
		{
			string[] array = levelReward.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				RewardData item = default;
				string[] array2 = array[i].Split("#");
				item.itemType = int.Parse(array2[0]);
				item.itemId = int.Parse(array2[1]);
				item.itemNum = int.Parse(array2[2]);
				m_rewardList.Add(item);
			}
		}
	}

	private DataConst.RewardState GetRewardState()
	{
		if (m_protoData == null)
		{
			return DataConst.RewardState.UnReached;
		}
		DataConst.RewardState rewardState = ((!m_protoData.hasReward) ? DataConst.RewardState.UnReached : DataConst.RewardState.HasRewarded);
		if (m_protoData.hasPass && rewardState == DataConst.RewardState.UnReached)
		{
			rewardState = DataConst.RewardState.CanReward;
		}
		return rewardState;
	}

	private void InitLevelShow()
	{
		if (!(m_levelCfg == null) && m_levelCfg.id != 0)
		{
			m_imgBg.Value = m_levelCfg.uiperform[0];
			bool levelUnlocked = GetLevelUnlocked();
			string colorKey = (levelUnlocked ? "#ffffff" : "#a0a0a0");
			string value = GameUtil.FillColor(m_levelCfg.name.value, colorKey);
			m_txtLevelName.Value = value;
			m_listStarList.Count = m_levelCfg.star;
			m_imgRomaNum.Value = $"UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_word_0{index + 1}.png";
			m_imgPointOffLine.Value = $"UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_image_modelineoff_0{GetLineIndex()}.png";
			m_imgPointOnLine.Value = $"UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_image_modelineoff_0{GetLineIndex()}.png";
			m_imgPointOnFinalLine.Value = $"UI/Atlas/Page/AbyssMainInterface/tex_abyss_level_image_modelineoff_0{GetLineIndex()}.png";
			DataConst.RewardState rewardState = GetRewardState();
			m_imgRewardState.Value = m_rewardIcon.get_Item(rewardState);
			m_goReddotReward.Value = rewardState == DataConst.RewardState.CanReward;
			m_posContent.Value = GetPosValue(index);
			m_goUnlock.Value = !levelUnlocked;
			m_fxUiActiveGlow.material.SetFloat(Shader.PropertyToID("_Dissolve"), 0f);
			if (levelUnlocked && isAnimPlay)
			{
				InitUnlockUI();
			}
		}
	}

	private Vector2 GetPosValue(int index)
	{
		return new Vector2(0f, Lookup[index & 3]);
	}

	private int GetLineIndex()
	{
		if (index <= 0)
		{
			return 0;
		}
		return (index - 1) % 6 + 1;
	}

	private void OnSelectGamepad()
	{
		if (GetSourcePage() is PageAbbysLevel)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing && GetSourcePage() is PageAbbysLevel)
		{
			inputActionBinding.enabled = false;
		}
	}

	public void OnPlayUnLockAnim()
	{
		m_anim.SetLayerWeight(1, 1f);
		m_anim.SetTrigger("Active");
		m_timer.AddTimerOnce("Unlock_Timer", (float _) =>
		{
			m_goFxRoot.Value = false;
			isAnimPlay = true;
			m_anim.SetLayerWeight(0, 1f);
		}, 2f);
	}

	public void InitUnlockUI()
	{
		if (GetLevelUnlocked())
		{
			m_anim.SetLayerWeight(1, 1f);
			isAnimPlay = true;
			m_goFxRoot.Value = false;
			m_anim.Play("Active", 1, 1f);
			m_anim.SetLayerWeight(0, 1f);
		}
	}
}
