using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoticeTaskBuyMainSceneItemCtrl : HotBehaviour
{
	public GameObject MissionRedPoint;

	public Text MissionCount;

	public GameObject ShopRedPoint;

	public MainSceneNoticeLeftUICtrl MainNotice;

	private MainScene _mainScene;

	public static NoticeTaskBuyMainSceneItemCtrl Show(Transform parent)
	{
		NoticeTaskBuyMainSceneItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/NoticeTaskBuyMainSceneItem.prefab", -1, string.Empty).GetHotComponent<NoticeTaskBuyMainSceneItemCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(MainScene mainScene)
	{
		_mainScene = mainScene;
		RedPoint.Show(ShopRedPoint.transform);
		ShopRedPoint.SetActive(value: false);
		MissionCount.transform.SetParent(Common.AddChild(MissionRedPoint.transform, "Effect/UIEffect/hongdian02.prefab"));
		MissionRedPoint.SetActive(value: false);
		LoadActivityAdvertisement();
	}

	public void Refresh(Dictionary<string, object> rstDic)
	{
		CheckRedPonitShow(rstDic);
		MainNotice.CheckPool();
	}

	private void CheckRedPonitShow(Dictionary<string, object> rstDic)
	{
		int num = int.Parse(rstDic.get_Item("hadMissionAward").ToString());
		if (num > 0)
		{
			MissionRedPoint.SetActive(value: true);
			MissionCount.text = num.ToString();
		}
		else
		{
			MissionRedPoint.SetActive(value: false);
		}
		List<object> list = rstDic.get_Item("giftShopRedPoint") as List<object>;
		if (list.Count > 0)
		{
			Cookie.SetPrivate("GiftShopBottom", "true");
			Cookie.SetPrivate("MainSceneShopRedPoint", "true");
			foreach (object item in list)
			{
				Cookie.SetPrivate(item.ToString(), "true");
			}
		}
		RecommendGoodsCtrl.CheckRedPoint("5");
		ShopRedPoint.SetActive(bool.Parse(Cookie.GetPrivate("MainSceneShopRedPoint", "false")));
		if (rstDic.ContainsKey("goodsSoldOut"))
		{
			List<object> goodsList = rstDic.get_Item("goodsSoldOut") as List<object>;
			MainNotice.CheckGoodsNotice(goodsList);
		}
	}

	private void LoadActivityAdvertisement()
	{
		MainNotice.StartShow(_mainScene.JumpScence);
	}

	public void OnClickTask()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Mission, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MissionScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterMission);
		}
	}

	public void OnClickShop()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Shop, showTips: true))
		{
			Cookie.SetPrivate("MainSceneShopRedPoint", "false");
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.ShopMainScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterShopBtn);
		}
	}
}
