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
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController = m_recordPool.GetList().FirstOrDefault((XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController2) => xiYouChallengeRecordItemUIController2.isActiveAndEnabled && xiYouChallengeRecordItemUIController2.IsSelect);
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

	public void ShowInfos(List<XiyouGameRecordInfo> _1, bool _1 = false)
	{
		m_recordPool.Deactive();
		if (_1 && _1.Count < ConfigDataXiyouConstInfo.ConstValue.GameRecordMax)
		{
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController = m_recordPool.Allocate();
			xiYouChallengeRecordItemUIController.FillInfo(null, false, true);
			xiYouChallengeRecordItemUIController.ActionOnClickRecord = OnClickRecord;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _1.get_Item(i);
			XiYouChallengeRecordItemUIController xiYouChallengeRecordItemUIController2 = m_recordPool.Allocate();
			xiYouChallengeRecordItemUIController2.FillInfo(xiyouGameRecordInfo, !_1 && i == 0);
			xiYouChallengeRecordItemUIController2.ActionOnClickRecord = OnClickRecord;
			xiYouChallengeRecordItemUIController2.ActionOnReviewRecord = OnRecordReview;
		}
		m_topState.SetToUIStateExtra(_1 ? "Normal" : "BlockBackBtn");
		m_recordBottomTipGo.SetActiveSafely(_1);
		string text = $"{Enumerable.Count(_1)}/{ConfigDataXiyouConstInfo.ConstValue.GameRecordMax}";
		m_recordCount.SetTextSafely(text);
	}

	public void ShowUI(bool _1, Action _1 = null)
	{
		m_recorderState.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: false, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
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

	private void OnClickRecord(int _1)
	{
		foreach (XiYouChallengeRecordItemUIController item in from xiYouChallengeRecordItemUIController in m_recordPool.GetList()
			where xiYouChallengeRecordItemUIController.isActiveAndEnabled
			select xiYouChallengeRecordItemUIController)
		{
			item.IsSelect = (_1 == 0 && item.RecordInfo == null) || (item.RecordInfo != null && item.RecordInfo.RecordId == _1);
		}
		if (ActionOnSelectRecord != null)
		{
			ActionOnSelectRecord(_1);
		}
	}

	private void OnRecordReview(int _1)
	{
		if (ActionOnRecordReview == null)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = GameStaticVar.gamePlayer._0024mZD(_1);
			if (xiyouGameRecordInfo != null)
			{
				XiYouRogueGroupInfoUITask.StartUITask(null, xiyouGameRecordInfo);
			}
		}
		else
		{
			ActionOnRecordReview(_1);
		}
	}
}
