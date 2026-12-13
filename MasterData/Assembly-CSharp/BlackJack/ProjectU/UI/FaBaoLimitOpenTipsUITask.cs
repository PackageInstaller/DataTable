using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoLimitOpenTipsUITask(string _1) : UITask(typeof(FaBaoLimitOpenTipsUITask).Name)
{
	private FaBaoLimitOpenUIController m_mainUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoLimitOpenTipsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/LimitedTimeUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoLimitOpenTipsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoLimitOpenUIController"),
			m_ctrlName = "FaBaoLimitOpenUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoLimitOpenTipsUITask StartUiTask()
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(FaBaoLimitOpenTipsUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is FaBaoLimitOpenTipsUITask result))
		{
			Debug.LogError("start FaBaoLimitOpenTipsUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsShowRedPoint()
	{
		if (GameStaticVar.gamePlayer._0024fSD().Any())
		{
			return LocalUserConfig.Instance.Data.IsShowFaBaoLimitOpenRedPoint;
		}
		return false;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as FaBaoLimitOpenUIController;
			m_mainUICtrl.SetButtonClickListener("m_bGButton", OnBgBtnClick);
		}
	}

	protected override void UpdateView()
	{
		if (LocalUserConfig.Instance.Data.IsShowFaBaoLimitOpenRedPoint)
		{
			LocalUserConfig.Instance.Data.IsShowFaBaoLimitOpenRedPoint = false;
			LocalUserConfig.Instance.Save();
		}
		m_mainUICtrl.RefreshUI();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.TickTime();
			if (m_mainUICtrl.m_isNeedClose)
			{
				Stop();
			}
		}
	}

	private void OnBgBtnClick(UIControllerBase _1)
	{
		Pause();
		if (WorldMapUITask.Instance != null)
		{
			WorldMapUITask.Instance.UpdateActivityBtn();
		}
	}
}
