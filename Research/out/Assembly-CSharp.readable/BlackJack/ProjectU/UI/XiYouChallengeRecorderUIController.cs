using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouChallengeRecorderUIController : UIControllerBase
{
	public Action<int> ActionOnSelectRecord;

	public Action<int> ActionOnRecordReview;

	public Action ActionOnCloseBtnClick;

	private GameObjectPool<XiYouChallengeRecordItemUIController> m_recordPool = new GameObjectPool<XiYouChallengeRecordItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recorderState;

	[AutoBind("./TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topState;

	[AutoBind("./TopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./TopGroup/SaveGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recordCount;

	[AutoBind("./BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordBottomTipGo;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordItemsRoot;

	[AutoBind("./ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordItemProto;

	public int SelectedRecordId
	{
		get
		{
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController = m_recordPool.GetList().FirstOrDefault((XiYouChallengeRecordItemUIController p1) => p1.isActiveAndEnabled && p1.IsSelect);
			if (!(xiYouChallengeRecordItemUIController != null) || xiYouChallengeRecordItemUIController.RecordInfo == null)
			{
				return 0;
			}
			return xiYouChallengeRecordItemUIController.RecordInfo.RecordId;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(OnClickBackBtn);
		m_recordPool.Setup(m_recordItemProto, m_recordItemsRoot);
		m_recordItemProto.SetActive(value: false);
	}

	public void ShowInfos(List<XiyouGameRecordInfo> p1, bool p2 = false)
	{
		m_recordPool.Deactive();
		if (p2 && p1.Count < ConfigDataXiyouConstInfo.ConstValue.GameRecordMax)
		{
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController = m_recordPool.Allocate();
			xiYouChallengeRecordItemUIController.FillInfo(null, p2: false, p3: true);
			xiYouChallengeRecordItemUIController.ActionOnClickRecord = OnClickRecord;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			XiyouGameRecordInfo p3 = p1.get_Item(i);
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController2 = m_recordPool.Allocate();
			xiYouChallengeRecordItemUIController2.FillInfo(p3, !p2 && i == 0);
			xiYouChallengeRecordItemUIController2.ActionOnClickRecord = OnClickRecord;
			xiYouChallengeRecordItemUIController2.ActionOnReviewRecord = OnRecordReview;
		}
		m_topState.SetToUIStateExtra(p2 ? "Normal" : "BlockBackBtn");
		m_recordBottomTipGo.SetActiveSafely(p2);
		string p4 = $"{Enumerable.Count(p1)}/{ConfigDataXiyouConstInfo.ConstValue.GameRecordMax}";
		m_recordCount.SetTextSafely(p4);
	}

	public void ShowUI(bool p1, Action p2 = null)
	{
		m_recorderState.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: false, (bool flag) =>
		{
			if (flag && p2 != null)
			{
				p2();
			}
		});
	}

	private void OnClickBackBtn()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnClickRecord(int p1)
	{
		foreach (XiYouChallengeRecordItemUIController item in from xiYouChallengeRecordItemUIController in m_recordPool.GetList()
			where xiYouChallengeRecordItemUIController.isActiveAndEnabled
			select xiYouChallengeRecordItemUIController)
		{
			item.IsSelect = (p1 == 0 && item.RecordInfo == null) || (item.RecordInfo != null && item.RecordInfo.RecordId == p1);
		}
		if (ActionOnSelectRecord != null)
		{
			ActionOnSelectRecord(p1);
		}
	}

	private void OnRecordReview(int p1)
	{
		if (ActionOnRecordReview == null)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = GameStaticVar.gamePlayer._0024TGe(p1);
			if (xiyouGameRecordInfo != null)
			{
				XiYouRogueGroupInfoUITask.StartUITask(null, xiyouGameRecordInfo);
			}
		}
		else
		{
			ActionOnRecordReview(p1);
		}
	}
}
