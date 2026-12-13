using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class DamageAchievementUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	private const string DamageAchievementPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoDamageListUIPrefab.prefab";

	private DamageAchievementUIController m_mainCtrl;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DamageAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoDamageListUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DamageAchievementUILayer",
			m_attachPath = "./",
			m_ctrlName = "DamageAchievementUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DamageAchievementUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DamageAchievementUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DamageAchievementUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as DamageAchievementUITask;
	}

	public DamageAchievementUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as DamageAchievementUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
		}
		base.OnStop();
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.FillSixXuanXuData(m_entryId);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl == null)
		{
			Stop();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Stop();
				ReturnPrevUITask();
			}
		});
	}
}
