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

	public void ShowLevel(ConfigDataHalloweenLevelGroup _1, ConfigDataHalloweenLevel _1, Action _1)
	{
		m_uiStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			_1();
		});
		m_Imageicon.sprite = AssetUtility.GetSprite(_1.Icon);
		m_txtTitleName.text = _1.Name;
		m_txtTagName.text = _1.LevelTag;
	}
}
