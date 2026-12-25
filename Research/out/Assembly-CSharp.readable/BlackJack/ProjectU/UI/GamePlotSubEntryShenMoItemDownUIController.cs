using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryShenMoItemDownUIController : GamePlotSubEntryShenMoDetailItemBase
{
	private ConfigDataStorySumItemInfo m_itemInfo;

	private int m_catalogId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	[AutoBind("./IconUp/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Completion/ItemCompletion/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completionProgressText;

	[AutoBind("./IconUp/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	public override int ItemInfoId => m_itemInfo?.ID ?? 0;

	public override Action<int, int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public override void UpdateView(ConfigDataStorySumItemInfo p1, int p2, int p3)
	{
		if (p1 != null)
		{
			m_itemInfo = p1;
			m_catalogId = p3;
			m_titleText.SetTextSafely(p1.Title);
			m_imageIcon.SetSpriteSafely(p1.Icon);
			RefreshRedPoint(p2);
		}
	}

	public override void UpdateProgress(float p1)
	{
		m_completionProgressText.SetTextSafely($"{Mathf.FloorToInt(p1 * 100f)}%");
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(ItemInfoId, m_catalogId);
	}

	private void RefreshRedPoint(int p1)
	{
		if (m_redPoint != null)
		{
			m_redPoint._0024OPb(0, p1, p3: false);
			m_redPoint._0024OPb(1, ItemInfoId, p3: false);
			m_redPoint._0024nPb();
		}
	}
}
