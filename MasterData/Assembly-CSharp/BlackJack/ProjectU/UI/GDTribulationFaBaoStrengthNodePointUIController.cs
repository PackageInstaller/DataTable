using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoStrengthNodePointUIController : UIControllerBase
{
	public Action<int> ActionOnNodeClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nodeState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nodeBtn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_nodeImg;

	[AutoBind("./IconImage/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nodeLevel;

	[AutoBind("./Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyGo;

	[AutoBind("./Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_upgradeCostText;

	[AutoBind("./Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_upgradeCostIcon;

	public GDTribulationFabaoStrengthType StrengthType { get; private set; }

	public int StrengthId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nodeBtn.AddClickListener(OnNodeClick);
	}

	public void UpdateNodeInfo(int _1, int _1, int _1)
	{
		StrengthId = _1;
		ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(_1);
		StrengthType = configDataGDTribulationFabaoStrengthInfo.SType;
		m_nodeImg.SetSpriteSafely(AssetUtility.GetSprite(configDataGDTribulationFabaoStrengthInfo.Icon));
		m_nodeLevel.text = _1.ToString();
		ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(StrengthId);
		if (_1 + 1 < configDataGDTribulationFabaoStrengthInfo2.LevelInfos.Count)
		{
			m_upgradeCostText.SetTextSafely(configDataGDTribulationFabaoStrengthInfo2.LevelInfos.get_Item(_1 + 1).NeedPoints);
		}
		bool flag = configDataGDTribulationFabaoStrengthInfo2.LevelInfos.Count > 0 && configDataGDTribulationFabaoStrengthInfo2.LevelInfos.get_Item(configDataGDTribulationFabaoStrengthInfo2.LevelInfos.Count - 1).Level <= _1;
		m_currencyGo.SetActiveSafely(!flag);
		if (_1 > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
			{
				m_upgradeCostIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			}
		}
		UpdateNodeState((_1 > 0) ? GDTribulationFaBaoUnlockState.Common : GDTribulationFaBaoUnlockState.Lock);
	}

	public void UpdateNodeState(GDTribulationFaBaoUnlockState _1)
	{
		m_nodeState.SetToUIStateExtra(_1.ToString());
	}

	private void OnNodeClick()
	{
		if (ActionOnNodeClick != null)
		{
			ActionOnNodeClick(StrengthId);
		}
	}
}
