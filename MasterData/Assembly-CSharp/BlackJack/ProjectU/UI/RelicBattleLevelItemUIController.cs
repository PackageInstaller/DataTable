using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleLevelItemUIController : UIControllerBase
{
	private int m_entryId;

	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Mask/HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./TypeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockStateCtrl;

	[AutoBind("./Icon/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionCountText;

	[AutoBind("./Damage/DamageValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPointComp;

	public event Action<int> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		RelicBattleLevelInfo levelInfo = RelicBattleMainUtil.GetLevelInfo(_1, _1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		m_tagStateCtrl.SetToUIStateExtra((configDataRelicBattleLevelInfo.LevelType == RelicBattleLevelType.RelicBattleLevelType_ShareBattle) ? "GongZhan" : "LuanDou");
		m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(levelInfo._0024hKb()));
		bool flag = RelicBattleMainUtil.IsLevelUnlock(_1, _1);
		bool flag2 = levelInfo.FirstPass && levelInfo.BattleRecordInfo != null && levelInfo.BattleRecordInfo.CharInfos != null && levelInfo.BattleRecordInfo.CharInfos.Count > 0;
		int num = ((levelInfo.BattleRecordInfo != null && levelInfo.BattleRecordInfo.CompleteAchIds != null) ? levelInfo.BattleRecordInfo.CompleteAchIds.Count : 0);
		m_missionCountText.SetTextSafely((!flag) ? configDataRelicBattleLevelInfo.BattleAchievement.Count : num);
		CommonUIStateController lockStateCtrl = m_lockStateCtrl;
		string text;
		if (flag)
		{
			text = (flag2 ? "Normal" : "Gray");
		}
		else
		{
			text = "GrayAndLock";
		}
		lockStateCtrl.SetToUIStateExtra(text);
		if (flag2)
		{
			int relicCharId = levelInfo.BattleRecordInfo.RelicCharId;
			m_image.sprite = UIUtility.GetHeadIconWithSkin(relicCharId, _1: false);
		}
		if (m_redPointComp != null)
		{
			m_redPointComp._0024dpb(0, _1.ToString());
			m_redPointComp._0024cpb();
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_levelId);
		}
	}
}
