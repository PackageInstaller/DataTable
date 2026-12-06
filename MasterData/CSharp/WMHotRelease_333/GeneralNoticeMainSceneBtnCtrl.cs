using System.Collections.Generic;
using UnityEngine;

public class GeneralNoticeMainSceneBtnCtrl : HotBehaviour
{
	public GameObject GuideBtn;

	public GameObject SettingRedPoint;

	public GameObject MailRedPoint;

	public GameObject NoticeRedPoint;

	private GameObject _rpMail;

	private GameObject _rpNotice;

	private GameObject _rpSetting;

	private MainScene _mainScene;

	private void OnEnable()
	{
		RpcClient.inst.On("NEW_EMAIL", (object rst) =>
		{
			_rpMail.gameObject.SetActive(value: true);
		}, this);
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("NEW_EMAIL", this);
	}

	public static GeneralNoticeMainSceneBtnCtrl Show(Transform parent)
	{
		GeneralNoticeMainSceneBtnCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/GeneralNoticeMainSceneBtn.prefab", -1, string.Empty).GetHotComponent<GeneralNoticeMainSceneBtnCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(MainScene mainScene)
	{
		_mainScene = mainScene;
		if (_rpMail == null)
		{
			_rpMail = RedPoint.Show(MailRedPoint.transform);
		}
		if (_rpNotice == null)
		{
			_rpNotice = RedPoint.Show(NoticeRedPoint.transform);
		}
		if (_rpSetting == null)
		{
			_rpSetting = RedPoint.Show(SettingRedPoint.transform);
		}
		_rpMail.SetActive(value: false);
		_rpNotice.SetActive(value: false);
		_rpSetting.SetActive(value: false);
	}

	public void Refresh(Dictionary<string, object> rstDic)
	{
		CheckRedPointBtnShow(rstDic);
		RefreshRpSetting();
	}

	private void CheckRedPointBtnShow(Dictionary<string, object> rstDic)
	{
		_rpMail.SetActive(value: false);
		_rpNotice.SetActive(value: false);
		_rpSetting.SetActive(value: false);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.HomePageGuide))
		{
			RedPoint.Show(GuideBtn.transform.GetChild(2)).SetActive(value: true);
			GuideBtn.SetActive(value: true);
		}
		int num = int.Parse(rstDic.get_Item("mailsCount").ToString());
		if (num > 0)
		{
			_rpMail.gameObject.SetActive(value: true);
		}
		else
		{
			_rpMail.gameObject.SetActive(value: false);
		}
		List<object> list = rstDic.get_Item("noticeList") as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			string text = list.get_Item(i).ToString();
			if (Cookie.GetPublic("NoticeId_" + text, "-1") == "-1")
			{
				_rpNotice.gameObject.SetActive(value: true);
				break;
			}
		}
	}

	public void OnClickGuide()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.HomePageGuide) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.HomePageGuide))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.HomePageGuide);
			GuideBtn.SetActive(FeatureUnlockManager.ShouldGuideFeature(FeatureType.HomePageGuide));
		}
	}

	public void OnClickNotice()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		NoticeMainSceneCtrl.GetDialog().Init(() =>
		{
			_rpNotice.gameObject.SetActive(value: false);
			_mainScene.GetEnterDataFromServer();
		});
	}

	public void OnClickSetting()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		GameSettingCtrl.Show(() =>
		{
			RefreshRpSetting();
		});
	}

	private void RefreshRpSetting()
	{
		_rpSetting.SetActive(value: false);
	}

	public void OnClickMail()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		MailSceneCtrl.Show(() =>
		{
			_mainScene.GetEnterDataFromServer();
		});
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_mail);
	}

	public void OnClickSign()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		SignInDialogCtrl.GetDialog().Show();
	}
}
