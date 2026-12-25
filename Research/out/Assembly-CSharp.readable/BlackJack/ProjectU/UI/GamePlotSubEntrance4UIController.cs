using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntrance4UIController : GamePlotSubEntranceUIControllerBase
{
	[AutoBind("./Bar/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressSlide;

	[AutoBind("./Bar/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValue;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomeTag;

	public override void FillEntryInfo(int p1)
	{
		base.FillEntryInfo(p1);
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(CatalogInfoId);
		if (configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo2 = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(configDataStorySumCatalogInfo.ChildIds.get_Item(0));
			ConfigDataStorySumItemInfo configDataStorySumItemInfo = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo((configDataStorySumCatalogInfo2 != null && configDataStorySumCatalogInfo2.ItemIds.Count > 0) ? configDataStorySumCatalogInfo2.ItemIds.get_Item(0) : 0);
			if (configDataStorySumItemInfo != null)
			{
				m_bottomeTag.SetTextSafely(configDataStorySumItemInfo.SubBottomTag);
			}
		}
	}

	public override void UpdateProgress()
	{
		m_progressSlide.value = CurrentProgress;
		m_progressValue.SetTextSafely($"{Mathf.FloorToInt(CurrentProgress * 100f)}%");
	}
}
