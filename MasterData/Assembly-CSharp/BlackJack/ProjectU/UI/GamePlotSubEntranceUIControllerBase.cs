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
			int  = 0;
			int _2 = 0;
			GameStaticVar.gamePlayer._0024WcD(CatalogInfoId, out , out _2);
			if ( != 0)
			{
				return (float)_2 / (float);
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

	public virtual void FillEntryInfo(int _1)
	{
		m_catalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
		if (m_catalogInfo != null)
		{
			CatalogInfoId = (m_catalogInfo.ItemIds.Any() ? m_catalogInfo.ItemIds.get_Item(0) : _1);
			UpdateProgress();
		}
	}

	public virtual void SetActive(bool _1)
	{
		gameObject.SetActive(_1);
	}

	public virtual void UpdateProgress()
	{
	}
}
