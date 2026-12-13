using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameCommentItemUIController : ScrollItemBaseUIController
{
	public Action<int> EventOnLikeClick;

	private int m_commentId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemState;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bgImage;

	[AutoBind("./HeadGroup/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./RightGroup/TipButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tipButton;

	[AutoBind("./RightGroup/Done/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_doneValueText;

	public void UpdateItem(SimulationGameCommentData _1, int _1)
	{
		m_commentId = _1.CommentId;
		ConfigDataSimulationGameCommentInfo conf = _1.Conf;
		if (conf != null)
		{
			if (conf.CharId > 0)
			{
				string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(conf.CharId);
				m_headIconImage.SetSpriteSafely(AssetUtility.GetSprite(playerSmallHeadIconImageName));
			}
			m_nameText.SetTextSafely(conf.Name);
			m_descText.SetTextSafely(conf.Desc);
			m_doneValueText.SetTextSafely(conf.RewardInCome);
			if (m_bgImage != null)
			{
				m_bgImage.SetActiveSafely(_1 % 2 == 0);
			}
			m_itemState?.SetToUIStateExtra(_1.IsLiked ? "Done" : "Tip");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_tipButton != null)
		{
			m_tipButton.onClick.AddListener(OnTipButtonClick);
		}
	}

	private void OnTipButtonClick()
	{
		if (m_commentId > 0)
		{
			EventOnLikeClick?.Invoke(m_commentId);
		}
	}
}
