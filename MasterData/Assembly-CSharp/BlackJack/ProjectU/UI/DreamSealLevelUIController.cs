using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealLevelUIController : UIControllerBase
{
	private List<DreamSealLevelItemCtrl> m_LvItemLst = new List<DreamSealLevelItemCtrl>();

	private ConfigDataHalloweenLevelGroup GroupCfg;

	public DreamSealUIController m_mainCtrl;

	private bool LevelStarting;

	[AutoBind("./ListView/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_LvItemObj1;

	[AutoBind("./ListView/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_LvItemObj2;

	[AutoBind("./ListView/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_LvItemObj3;

	[AutoBind("./ListView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Content;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOverview;

	[AutoBind("./PatternGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_LvItemLst.Add(GameObjectUtility.AddControllerToGameObject<DreamSealLevelItemCtrl>(m_LvItemObj1));
		m_LvItemLst.Add(GameObjectUtility.AddControllerToGameObject<DreamSealLevelItemCtrl>(m_LvItemObj2));
		m_LvItemLst.Add(GameObjectUtility.AddControllerToGameObject<DreamSealLevelItemCtrl>(m_LvItemObj3));
	}

	public void Show(ConfigDataHalloweenLevelGroup _1)
	{
		Dictionary<int, ConfigDataHalloweenLevel> allConfigDataHalloweenLevel = ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevel();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHalloweenLevel> lv in allConfigDataHalloweenLevel)
		{
			if (num >= m_LvItemLst.Count)
			{
				break;
			}
			if (lv.Value.GroupId == _1.ID)
			{
				DreamSealLevelItemCtrl dreamSealLevelItemCtrl = m_LvItemLst.get_Item(num);
				dreamSealLevelItemCtrl.ShowLevel(_1, lv.Value);
				dreamSealLevelItemCtrl.OnClick = () =>
				{
					StartLevel(lv.Value);
				};
				num++;
			}
		}
		GroupCfg = _1;
		m_txtTitle.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DreamSealTitle) + _1.Name;
		LevelStarting = false;
	}

	private void StartLevel(ConfigDataHalloweenLevel _1)
	{
		if (LevelStarting)
		{
			return;
		}
		if (PlayerContext.GamePlayer._0024uxd().Contains(_1.ID))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DreamSealReplay), () =>
			{
				new DreamSealStartBattleNetTask(_1.ID).Start();
			}, () =>
			{
			});
			return;
		}
		if (PlayerContext.GamePlayer._0024Qtd(_1.NeedItemId, ItemType.ItemType_Material) <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HalloweenTicket));
			return;
		}
		LevelStarting = true;
		m_mainCtrl.m_fusfxCtrl.ShowLevel(GroupCfg, _1, () =>
		{
			new DreamSealStartBattleNetTask(_1.ID).Start();
			LevelStarting = false;
		});
	}
}
