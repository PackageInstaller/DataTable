using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MentorVolumeUITask(string p1) : UITask(typeof(MentorVolumeUITask).Name)
{
	private int m_mentorId;

	private List<SouShenFengYaoLuInfo> m_allMentorItems;

	private static Dictionary<int, IEnumerable<int>> m_newItemsIds = new Dictionary<int, IEnumerable<int>>();

	private MentorVolumeUIController m_mentorVolumeUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MentorVolumeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodVolumeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MentorVolumeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MentorVolumeUIController"),
			m_ctrlName = "MentorVolumeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MentorVolumeUITask StartUITask(UIIntent p1, int p2 = -1, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(MentorVolumeUITask).Name);
		uIIntentReturnable.SetParam("mentorId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: false, p3: false, null, p3) as MentorVolumeUITask;
	}

	public static void UpdateRedPoint()
	{
		List<SouShenFengYaoLuInfo> source = (from souShenFengYaoLuInfo in GameStaticVar.gamePlayer._0024OFe()
			where souShenFengYaoLuInfo.UnlockInGallery
			select souShenFengYaoLuInfo).ToList();
		m_newItemsIds.Clear();
		IEnumerable<int> enumerable = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockInGallery
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, 1, out var p);
		m_newItemsIds.set_Item(1, (p != null) ? enumerable.Except(p) : enumerable);
		IEnumerable<int> enumerable2 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockHeadImg
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, 2, out p);
		m_newItemsIds.set_Item(2, (p != null) ? enumerable2.Except(p) : enumerable2);
		IEnumerable<int> enumerable3 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockName
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, 3, out p);
		m_newItemsIds.set_Item(3, (p != null) ? enumerable3.Except(p) : enumerable3);
		IEnumerable<int> enumerable4 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockAppearPlace
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, 4, out p);
		m_newItemsIds.set_Item(4, (p != null) ? enumerable4.Except(p) : enumerable4);
		IEnumerable<int> enumerable5 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockAppearTime
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, 5, out p);
		m_newItemsIds.set_Item(5, (p != null) ? enumerable5.Except(p) : enumerable5);
		List<int> list = m_newItemsIds.SelectMany((KeyValuePair<int, IEnumerable<int>> keyValuePair) => keyValuePair.Value).Distinct().ToList();
		foreach (int item in source.Select((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID).Except(list))
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME_ITEM, 0, item);
		}
		foreach (int item2 in list)
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME_ITEM, 1, item2);
		}
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_mentorId = ((UIIntentCustom)p1).GetStructParam<int>("mentorId");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		IEnumerable<SouShenFengYaoLuInfo> enumerable = GameStaticVar.gamePlayer._0024OFe();
		if (enumerable == null)
		{
			enumerable = new List<SouShenFengYaoLuInfo>(0);
		}
		m_allMentorItems = enumerable.Where((SouShenFengYaoLuInfo p1) => p1.UnlockInGallery).ToList();
		UpdateRedPoint();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mentorVolumeUICtrl = m_uiCtrlArray[0] as MentorVolumeUIController;
		if (m_mentorVolumeUICtrl != null)
		{
			m_mentorVolumeUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mentorVolumeUICtrl.ShowUI(m_allMentorItems, m_newItemsIds, m_mentorId);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseBtnClick()
	{
		m_mentorVolumeUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}
}
