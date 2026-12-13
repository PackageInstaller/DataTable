using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BufDescInternalUIController : UIControllerBase
{
	public int m_bufId;

	[AutoBind("./DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_descText;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_skillNameText;

	[AutoBind("./InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_infoText;

	[AutoBind("./InfoGroup/Dispersed/DispersedText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_dispersedText;

	[AutoBind("./InfoGroup/Spread/SpreadText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_spreadText;

	[AutoBind("./InfoGroup/Steal/StealText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_stealText;

	public void ShowView(int _1)
	{
		m_bufId = _1;
		gameObject.SetActiveSafely(_1: true);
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
		m_skillNameText.SetTextSafely(ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey));
		m_descText.SetTextSafely(ConfigDataUtils._0024MGb(configDataActorBufInfo.BuffDescStrKey));
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9);
		if (configDataActorBufInfo.Categories.Count != 0)
		{
			foreach (BufCategory category in configDataActorBufInfo.Categories)
			{
				switch (category)
				{
				case BufCategory.BufCategory_Enhance:
					text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip1);
					goto end_IL_009b;
				case BufCategory.BufCategory_Weak:
					text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip2);
					goto end_IL_009b;
				}
				continue;
				end_IL_009b:
				break;
			}
		}
		if (configDataActorBufInfo.OtherBuffFlag)
		{
			m_infoText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9));
			m_dispersedText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4));
			m_spreadText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6));
			m_stealText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8));
		}
		else
		{
			m_infoText.SetTextSafely(text);
			m_dispersedText.SetTextSafely(configDataActorBufInfo.CanBeDispersed ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip3) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4));
			m_spreadText.SetTextSafely(configDataActorBufInfo.CanSpread ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip5) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6));
			m_stealText.SetTextSafely(configDataActorBufInfo.CanSteal ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip7) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
