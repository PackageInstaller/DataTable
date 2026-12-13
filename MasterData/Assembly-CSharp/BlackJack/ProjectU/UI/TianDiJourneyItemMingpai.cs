using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemMingpai : TianDiJourneyUIDetailItemBase
{
	private TianDiJourneyMilestoneItem_Collect m_collectData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./NameTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_gotIndex;

	[AutoBind("./NameBorderImage", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameBorderDummy;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnBtnClick);
	}

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = (m_collectData = _1 as TianDiJourneyMilestoneItem_Collect);
		m_gotIndex.text = tianDiJourneyMilestoneItem_Collect.CollectCount.ToString();
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai)
		{
			ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
			ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1.KeyId);
			if (configDataNameplateInfo == null)
			{
				Debug.LogError("TianDiJourneyItemMingpai petCnf is null " + _1.KeyId);
				return;
			}
			UIUtility.SetPlayerNameplate(m_nameBorderDummy, _1.KeyId);
			m_nameText.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataNameplateInfo.NameStrKey));
		}
	}

	private void OnBtnClick()
	{
		if (m_collectData != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Item, m_collectData.KeyId, gameObject);
		}
	}
}
