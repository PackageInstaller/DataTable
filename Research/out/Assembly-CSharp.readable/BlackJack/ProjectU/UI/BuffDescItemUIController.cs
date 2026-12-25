using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuffDescItemUIController : SKillDescItemBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bufMainRoot;

	[AutoBind("./MainRoot/TopActorInfo/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillNameText;

	[AutoBind("./MainRoot/PropertyGroup/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText1;

	[AutoBind("./MainRoot/PropertyGroup/InfoGroup/Dissolve/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText2;

	[AutoBind("./MainRoot/PropertyGroup/InfoGroup/Spread/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText3;

	[AutoBind("./MainRoot/PropertyGroup/InfoGroup/Steal/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText4;

	[AutoBind("./MainRoot/PropertyGroup/ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnClickQuitButton);
	}

	public static BuffDescItemUIController Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/BuffDetailRoot.prefab"), p1));
	}

	public void Close()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public void UpdateAndShow(int p1)
	{
		m_mainStateCtrl.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		if (configDataActorBufInfo == null)
		{
			return;
		}
		m_skillNameText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
		if (configDataActorBufInfo.OtherBuffFlag)
		{
			m_infoText1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip9);
			m_infoText2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip4);
			m_infoText3.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip6);
			m_infoText4.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip8);
		}
		else
		{
			if (configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Enhance))
			{
				m_infoText1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip1);
			}
			else if (configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Weak))
			{
				m_infoText1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip2);
			}
			else
			{
				m_infoText1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip9);
			}
			if (configDataActorBufInfo.CanBeDispersed)
			{
				m_infoText2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip3);
			}
			else
			{
				m_infoText2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip4);
			}
			if (configDataActorBufInfo.CanSpread)
			{
				m_infoText3.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip5);
			}
			else
			{
				m_infoText3.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip6);
			}
			if (configDataActorBufInfo.CanSteal)
			{
				m_infoText4.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip7);
			}
			else
			{
				m_infoText4.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip8);
			}
		}
		m_text.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
	}

	private void OnClickQuitButton(UIControllerBase p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_mainStateCtrl.SetActiveSafely(p2: false);
		});
	}
}
