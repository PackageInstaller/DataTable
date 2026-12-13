using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyItemPartUIController : UIControllerBase
{
	private BadgeType m_type;

	private int m_missionId;

	private List<BagItem> m_temBagItems = new List<BagItem>();

	private Action<BadgeType, int, Vector3> m_onItemBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Name", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void Init()
	{
		m_button.OnClick.AddListener(OnItemBtnClick);
	}

	public void UpdateView(BadgeType _1, int _1, Action<BadgeType, int, Vector3> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_type = _1;
		m_missionId = _1;
		m_onItemBtnClick = _1;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (null != m_nameTxt)
		{
			m_nameTxt.text = ((configDataMissionInfo != null) ? ConfigDataUtils._0024kGb(configDataMissionInfo.TitleStrKey) : string.Empty);
		}
		m_temBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataMissionInfo?.DropReward ?? 0, m_temBagItems);
		m_icon.SetActiveSafely(m_temBagItems.Count > 0);
		if (m_temBagItems.Count > 0)
		{
			if (m_temBagItems.get_Item(0).ItemConfig.FunType == ItemFunType.ItemFunType_AddTitle)
			{
				m_icon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/Licheng_29.png@Licheng_29");
			}
			else
			{
				m_icon.sprite = AssetUtility.GetSprite(m_temBagItems.get_Item(0).ItemConfig.ItemIcon);
			}
		}
		if (null != m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra(projectUPlayerContext.GamePlayer._0024ZRD(_1) ? "Got" : "Normal");
		}
	}

	private void OnItemBtnClick()
	{
		if (m_onItemBtnClick != null)
		{
			m_onItemBtnClick(m_type, m_missionId, m_icon.transform.position);
		}
	}
}
