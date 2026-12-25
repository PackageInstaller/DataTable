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

	public void UpdateItem(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
		RelicBattleLevelInfo levelInfo = RelicBattleMainUtil.GetLevelInfo(p1, p2);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		m_tagStateCtrl.SetToUIStateExtra((configDataRelicBattleLevelInfo.LevelType == RelicBattleLevelType.RelicBattleLevelType_ShareBattle) ? "GongZhan" : "LuanDou");
		m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(levelInfo._0024Qlb()));
		bool flag = RelicBattleMainUtil.IsLevelUnlock(p1, p2);
		bool flag2 = levelInfo.FirstPass && levelInfo.BattleRecordInfo != null && levelInfo.BattleRecordInfo.CharInfos != null && levelInfo.BattleRecordInfo.CharInfos.Count > 0;
		int num = ((levelInfo.BattleRecordInfo != null && levelInfo.BattleRecordInfo.CompleteAchIds != null) ? levelInfo.BattleRecordInfo.CompleteAchIds.Count : 0);
		m_missionCountText.SetTextSafely((!flag) ? configDataRelicBattleLevelInfo.BattleAchievement.Count : num);
		CommonUIStateController lockStateCtrl = m_lockStateCtrl;
		string p3;
		if (flag)
		{
			p3 = (flag2 ? "Normal" : "Gray");
		}
		else
		{
			p3 = "GrayAndLock";
		}
		lockStateCtrl.SetToUIStateExtra(p3);
		if (flag2)
		{
			int relicCharId = levelInfo.BattleRecordInfo.RelicCharId;
			m_image.sprite = UIUtility.GetHeadIconWithSkin(relicCharId, p2: false);
		}
		if (m_redPointComp != null)
		{
			m_redPointComp._0024oPb(0, p2.ToString());
			m_redPointComp._0024nPb();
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
