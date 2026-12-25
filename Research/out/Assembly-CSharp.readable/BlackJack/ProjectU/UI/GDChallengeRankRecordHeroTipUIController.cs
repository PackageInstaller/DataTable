using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeRankRecordHeroTipUIController : UIControllerBase
{
	public Action ActionOnBGBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Tip1/BG/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroHeadImg;

	[AutoBind("./Tip1/PropertyImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./Tip1/Text/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgBtn.AddClickListener(OnBGBtnClick);
	}

	public void ShowUI(int p1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		m_heroHeadImg.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
		m_heroName.SetTextSafely(configDataCharacterInfo.Name);
		m_heroDesc.SetTextSafely(configDataCharacterInfo.CharacterDesc);
	}

	public void CloseUI(Action p1 = null)
	{
		m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	private void OnBGBtnClick()
	{
		ActionOnBGBtnClick?.Invoke();
	}
}
