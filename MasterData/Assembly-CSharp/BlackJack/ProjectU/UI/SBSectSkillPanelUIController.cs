using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectSkillPanelUIController : UIControllerBase
{
	[AutoBind("./InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_infoTitleStateCtrl;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./InfoGroup/Dispersed/DispersedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText2;

	[AutoBind("./InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText1;

	[AutoBind("./InfoGroup/Steal/StealText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText4;

	[AutoBind("./InfoGroup/Spread/SpreadText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText3;

	protected virtual UnderscoreLinkText DescText => null;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (DescText != null)
		{
			DescText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public virtual void UpdateSkillPanel(int _1, SkillTypeEnum _1)
	{
		m_infoTitleStateCtrl.SetToUIStateExtra("Skill");
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, m_nameText, DescText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_infoText2, m_infoText1, m_infoText4, m_infoText3);
	}

	public virtual void UpdateBuffPanel(int _1)
	{
		m_infoTitleStateCtrl.SetToUIStateExtra("Buff");
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo == null)
		{
			Debug.LogError("in BufDescInternalUIController, get conf error !!!");
			return;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
		if (DescText != null)
		{
			DescText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.BuffDescStrKey);
		}
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9);
		if (configDataActorBufInfo.Categories.Count != 0)
		{
			foreach (BufCategory category in configDataActorBufInfo.Categories)
			{
				switch (category)
				{
				case BufCategory.BufCategory_Enhance:
					text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip1);
					goto end_IL_00b7;
				case BufCategory.BufCategory_Weak:
					text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip2);
					goto end_IL_00b7;
				}
				continue;
				end_IL_00b7:
				break;
			}
		}
		if (configDataActorBufInfo.OtherBuffFlag)
		{
			m_infoText1.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip9);
			m_infoText2.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4);
			m_infoText3.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6);
			m_infoText4.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8);
		}
		else
		{
			m_infoText1.text = text;
			m_infoText2.text = (configDataActorBufInfo.CanBeDispersed ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip3) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip4));
			m_infoText3.text = (configDataActorBufInfo.CanSpread ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip5) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip6));
			m_infoText4.text = (configDataActorBufInfo.CanSteal ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip7) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_BufDescTip8));
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}
}
