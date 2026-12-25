using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealSfxItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./FuItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_Imageicon;

	[AutoBind("./FuItem/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitleName;

	[AutoBind("./FuItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTagName;

	public void ShowLevel(ConfigDataHalloweenLevelGroup p1, ConfigDataHalloweenLevel p2, Action p3)
	{
		m_uiStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			p3();
		});
		m_Imageicon.sprite = AssetUtility.GetSprite(p2.Icon);
		m_txtTitleName.text = p1.Name;
		m_txtTagName.text = p2.LevelTag;
	}
}
