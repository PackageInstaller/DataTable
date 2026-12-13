using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SweepRewardPartUIController : UIControllerBase
{
	public GameObjectPool m_poolSweep;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepRewardSlotRoot;

	[AutoBind("./ItemGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepRewardSlot;

	[AutoBind("./RewardTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_partIndexTitle;

	[AutoBind("./DesccriptionGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expAddText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_poolSweep = m_sweepRewardSlotRoot.GetOrAddComponent<GameObjectPool>();
		m_poolSweep.Init(m_sweepRewardSlot, OnItemInit, null, null);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		SweepRewardItemUICtrl sweepRewardItemUICtrl = GameObjectUtility.AddControllerToGameObject<SweepRewardItemUICtrl>(_1.obj);
		sweepRewardItemUICtrl.Init();
		_1.AddComponent(sweepRewardItemUICtrl);
	}

	public void UpdateRewardItemsInfo(List<SweepRewardItem> _1, int _1, int _1)
	{
		string text = string.Format(StringTableId.StringTableId_BatchSweepIndexTitle.GetString(), UIUtility.GetChineseNumbers(_1));
		m_partIndexTitle.SetTextSafely(text);
		m_expAddText.SetTextSafely(" +" + _1);
		m_poolSweep.ReleaseAll();
		foreach (SweepRewardItem item in _1)
		{
			m_poolSweep.FetchComponent<SweepRewardItemUICtrl>().UpdateItemInfo(item.RewardBagItem, item.RewardState, item.HighlightCount);
		}
	}
}
