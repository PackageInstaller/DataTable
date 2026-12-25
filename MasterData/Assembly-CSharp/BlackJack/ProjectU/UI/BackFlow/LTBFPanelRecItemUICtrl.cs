using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelRecItemUICtrl : UIControllerBase
{
	public Action<LTBFPanelRecItemUICtrl> ActionOnRecItemChange;

	private BackFlowRecommendItemInfo m_recItemInfo;

	private readonly Dictionary<BackFlowRecommendType, string> m_recTypeStateMapping = new Dictionary<BackFlowRecommendType, string>
	{
		{
			BackFlowRecommendType.BackFlowRecommendType_Power,
			"Orange"
		},
		{
			BackFlowRecommendType.BackFlowRecommendType_Resource,
			"Green"
		}
	};

	private GameObjectPool<RecIconController> m_itemPool = new GameObjectPool<RecIconController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recTypeState;

	[AutoBind("./ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recItemChangeBtn;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItemPrefabRoot;

	[AutoBind("./RewardGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItemPrefab;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recItemTitle;

	[AutoBind("./TypeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recItemSubTitle;

	[AutoBind("./DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recItemDesc;

	public BackFlowRecommendItemInfo RecItemInfo => m_recItemInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recItemChangeBtn.AddClickListener(OnRecItemChangeClick);
		m_itemPool.Setup(m_recItemPrefab, m_recItemPrefabRoot);
		m_recItemPrefab.SetActiveSafely(p2: false);
	}

	public virtual void UpdateRecItemInfo(BackFlowRecommendItemInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("recItemInfo is null!");
			return;
		}
		ConfigDataBackFlowRecommendItemInfo recConfigInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(p1.Id);
		if (recConfigInfo == null || !m_recTypeStateMapping.TryGetValue(recConfigInfo.Type, out var value))
		{
			Debug.Log("StateName not found:" + p1.Id);
			return;
		}
		m_recTypeState.SetToUIStateExtra(value, p2: false, p3: true, (bool flag) =>
		{
			m_recItemTitle.SetTextSafely(ConfigDataUtils._0024Shb(recConfigInfo.TitleStrKey));
			m_recItemSubTitle.SetTextSafely(ConfigDataUtils._0024Shb(recConfigInfo.SubTitleStrKey));
			m_recItemDesc.SetTextSafely(ConfigDataUtils._0024Shb(recConfigInfo.DescriptionStrKey));
		});
		m_itemPool.Deactive();
		if (p1 is BackFlowRecommendPowerItemInfo)
		{
			foreach (int characterId in ((BackFlowRecommendPowerItemInfo)p1).CharacterIds)
			{
				m_itemPool.Allocate().ShowHeroIcon(characterId, recConfigInfo.ID);
			}
		}
		else
		{
			ConfigDataBackFlowRecommendItemInfo configDataBackFlowRecommendItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(recConfigInfo.ID);
			if (configDataBackFlowRecommendItemInfo != null)
			{
				foreach (int dropItem in configDataBackFlowRecommendItemInfo.DropItems)
				{
					m_itemPool.Allocate().ShowItemIcon(dropItem);
				}
			}
		}
		m_recItemInfo = p1;
	}

	protected virtual void OnRecItemChangeClick()
	{
		if (ActionOnRecItemChange != null)
		{
			ActionOnRecItemChange(this);
		}
	}
}
