using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataAchievementTagGroupUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagState;

	[AutoBind("./Refuse", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_removeBtn;

	[AutoBind("./NameTagDummy/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImg;

	[AutoBind("./NameTagDummy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	public int TagId { get; private set; }

	public bool IsSettingMode { get; private set; }

	public Action<int> ActionOnRemoveBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_removeBtn.AddClickListener(OnRemoveBtnClick);
	}

	public void UpdateInfo(int _1, bool _1)
	{
		TagId = _1;
		IsSettingMode = _1;
		if (_1 <= 0)
		{
			m_tagState.SetToUIStateExtra("Empty");
			return;
		}
		ConfigDataPeakArenaAchieveTagInfo configDataPeakArenaAchieveTagInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaAchieveTagInfo(_1);
		if (!string.IsNullOrEmpty(configDataPeakArenaAchieveTagInfo.TagImage))
		{
			m_tagImg.SetSpriteSafely(AssetUtility.GetSprite(configDataPeakArenaAchieveTagInfo.TagImage));
		}
		m_tagText.SetTextSafely(configDataPeakArenaAchieveTagInfo.TagContent);
		m_tagText.SetOutlinesColor(configDataPeakArenaAchieveTagInfo.OutlineColor);
		m_tagState.SetToUIStateExtra(_1 ? "Refuse" : "Common");
	}

	private void OnRemoveBtnClick()
	{
		ActionOnRemoveBtnClick?.Invoke(TagId);
	}
}
