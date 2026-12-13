using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeItemUIController : UIControllerBase
{
	private int m_levelId;

	private List<CommonItemIconUIController> m_rewardList = new List<CommonItemIconUIController>();

	[AutoBind("./Detail/ButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Detail/SaoButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Detail/BG/Title/Title", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/BG/Title/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/BorderImage/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Detail/BG/Title/BGImages/TipImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	public event Action<int> EventOnBattleButtonClick;

	public event Action<int> EventOnSweepButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		PrefabControllerCreater.CreateAllControllers(asset);
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			GameObjectInstanteUtil.Instantiate(asset, child.transform).GetComponent<CommonItemIconUIController>();
		}
	}

	public void Init()
	{
		m_battleButton.onClick.RemoveListener(OnBattleButtonClick);
		m_battleButton.onClick.AddListener(OnBattleButtonClick);
		m_sweepButton.onClick.RemoveListener(OnSweepButtonClick);
		m_sweepButton.onClick.AddListener(OnSweepButtonClick);
		m_rewardList.Clear();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			CommonItemIconUIController componentInChildren = child.GetComponentInChildren<CommonItemIconUIController>();
			if (componentInChildren != null)
			{
				componentInChildren.RegisterDefaultItemClick();
				m_rewardList.Add(componentInChildren);
			}
		}
	}

	public void UpdateItem(int _1)
	{
		m_levelId = _1;
		bool flag = GameStaticVar.gamePlayer._0024uFe(m_levelId, out var _2);
		if (!flag && (_2 == 12909 || _2 == 12910 || _2 == 2005))
		{
			flag = true;
		}
		m_sweepButton.SetActiveSafely(flag);
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(m_levelId);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(flag ? configDataYunShanRepeatInfo.DropId : configDataYunShanRepeatInfo.FirstDropId, list);
		foreach (CommonItemIconUIController reward in m_rewardList)
		{
			reward.SetActiveSafely(_1: false);
		}
		foreach (ItemInfo item in list)
		{
			int num = list.IndexOf(item);
			if (num < m_rewardList.Count)
			{
				m_rewardList.get_Item(num).SetActiveSafely(_1: true);
				m_rewardList.get_Item(num).SetItemInfo(item);
			}
		}
		m_nameText.text = ConfigDataUtils._0024MGb(configDataYunShanRepeatInfo.NameStrKey);
		m_levelText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip1), configDataYunShanRepeatInfo.Level);
		m_energyText.text = (flag ? configDataYunShanRepeatInfo.UseEnergy.ToString() : configDataYunShanRepeatInfo.FirstUseEnergy.ToString());
		m_titleStateCtrl.SetToUIStateExtra("Repeat");
	}

	private void OnBattleButtonClick()
	{
		if (EventOnBattleButtonClick != null)
		{
			EventOnBattleButtonClick(m_levelId);
		}
	}

	private void OnSweepButtonClick()
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(m_levelId);
		}
	}
}
