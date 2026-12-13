using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyBigItemUIController : UIControllerBase
{
	private GameObjectPool<TianDiJourneyTrophyItemPartUIController> m_itemPool;

	private List<BagItem> m_temBagItems = new List<BagItem>();

	private BadgeType m_type;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_percent;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progress;

	[AutoBind("./ImagePrize", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_prize;

	[AutoBind("./ImagePrize", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_clickBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new GameObjectPool<TianDiJourneyTrophyItemPartUIController>();
		GameObject gameObject = m_itemParent.GetChild(0).gameObject;
		m_itemPool.Setup(gameObject, m_itemParent.gameObject);
		gameObject.SetActiveSafely(_1: false);
	}

	public void SetButtonListener(Action<BadgeType> _1)
	{
		if (!(null != m_clickBtn))
		{
			return;
		}
		m_clickBtn.AddClickListener(() =>
		{
			if (_1 != null)
			{
				_1(m_type);
			}
		});
	}

	public void UpdateView(BadgeType _1, int _1, Action<BadgeType, int, Vector3> _1)
	{
		m_type = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_itemParent.childCount < 1 || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		m_name.text = GetSubTypeName(_1);
		ConfigDataMissionSetInfo configDataMissionSetInfo = ConfigDataLoader.Instance.GetConfigDataMissionSetInfo(_1);
		bool _2 = false;
		int num = -1;
		m_prize.sprite = AssetUtility.GetSprite(DefaultPrizePath());
		m_itemPool.Deactive();
		for (int i = 0; i < configDataMissionSetInfo.MissionList.Count; i++)
		{
			m_itemPool.Allocate(out _2).UpdateView(_1, configDataMissionSetInfo.MissionList.get_Item(i), _1);
			if (projectUPlayerContext.GamePlayer._0024rxD(configDataMissionSetInfo.MissionList.get_Item(i)))
			{
				num = i;
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(i));
				m_temBagItems.Clear();
				CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataMissionInfo?.DropReward ?? 0, m_temBagItems);
				if (m_temBagItems.Count > 0 && m_temBagItems.get_Item(0).ItemConfig.FunType == ItemFunType.ItemFunType_AddPrize)
				{
					m_prize.sprite = AssetUtility.GetSprite(m_temBagItems.get_Item(0).ItemConfig.ItemIcon);
				}
			}
		}
		float num2 = (float)(num + 1) * 1f / (float)configDataMissionSetInfo.MissionList.Count;
		float num3 = 0f;
		if (num < configDataMissionSetInfo.MissionList.Count - 1)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ((num >= 0) ? ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(num)) : null);
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(configDataMissionSetInfo.MissionList.get_Item(num + 1));
			int num4 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(num + 1))?._0024tjb(0) ?? 1;
			int num5 = iLBGamePlayerProcessingMissionBase?._0024THe() ?? 1;
			if (configDataMissionInfo2 != null)
			{
				if (num5 < configDataMissionInfo2._0024tjb(0) || num4 < configDataMissionInfo2._0024tjb(0))
				{
					Debug.LogError("历程奖杯界面，总任务条件不是递增 ID=" + configDataMissionSetInfo.MissionList.get_Item(num + 1));
				}
				else
				{
					num5 -= configDataMissionInfo2._0024tjb(0);
					num4 -= configDataMissionInfo2._0024tjb(0);
				}
			}
			num3 = (float)num5 * 1f / (float)configDataMissionSetInfo.MissionList.Count / (float)num4;
		}
		m_progress.fillAmount = num2 + num3 * 0.9f;
		int num6 = 0;
		int index = configDataMissionSetInfo.MissionList.Count - 1;
		bool flag = projectUPlayerContext.GamePlayer._0024rxD(configDataMissionSetInfo.MissionList.get_Item(index));
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = projectUPlayerContext.GamePlayer._0024mxD(configDataMissionSetInfo.MissionList.get_Item(index));
		int num7 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(index))?._0024tjb(0) ?? 1;
		if (flag)
		{
			num6 = num7;
		}
		else if (iLBGamePlayerProcessingMissionBase2 != null)
		{
			num6 = Mathf.Min(iLBGamePlayerProcessingMissionBase2._0024THe(), num7);
		}
		m_percent.text = $"{(float)num6 * 100f / (float)num7:0.#}%";
	}

	private string GetSubTypeName(BadgeType _1)
	{
		ConfigDataBadgeTypeInfo trophyConfigInfo = TianDiJourneyTrophyUITask.GetTrophyConfigInfo();
		return _1 switch
		{
			BadgeType.BadgeType_Campaign => ConfigDataUtils._0024MGb(trophyConfigInfo.CampaignNameStrKey), 
			BadgeType.BadgeType_GrowUp => ConfigDataUtils._0024MGb(trophyConfigInfo.GrowNameStrKey), 
			BadgeType.BadgeType_Arena => ConfigDataUtils._0024MGb(trophyConfigInfo.ArenaNameStrKey), 
			BadgeType.BadgeType_Collection => ConfigDataUtils._0024MGb(trophyConfigInfo.CollectionNameStrKey), 
			BadgeType.BadgeType_Activity => ConfigDataUtils._0024MGb(trophyConfigInfo.ActivityNameStrKey), 
			_ => string.Empty, 
		};
	}

	private string DefaultPrizePath()
	{
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/NoTag/Jiangbei_04.png@Jiangbei_04";
	}
}
