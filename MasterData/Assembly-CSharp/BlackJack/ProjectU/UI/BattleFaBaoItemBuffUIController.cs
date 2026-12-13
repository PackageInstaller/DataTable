using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoItemBuffUIController : UIControllerBase
{
	[AutoBind("./InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText;

	[AutoBind("./InfoGroup/Dispersed/DispersedText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_dispersedText;

	[AutoBind("./InfoGroup/Spread/SpreadText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_spreadText;

	[AutoBind("./InfoGroup/Steal/StealText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_stealText;

	[AutoBind("./DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillNameText;

	public void UpdateInfo(int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo == null)
		{
			Debug.LogError("BattleFaBaoItemBuffUIController, get conf error !!! id: " + _1);
			return;
		}
		m_skillNameText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
		m_descText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.BuffDescStrKey);
		if (configDataActorBufInfo.OtherBuffFlag)
		{
			m_infoText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9);
			m_dispersedText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4);
			m_spreadText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6);
			m_stealText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8);
		}
		else
		{
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9);
			if (configDataActorBufInfo.Categories.Count != 0)
			{
				foreach (BufCategory category in configDataActorBufInfo.Categories)
				{
					switch (category)
					{
					case BufCategory.BufCategory_Enhance:
						text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip1);
						goto end_IL_0103;
					case BufCategory.BufCategory_Weak:
						text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip2);
						goto end_IL_0103;
					}
					continue;
					end_IL_0103:
					break;
				}
			}
			m_infoText.text = text;
			m_dispersedText.text = (configDataActorBufInfo.CanBeDispersed ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip3) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4));
			m_spreadText.text = (configDataActorBufInfo.CanSpread ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip5) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6));
			m_stealText.text = (configDataActorBufInfo.CanSteal ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip7) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8));
		}
		ShowOrHidePanel(_1: true);
	}

	public void ShowOrHidePanel(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}
}
