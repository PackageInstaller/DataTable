using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataAchievementTagUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ItemDummy/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImg;

	[AutoBind("./ItemDummy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	[AutoBind("./Show", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_showingGo;

	[AutoBind("./Draw", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedGo;

	public int TagId { get; private set; }

	public bool IsSelected { get; private set; }

	public Action<int> ActionOnBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(OnBtnClick);
	}

	public void UpdateInfo(int p1, bool p2)
	{
		TagId = p1;
		IsSelected = p2;
		ConfigDataPeakArenaAchieveTagInfo configDataPeakArenaAchieveTagInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaAchieveTagInfo(p1);
		if (!string.IsNullOrEmpty(configDataPeakArenaAchieveTagInfo.TagImage))
		{
			m_tagImg.SetSpriteSafely(AssetUtility.GetSprite(configDataPeakArenaAchieveTagInfo.TagImage));
		}
		m_tagText.SetTextSafely(configDataPeakArenaAchieveTagInfo.TagContent);
		m_tagText.SetOutlinesColor(configDataPeakArenaAchieveTagInfo.OutlineColor);
		m_showingGo.SetActiveSafely(p2);
		m_selectedGo.SetActiveSafely(p2);
	}

	private void OnBtnClick()
	{
		ActionOnBtnClick?.Invoke(TagId);
	}
}
