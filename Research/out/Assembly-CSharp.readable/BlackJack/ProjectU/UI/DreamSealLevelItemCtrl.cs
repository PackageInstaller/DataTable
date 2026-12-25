using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealLevelItemCtrl : UIControllerBase
{
	public Action OnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_Imageicon;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitleName;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTagName;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selButton.OnClick.AddListener(OnSel);
	}

	public void OnSel()
	{
		if (OnClick != null)
		{
			OnClick();
		}
	}

	public void ShowLevel(ConfigDataHalloweenLevelGroup p1, ConfigDataHalloweenLevel p2)
	{
		if (PlayerContext.GamePlayer._0024wyd().Contains(p2.ID))
		{
			m_uiStateCtrl.SetToUIStateExtra("BurnOut");
		}
		else if (PlayerContext.GamePlayer._0024Sud(p2.NeedItemId, ItemType.ItemType_Material) <= 0)
		{
			m_uiStateCtrl.SetToUIStateExtra("Gray");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("Yellow");
		}
		m_Imageicon.sprite = AssetUtility.GetSprite(p2.Icon);
		m_txtTitleName.text = p1.Name;
		m_txtTagName.text = p2.LevelTag;
	}
}
