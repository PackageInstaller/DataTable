using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorShareUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public List<FillColorShareItemUI> m_sharePictureUis;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/SharePictureGroup/SharePicture1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sharePicture1;

	[AutoBind("./Root/SharePictureGroup/SharePicture2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sharePicture2;

	[AutoBind("./Root/SharePictureGroup/SharePicture3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sharePicture3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_sharePictureUis = new List<FillColorShareItemUI>();
		m_sharePictureUis.Add(GameObjectUtility.AddControllerToGameObject<FillColorShareItemUI>(m_sharePicture1));
		m_sharePictureUis.Add(GameObjectUtility.AddControllerToGameObject<FillColorShareItemUI>(m_sharePicture2));
		m_sharePictureUis.Add(GameObjectUtility.AddControllerToGameObject<FillColorShareItemUI>(m_sharePicture3));
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		Debug.Log("RefreshUI");
		RefreshSharePictureUI();
	}

	private void RefreshSharePictureUI()
	{
		for (int i = 0; i < m_sharePictureUis.Count; i++)
		{
			m_sharePictureUis.get_Item(i).RefreshUI(i + 1);
		}
	}
}
