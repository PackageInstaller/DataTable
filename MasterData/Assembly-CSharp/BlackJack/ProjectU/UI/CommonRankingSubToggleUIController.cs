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

	public void UpdateItem(RankingListType _1, int _1 = 0)
	{
		m_type = _1;
		m_param = _1;
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		string text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024MGb(configDataRankingListInfo.NameStrKey) : string.Empty);
		m_toggleNameText.text = text;
		m_toggleSelectedNameText.text = text;
	}

	private void OnToggleSelect(bool _1)
	{
		if (_1 && EventOnToggleClick != null)
		{
			EventOnToggleClick(m_type, m_param);
		}
	}
}
