using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RecCombineGroupUIController : UIControllerBase
{
	public Action<int> ActionOnSelectGroup;

	private GameObject[] m_recItems;

	[AutoBind("./LineupType", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_patternState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItem1;

	[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItem2;

	[AutoBind("./Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItem3;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selctImg;

	public int RecGroupId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectBtn.AddClickListener(OnRecGroupClick);
		m_recItems = new GameObject[3] { m_recItem1, m_recItem2, m_recItem3 };
	}

	public void UpdateRecGroup(int p1)
	{
		ConfigDataRecommendCombineInfo configDataRecommendCombineInfo = ConfigDataLoader.Instance.GetConfigDataRecommendCombineInfo(p1);
		if (configDataRecommendCombineInfo == null)
		{
			Debug.LogError("recGroupInfo == null: " + p1);
			return;
		}
		RecGroupId = p1;
		for (int i = 0; i < m_recItems.Length; i++)
		{
			GameObject p2 = m_recItems[i];
			int p3 = configDataRecommendCombineInfo.RecHeroList.ElementAtOrDefault(i);
			GameObjectUtility.AddControllerToGameObject<RecCombineItemUIController>(p2).UpdateItem(p3);
		}
		m_patternState.SetToUIStateExtra(configDataRecommendCombineInfo.RecTypeState);
	}

	public void UpdateSelectState(bool p1)
	{
		m_selctImg.SetActiveSafely(p1);
	}

	private void OnRecGroupClick()
	{
		if (ActionOnSelectGroup != null)
		{
			ActionOnSelectGroup(RecGroupId);
		}
	}
}
