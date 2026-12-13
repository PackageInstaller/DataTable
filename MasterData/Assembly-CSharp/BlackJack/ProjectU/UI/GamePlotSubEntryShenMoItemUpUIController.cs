using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryShenMoItemUpUIController : GamePlotSubEntryShenMoDetailItemBase
{
	private ConfigDataStorySumItemInfo m_itemInfo;

	private int m_catalogId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	[AutoBind("./IconUp/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./IconUp/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Completion/ItemCompletion/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completionProgressText;

	[AutoBind("./IconUp/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_smallBg;

	public override int ItemInfoId => m_itemInfo?.ID ?? 0;

	public override Action<int, int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public override void UpdateView(ConfigDataStorySumItemInfo _1, int _1, int _1)
	{
		if (_1 != null)
		{
			m_itemInfo = _1;
			m_catalogId = _1;
			m_titleText.SetTextSafely(_1.Title);
			m_smallBg.SetSpriteSafely(AssetUtility.GetSprite(_1.SubSmallBGImage));
			RefreshRedPoint(_1);
		}
	}

	public override void UpdateProgress(float _1)
	{
		m_completionProgressText.SetTextSafely($"{_1 * 100f:0.#}%");
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(ItemInfoId, m_catalogId);
	}

	private void RefreshRedPoint(int _1)
	{
		if (m_redPoint != null)
		{
			m_redPoint._0024Dpb(0, _1, _1: false);
			m_redPoint._0024Dpb(1, ItemInfoId, _1: false);
			m_redPoint._0024cpb();
		}
	}
}
