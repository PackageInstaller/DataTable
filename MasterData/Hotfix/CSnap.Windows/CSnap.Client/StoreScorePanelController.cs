using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class StoreScorePanelController : APanelController
{
	private MonoStoreScorePanelController monoData;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			StoreScoreParamData storeScoreParamData = (StoreScoreParamData)Data;
			SetData(storeScoreParamData.type);
			ModelFacade4Lobby.GetModel<ModelStoreScore>()?.SaveShowScoreViewTime();
		}
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void SetData(int type)
	{
		switch ((ScoreShowType)type)
		{
		case ScoreShowType.MVP:
			monoData.txtTitle.text = "MVP弹窗";
			monoData.txtDesc.SetText(166739uL);
			break;
		case ScoreShowType.GetSkin:
			monoData.txtTitle.text = "皮肤弹窗";
			monoData.txtDesc.text = "皮肤描述";
			break;
		case ScoreShowType.GetStarReward:
			monoData.txtTitle.text = "活动弹窗";
			monoData.txtDesc.SetText(166740uL);
			break;
		}
	}

	private void OnBtnNextClick()
	{
		LogEvent("NextBtn");
		Close();
	}

	private void OnBtnGoClick()
	{
		LogEvent("GoBtn");
		string identifier = Application.identifier;
		Application.OpenURL("market://details?id=" + identifier + "&reviewId=0");
		Close();
	}

	private void LogEvent(string btnName)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreScorePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
		monoData.btnGo.onClick.AddListener(OnBtnGoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
		monoData.btnGo.onClick.RemoveListener(OnBtnGoClick);
	}
}
