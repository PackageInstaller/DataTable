using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntranceUIControllerBase : UIControllerBase
{
	public Action<int> ActionOnSubEntryClick;

	protected ConfigDataStorySumCatalogInfo m_catalogInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_entryBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	public float CurrentProgress
	{
		get
		{
			int p = 0;
			int p2 = 0;
			GameStaticVar.gamePlayer._0024YdD(CatalogInfoId, out p, out p2);
			if (p != 0)
			{
				return (float)p2 / (float)p;
			}
			return 0f;
		}
	}

	public int CatalogInfoId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_entryBtn.AddClickListener(() =>
		{
			ActionOnSubEntryClick?.Invoke(CatalogInfoId);
		});
	}

	public virtual void FillEntryInfo(int p1)
	{
		m_catalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(p1);
		if (m_catalogInfo != null)
		{
			CatalogInfoId = (m_catalogInfo.ItemIds.Any() ? m_catalogInfo.ItemIds.get_Item(0) : p1);
			UpdateProgress();
		}
	}

	public virtual void SetActive(bool p1)
	{
		gameObject.SetActive(p1);
	}

	public virtual void UpdateProgress()
	{
	}
}
