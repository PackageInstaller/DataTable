using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonRankingSubToggleUIController : UIControllerBase
{
	private RankingListType m_type;

	private int m_param;

	[AutoBind("./TextItemSelacted", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleSelectedNameText;

	[AutoBind("./TextItem", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle;

	public event Action<RankingListType, int> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggle.onValueChanged.RemoveAllListeners();
		m_toggle.onValueChanged.AddListener(OnToggleSelect);
	}

	public void UpdateItem(RankingListType p1, int p2 = 0)
	{
		m_type = p1;
		m_param = p2;
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		string text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024Shb(configDataRankingListInfo.NameStrKey) : string.Empty);
		m_toggleNameText.text = text;
		m_toggleSelectedNameText.text = text;
	}

	private void OnToggleSelect(bool p1)
	{
		if (p1 && EventOnToggleClick != null)
		{
			EventOnToggleClick(m_type, m_param);
		}
	}
}
