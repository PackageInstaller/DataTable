using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class PageStoryModuleEntryTip : UIModule, IUpdateSystem
{
	private const string TXT_LEFT_BOSS_NAME = "txt_left_bossName";

	private const string TXT_RIGHT_BOSS_NAME = "txt_right_bossName";

	private const string TOGGLE_IS_LEFT_TIP = "toggle_isLeftTip";

	private const string TIP_BOX_ANCHOR_POS = "tipBoxAnchorPos";

	private const string GO_TIP_BOX = "go_tipBox";

	private LTextMeshProUGUIBinderWrap<string> m_txtLeftBossName;

	private LTextMeshProUGUIBinderWrap<string> m_txtRightBossName;

	private LToggleBinderWrapBool m_toggleIsLeftTip;

	private RectTransformBinderWrapVector2 m_tipBoxAnchorPos;

	private GameObjectBinderWrapBool m_goTipBox;

	private const string ANIM = "anim";

	private const string RECT_CONTENT = "rect_content";

	private Animator m_anim;

	private RectTransform m_rectContent;

	private bool m_needCountdown;

	private float m_countdownRemain;

	private Action<PageStoryModuleEntryTip> m_OnHideEnd;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_txtLeftBossName = new LTextMeshProUGUIBinderWrap<string>("txt_left_bossName", bind);
		m_txtRightBossName = new LTextMeshProUGUIBinderWrap<string>("txt_right_bossName", bind);
		m_toggleIsLeftTip = new LToggleBinderWrapBool("toggle_isLeftTip", bind);
		m_tipBoxAnchorPos = new RectTransformBinderWrapVector2("tipBoxAnchorPos", bind);
		m_goTipBox = new GameObjectBinderWrapBool("go_tipBox", bind);
	}

	public override void Created()
	{
		m_txtLeftBossName.Value = "";
		m_txtRightBossName.Value = "";
		m_toggleIsLeftTip.Value = false;
		m_goTipBox.Value = false;
		m_tipBoxAnchorPos.Value = new Vector2(0f, 0f);
	}

	public void InitEntryTip(StoryCustomEventBehaviour.StoryCustomEventParam param, Action<PageStoryModuleEntryTip> onHideEnd)
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(param.intValue1);
		if (data == null)
		{
			MJLog.LogError("找不到Enemy配置 {0}", param.intValue1, ELogModule.Story);
			return;
		}
		m_OnHideEnd = onHideEnd;
		m_needCountdown = false;
		m_txtLeftBossName.Value = data.name.value;
		m_txtRightBossName.Value = data.name.value;
		float floatValue = param.floatValue1;
		float floatValue2 = param.floatValue2;
		float width = m_rectContent.rect.width;
		float height = m_rectContent.rect.height;
		m_goTipBox.Value = true;
		m_toggleIsLeftTip.Value = floatValue <= 0.5f;
		m_tipBoxAnchorPos.Value = new Vector2(width * floatValue, height * floatValue2 * -1f);
	}

	public void HideEntryTip()
	{
		m_anim.Play("anim_bosstips_hide");
		m_needCountdown = true;
		m_countdownRemain = 0.3f;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!(gameObject == null) && m_needCountdown)
		{
			m_countdownRemain -= deltaTime;
			if (m_countdownRemain <= 0f)
			{
				m_needCountdown = false;
				gameObject.SetActive(value: false);
				m_goTipBox.Value = false;
				m_OnHideEnd?.Invoke(this);
			}
		}
	}
}
