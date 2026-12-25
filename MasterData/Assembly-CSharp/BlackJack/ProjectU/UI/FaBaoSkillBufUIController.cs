using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSkillBufUIController : UIControllerBase
{
	public int m_bufId;

	[AutoBind("./DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText;

	[AutoBind("./InfoGroup/Dispersed/DispersedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dispersedText;

	[AutoBind("./InfoGroup/Spread/SpreadText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spreadText;

	[AutoBind("./InfoGroup/Steal/StealText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stealText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public void ShowView(int p1)
	{
		m_bufId = p1;
		gameObject.SetActiveSafely(p2: true);
		m_panelState.SetToUIStateExtra("Show");
		ShowInternal();
	}

	private void ShowInternal()
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(m_bufId);
		if (configDataActorBufInfo == null)
		{
			Debug.LogError("in BufDescInternalUIController, get conf error !!!");
			return;
		}
		m_skillNameText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip9);
		if (configDataActorBufInfo.Categories.Count != 0)
		{
			foreach (BufCategory category in configDataActorBufInfo.Categories)
			{
				switch (category)
				{
				case BufCategory.BufCategory_Enhance:
					text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip1);
					goto end_IL_009b;
				case BufCategory.BufCategory_Weak:
					text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip2);
					goto end_IL_009b;
				}
				continue;
				end_IL_009b:
				break;
			}
		}
		if (configDataActorBufInfo.OtherBuffFlag)
		{
			m_infoText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip9);
			m_dispersedText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip4);
			m_spreadText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip6);
			m_stealText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip8);
		}
		else
		{
			m_infoText.text = text;
			m_dispersedText.text = (configDataActorBufInfo.CanBeDispersed ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip3) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip4));
			m_spreadText.text = (configDataActorBufInfo.CanSpread ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip5) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip6));
			m_stealText.text = (configDataActorBufInfo.CanSteal ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip7) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BufDescTip8));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
