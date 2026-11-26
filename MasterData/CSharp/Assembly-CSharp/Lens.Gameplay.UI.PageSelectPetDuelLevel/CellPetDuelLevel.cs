using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PageSelectPetDuelLevel;

public class CellPetDuelLevel : UIModule
{
	protected const string TXT_LEVEL_NAME = "txt_levelName";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string IMG_DIFFICULTY = "img_difficulty";

	protected const string ACTIVE_CLEAR = "active_clear";

	protected const string ON_CLICK = "OnClick";

	protected const string ACTIVE_SET = "active_set";

	protected const string TXT_RECOMMEND = "txt_recommend";

	protected const string ACTIVE_UNSET = "active_unset";

	protected const string LOCK_SELECTED = "lock_selected";

	protected const string TXT_LEVEL_NAME_SELECTED = "txt_levelName_selected";

	protected const string IMG_DIFFICULTY_SELECTED = "img_difficulty_selected";

	protected const string ACTIVE_CLEAR_SELECTED = "active_clear_selected";

	protected const string TXT_RECOMMEND_SELECTED = "txt_recommend_selected";

	protected const string INFO_ALPHA = "InfoAlpha";

	protected const string INFO_ALPHA_SELECT = "InfoAlpha_Select";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelName;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LImageBinderWrap<string> m_imgDifficulty;

	protected GameObjectBinderWrapBool m_activeClear;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeSet;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommend;

	protected GameObjectBinderWrapBool m_activeUnset;

	protected GameObjectBinderWrapBool m_lockSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelNameSelected;

	protected LImageBinderWrap<string> m_imgDifficultySelected;

	protected GameObjectBinderWrapBool m_activeClearSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommendSelected;

	protected CanvasGroupBinderWrapFloat m_infoAlpha;

	protected CanvasGroupBinderWrapFloat m_infoAlphaSelect;

	private Action<int> onClick;

	private Action onSubmit;

	private int levelId;

	private int groupId;

	private TDKiboDuel levelConfig;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevelName = new LTextMeshProUGUIBinderWrap<string>("txt_levelName", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_imgDifficulty = new LImageBinderWrap<string>("img_difficulty", bind);
		m_activeClear = new GameObjectBinderWrapBool("active_clear", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("OnClick", bind);
		m_activeSet = new GameObjectBinderWrapBool("active_set", bind);
		m_txtRecommend = new LTextMeshProUGUIBinderWrap<string>("txt_recommend", bind);
		m_activeUnset = new GameObjectBinderWrapBool("active_unset", bind);
		m_lockSelected = new GameObjectBinderWrapBool("lock_selected", bind);
		m_txtLevelNameSelected = new LTextMeshProUGUIBinderWrap<string>("txt_levelName_selected", bind);
		m_imgDifficultySelected = new LImageBinderWrap<string>("img_difficulty_selected", bind);
		m_activeClearSelected = new GameObjectBinderWrapBool("active_clear_selected", bind);
		m_txtRecommendSelected = new LTextMeshProUGUIBinderWrap<string>("txt_recommend_selected", bind);
		m_infoAlpha = new CanvasGroupBinderWrapFloat("InfoAlpha", bind);
		m_infoAlphaSelect = new CanvasGroupBinderWrapFloat("InfoAlpha_Select", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		if (m_onClick.bindData.obj is LButton lButton)
		{
			lButton.onSelected.AddListener(OnSelected);
		}
	}

	public override void Destroy()
	{
		m_onClick.Remove = OnClick;
		if (m_onClick.bindData.obj is LButton lButton)
		{
			lButton.onSelected.RemoveListener(OnSelected);
		}
		onClick = null;
		onSubmit = null;
		base.Destroy();
	}

	public void SetCallback(Action<int> callback, Action submitCallback)
	{
		onClick = callback;
		onSubmit = submitCallback;
	}

	private void OnSelected()
	{
		if (InputManager.IsEnableGamePad)
		{
			onClick?.Invoke(levelId);
		}
	}

	private void OnClick()
	{
		onClick?.Invoke(levelId);
		if (InputManager.IsEnableGamePad)
		{
			onSubmit?.Invoke();
		}
	}

	public void SetData(int levelId, int groupId)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		if (!(data == default(TDKiboDuel)))
		{
			levelConfig = data;
			this.levelId = levelId;
			this.groupId = groupId;
			RefreshInfo();
		}
	}

	public void RefreshSelect(int selId)
	{
		m_activeSet.Value = selId == levelId;
		m_activeUnset.Value = selId != levelId;
	}

	private void RefreshInfo()
	{
		m_txtRecommend.Value = levelConfig.recommendLevel.ToString();
		m_txtRecommendSelected.Value = levelConfig.recommendLevel.ToString();
		m_txtLevelName.Value = levelConfig.levelName.value;
		m_txtLevelNameSelected.Value = levelConfig.levelName.value;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		bool isSuccess = store.GetIsSuccess(levelId);
		m_activeClear.Value = isSuccess;
		m_activeClearSelected.Value = isSuccess;
		bool isUnlock = store.GetIsUnlock(levelId);
		m_activeLock.Value = !isUnlock;
		m_lockSelected.Value = !isUnlock;
		m_infoAlpha.Value = (isUnlock ? 1f : 0.4f);
		m_infoAlphaSelect.Value = (isUnlock ? 1f : 0.3f);
		int num = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupId).levelGroup.IndexOf(levelId);
		m_imgDifficulty.Value = $"Assets/Arts/UI/Page/Map/KiboDuel/tex_kiboduel_word_0{num + 1}.png";
		m_imgDifficultySelected.Value = $"Assets/Arts/UI/Page/Map/KiboDuel/tex_kiboduel_word_0{num + 1}s.png";
	}
}
