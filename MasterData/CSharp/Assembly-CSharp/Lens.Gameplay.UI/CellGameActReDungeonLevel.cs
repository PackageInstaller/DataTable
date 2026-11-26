using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGameActReDungeonLevel : UIModule
{
	private const string ALPHA_BG_NOAMRL = "alpha_bg_normal";

	private const string ALPHA_BG_CURRENT = "alpha_bg_current";

	private const string IMG_BG_UNSELECT = "img_bg_unselect";

	private const string IMG_BG_SELECT = "img_bg_select";

	private const string IMG_LEVEL = "img_level";

	private const string TXT_NAME = "txt_name";

	private const string ACTIVE_FIGHT_NUM = "active_fight_num";

	private const string TXT_FIGHT_NUM = "txt_fight_num";

	private const string BTN_MASK_LOCK = "go_maskLock";

	private const string ACTIVE_STAR_ROOT = "active_star_root";

	private const string ACTIVE_STAR_0 = "active_star_0";

	private const string ACTIVE_STAR_1 = "active_star_1";

	private const string ACTIVE_STAR_2 = "active_star_2";

	private const string ACTIVE_MORE = "active_more";

	private const string BTN_LOCK = "btn_lock";

	private const string ACTIVE_PASS_TIME = "active_pass_time";

	private const string TXT_PASS_TIME = "txt_pass_time";

	private const string TRANSFORM_POS = "transform_pos";

	private const string ALPHA_BG = "alpha_bg";

	private const string BTN_CELL = "btn_cell";

	private const string ALPHA_CELL = "alpha_cell";

	private const string COLOR_BG_NROMAL = "color_bg_normal";

	private CanvasGroupBinderWrapFloat m_alphaBgNormal;

	private CanvasGroupBinderWrapFloat m_alphaBgCurrent;

	private LImageBinderWrap<string> m_imgBgUnselect;

	private LImageBinderWrap<string> m_imgBgSelect;

	private LImageBinderWrap<string> m_imgLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_activeFightNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtFightNum;

	private GameObjectBinderWrapBool m_activeGoLock;

	private GameObjectBinderWrapBool m_activeStarRoot;

	private LToggleBinderWrapBool m_activeStar0;

	private LToggleBinderWrapBool m_activeStar1;

	private LToggleBinderWrapBool m_activeStar2;

	private GameObjectBinderWrapBool m_activeMore;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private GameObjectBinderWrapBool m_activePassTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtPassTime;

	private RectTransformBinderWrapVector2 m_transformPos;

	private CanvasGroupBinderWrapFloat m_alphaBg;

	private LButtonBinderWrap<UnityAction> m_onClickCell;

	private CanvasGroupBinderWrapFloat m_alphaCell;

	private LImageBinderWrapColor m_colorNormalBg;

	private const string REDDOT_NEW = "reddotNew";

	private const string ANIMATION = "animation";

	private const string BUTTON_CELL = "button_cell";

	private RectTransform m_reddotNew;

	private Animation m_animation;

	private LButton m_buttonCell;

	private const int MAX_STAR_NUM = 3;

	private static float[] OFFER_Y_ARRAY = new float[5] { -7f, 54f, 20f, -43f, 34f };

	private bool m_isUnlock;

	private RepeatEventLevelMode m_model;

	private LToggleBinderWrapBool[] m_activeStars;

	private int m_index;

	private int m_levelId;

	private Action<int> m_clickCallBack;

	private double m_showTime;

	private bool m_isCurOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_alphaBgNormal = new CanvasGroupBinderWrapFloat("alpha_bg_normal", bind);
		m_alphaBgCurrent = new CanvasGroupBinderWrapFloat("alpha_bg_current", bind);
		m_imgBgUnselect = new LImageBinderWrap<string>("img_bg_unselect", bind);
		m_imgBgSelect = new LImageBinderWrap<string>("img_bg_select", bind);
		m_imgLevel = new LImageBinderWrap<string>("img_level", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeFightNum = new GameObjectBinderWrapBool("active_fight_num", bind);
		m_txtFightNum = new LTextMeshProUGUIBinderWrap<string>("txt_fight_num", bind);
		m_activeGoLock = new GameObjectBinderWrapBool("go_maskLock", bind);
		m_activeStarRoot = new GameObjectBinderWrapBool("active_star_root", bind);
		m_activeStar0 = new LToggleBinderWrapBool("active_star_0", bind);
		m_activeStar1 = new LToggleBinderWrapBool("active_star_1", bind);
		m_activeStar2 = new LToggleBinderWrapBool("active_star_2", bind);
		m_activeMore = new GameObjectBinderWrapBool("active_more", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("btn_lock", bind);
		m_activePassTime = new GameObjectBinderWrapBool("active_pass_time", bind);
		m_txtPassTime = new LTextMeshProUGUIBinderWrap<string>("txt_pass_time", bind);
		m_transformPos = new RectTransformBinderWrapVector2("transform_pos", bind);
		m_alphaBg = new CanvasGroupBinderWrapFloat("alpha_bg", bind);
		m_onClickCell = new LButtonBinderWrap<UnityAction>("btn_cell", bind);
		m_alphaCell = new CanvasGroupBinderWrapFloat("alpha_cell", bind);
		m_colorNormalBg = new LImageBinderWrapColor("color_bg_normal", bind);
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_animation = bind.GetComponent<Animation>("animation");
		m_buttonCell = bind.GetComponent<LButton>("button_cell");
	}

	public override void Created()
	{
		m_activeStars = new LToggleBinderWrapBool[3] { m_activeStar0, m_activeStar1, m_activeStar2 };
		m_onClickLock.Add = OnClickLock;
		m_onClickCell.Add = OnClickCell;
		m_buttonCell.onPointerEnter.AddListener(OnCellPointerEnter);
		m_buttonCell.onPointerExit.AddListener(OnCellPointerExit);
	}

	public override void OnClose()
	{
		m_clickCallBack = null;
		m_onClickLock.Remove = OnClickLock;
		m_onClickCell.Remove = OnClickCell;
		m_buttonCell.onPointerEnter.RemoveListener(OnCellPointerEnter);
		m_buttonCell.onPointerExit.RemoveListener(OnCellPointerExit);
		base.OnClose();
	}

	public void OnRefresh(int index, int levelId, int curIndex, Action<int> onClick, bool isInitAnim)
	{
		m_index = index;
		m_levelId = levelId;
		m_clickCallBack = onClick;
		if (!isInitAnim)
		{
			m_alphaCell.Value = 0f;
		}
		else
		{
			m_alphaCell.Value = 1f;
		}
		OnChangeToggle(curIndex, isInit: true);
		m_transformPos.Value = new Vector2(0f, OFFER_Y_ARRAY[index % OFFER_Y_ARRAY.Length]);
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		m_imgLevel.Value = data.iconNum[0];
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		m_isUnlock = store.IsUnLockLevel(levelId);
		m_activeGoLock.Value = !m_isUnlock;
		m_alphaBg.Value = (m_isUnlock ? 1f : 0.3f);
		int levelPassTime = store.GetLevelPassTime(levelId);
		if (data.isRankOpen == 1 && levelPassTime > 0)
		{
			m_activePassTime.Value = true;
			string value = TimeUtility.SecondsToReadable(levelPassTime);
			m_txtPassTime.Value = value;
		}
		else
		{
			m_activePassTime.Value = false;
		}
		OnUpdateLevelModel();
	}

	public void OnChangeToggle(int curLevelIndex, bool isInit)
	{
		bool flag = m_index == curLevelIndex;
		if (!flag)
		{
			m_colorNormalBg.Value = Color.white;
		}
		string text = ((!flag) ? "anim_cellGameActReDungeonLevel_current_out" : "anim_cellGameActReDungeonLevel_current");
		if (!isInit && m_isCurOn != flag)
		{
			m_animation.Stop();
			m_animation.Rewind();
			m_animation.Play(text);
			m_showTime = TimeUtility.NowServer;
		}
		else
		{
			m_animation.Stop();
			m_animation.Rewind();
			m_animation.Play(text);
			m_animation.get_Item(text).time = m_animation.get_Item(text).length;
			m_animation.Sample();
			m_animation.Stop();
		}
		m_isCurOn = flag;
	}

	public void OnUpdateLevelModel()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		m_model = store.GetLevelModel(data.id);
		if (m_model == RepeatEventLevelMode.Normal)
		{
			m_txtName.Value = data.normalName.ToString();
		}
		else
		{
			m_txtName.Value = data.hardName.ToString();
		}
		if (m_isUnlock && data.fightLimitNum > 0)
		{
			int num = math.max(0, data.fightLimitNum - store.GetLevelFightNum(data.id));
			if (num <= 0)
			{
				string arg = $"<color=#de797a>{num}</color>";
				m_txtFightNum.Value = string.Format(TDWordsTable.GetValue("ui_pageStamina_01"), arg, data.fightLimitNum);
			}
			else
			{
				m_txtFightNum.Value = string.Format(TDWordsTable.GetValue("ui_pageStamina_01"), num, data.fightLimitNum);
			}
			m_activeFightNum.Value = true;
		}
		else
		{
			m_txtFightNum.Value = string.Empty;
			m_activeFightNum.Value = false;
		}
		if (m_isUnlock && store.GetLastExtraDropNum() > 0)
		{
			m_activeMore.Value = true;
		}
		else
		{
			m_activeMore.Value = false;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (m_model == RepeatEventLevelMode.Normal)
		{
			if (data.type == 2)
			{
				empty = "tex_repeat_event_bg_level_baseplate_11";
			}
			else
			{
				empty = ((data.type != 3) ? "tex_repeat_event_bg_level_baseplate_09" : "tex_repeat_event_bg_level_baseplate_10");
			}
			empty2 = "tex_repeat_event_bg_level_baseplate_07";
		}
		else
		{
			empty = "tex_repeat_event_bg_level_baseplate_12";
			empty2 = "tex_repeat_event_bg_level_baseplate_08";
		}
		m_imgBgUnselect.Value = "UI/Texture/DungeonEntrust/RepeatEvent/" + empty + ".png";
		m_imgBgSelect.Value = "UI/Texture/DungeonEntrust/RepeatEvent/" + empty2 + ".png";
		RefreshStar();
	}

	private void RefreshStar()
	{
		if (m_isUnlock)
		{
			int levelStarNumByMode = StoreManager.GetStore<GameActReDungeonStore>().GetLevelStarNumByMode(TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId).id, m_model);
			if (levelStarNumByMode > 0)
			{
				m_activeStarRoot.Value = true;
				for (int i = 0; i < 3; i++)
				{
					int num = 1 << i;
					bool value = (levelStarNumByMode & num) == num;
					m_activeStars[i].Value = value;
				}
			}
			else
			{
				m_activeStarRoot.Value = false;
			}
		}
		else
		{
			m_activeStarRoot.Value = false;
		}
	}

	private void OnClickCell()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_RepeatEvent_Stage_Click");
		m_clickCallBack?.Invoke(m_index);
	}

	private void OnClickLock()
	{
		StoreManager.GetStore<GameActReDungeonStore>().OpenLevelUnlockMsg(m_levelId);
	}

	public void OnPlayAppearAnim()
	{
		if (!(m_animation == null))
		{
			m_showTime = TimeUtility.NowServer;
			if (m_index % 2 == 0)
			{
				m_animation.Play("anim_cellGameActReDungeonLevel_in_2");
			}
			else
			{
				m_animation.Play("anim_cellGameActReDungeonLevel_in_3");
			}
		}
	}

	public void OnCellPointerEnter()
	{
		if (!(m_showTime > 0.0) || !(m_showTime + 0.5 > TimeUtility.NowServer))
		{
			m_animation.Play("anim_cellGameActReDungeonLevel_hover");
			GameAudioManager.PlaySound("Play_SFX_System_UI_RepeatEvent_Stage_Hover");
		}
	}

	public void OnCellPointerExit()
	{
		if (!(m_showTime > 0.0) || !(m_showTime + 0.5 > TimeUtility.NowServer))
		{
			m_animation.Play("anim_cellGameActReDungeonLevel_leave");
		}
	}
}
