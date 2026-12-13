using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MentorVolumeUITask(string _1) : UITask(typeof(MentorVolumeUITask).Name)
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

	public static MentorVolumeUITask StartUITask(UIIntent _1, int _1 = -1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MentorVolumeUITask).Name);
		uIIntentReturnable.SetParam("mentorId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, _1) as MentorVolumeUITask;
	}

	public static void UpdateRedPoint()
	{
		List<SouShenFengYaoLuInfo> source = (from souShenFengYaoLuInfo in GameStaticVar.gamePlayer._0024gEe()
			where souShenFengYaoLuInfo.UnlockInGallery
			select souShenFengYaoLuInfo).ToList();
		m_newItemsIds.Clear();
		IEnumerable<int> enumerable = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockInGallery
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, 1, out var );
		m_newItemsIds.set_Item(1, ( != null) ? enumerable.Except() : enumerable);
		IEnumerable<int> enumerable2 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockHeadImg
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, 2, out );
		m_newItemsIds.set_Item(2, ( != null) ? enumerable2.Except() : enumerable2);
		IEnumerable<int> enumerable3 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockName
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, 3, out );
		m_newItemsIds.set_Item(3, ( != null) ? enumerable3.Except() : enumerable3);
		IEnumerable<int> enumerable4 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockAppearPlace
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, 4, out );
		m_newItemsIds.set_Item(4, ( != null) ? enumerable4.Except() : enumerable4);
		IEnumerable<int> enumerable5 = from souShenFengYaoLuInfo in source
			where souShenFengYaoLuInfo.UnlockAppearTime
			select souShenFengYaoLuInfo.ID;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, 5, out );
		m_newItemsIds.set_Item(5, ( != null) ? enumerable5.Except() : enumerable5);
		List<int> list = m_newItemsIds.SelectMany((KeyValuePair<int, IEnumerable<int>> keyValuePair) => keyValuePair.Value).Distinct().ToList();
		foreach (int item in source.Select((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID).Except(list))
		{
			Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME_ITEM, 0, item);
		}
		foreach (int item2 in list)
		{
			Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME_ITEM, 1, item2);
		}
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_mentorId = ((UIIntentCustom)_1).GetStructParam<int>("mentorId");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		IEnumerable<SouShenFengYaoLuInfo> enumerable = GameStaticVar.gamePlayer._0024gEe();
		if (enumerable == null)
		{
			enumerable = new List<SouShenFengYaoLuInfo>(0);
		}
		m_allMentorItems = enumerable.Where((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.UnlockInGallery).ToList();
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
