using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultChallengeRefreshTeamUIController : UIControllerBase
{
	private List<BattleResultChallengeRefreshActorUIController> m_itemCtrlList = new List<BattleResultChallengeRefreshActorUIController>();

	[AutoBind("./CharImagePrefab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_charImagePrefab;

	[AutoBind("./Dummy0", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy0;

	[AutoBind("./Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy1;

	[AutoBind("./Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy2;

	[AutoBind("./Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy3;

	[AutoBind("./Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy4;

	[AutoBind("./RoundsValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_roundsValueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject item2 in new List<GameObject> { m_dummy0, m_dummy1, m_dummy2, m_dummy3, m_dummy4 })
		{
			if (!(item2 == null))
			{
				GameObject gameObject = Object.Instantiate(m_charImagePrefab, item2.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				BattleResultChallengeRefreshActorUIController item = GameObjectUtility.AddControllerToGameObject<BattleResultChallengeRefreshActorUIController>(gameObject);
				m_itemCtrlList.Add(item);
			}
		}
		m_charImagePrefab.SetActive(value: false);
	}

	public void UpdateView(List<int> p1, int p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			m_itemCtrlList.get_Item(i).UpdateView(p1.get_Item(i));
			m_itemCtrlList.get_Item(i).SetActiveSafely(p2: true);
		}
		for (int j = p1.Count; j < m_itemCtrlList.Count; j++)
		{
			m_itemCtrlList.get_Item(j).SetActiveSafely(p2: false);
		}
		m_roundsValueText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziEndTurn), p2);
	}
}
