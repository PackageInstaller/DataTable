using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowCrystalUIController : UIControllerBase
{
	public UITask uiTask;

	private SBSectHuanShouCrystalInstance m_crystal;

	private SBSectHuanShouCrystalPlanInfo m_plate;

	private ConfigDataSBSectHuanShouCrystalPlateInfo m_plateCfg;

	private HuanShouPlateUIController m_plateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./ActivateBG/OrderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageEfxStateCtrl;

	[AutoBind("./ActivateBG/OrderGroup/OrderChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageNumStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ActivateBG/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./ActivateBG/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./ActivateBG/ResetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resetTagRoot;

	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buffBtn;

	[AutoBind("./BuffGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buffImg;

	[AutoBind("./SmallPlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plateRoot;

	public event Action<SBSectHuanShouCrystalInstance> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
		SetButtonClickListener("m_buffBtn", OnBuffBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		if ((bool)m_plateCtrl)
		{
			m_plateCtrl.Clear();
		}
		uiTask = null;
		m_crystal = null;
		m_plate = null;
		m_plateCfg = null;
		EventOnClick = null;
		m_plateCtrl = null;
	}

	public void Refresh(SBSectHuanShouCrystalInstance _1, int _1)
	{
		m_crystal = _1;
		m_plate = GetPlateInfo(_1);
		m_rootStateCtrl.SetToUIStateExtra((m_crystal != null) ? "Normal" : "Empty", false, false);
		RefreshIcon();
		RefreshLevel();
		RefreshStage();
		RefreshResetTag();
		RefreshPlate();
	}

	public void PlayLevelUpAnim()
	{
		m_rootStateCtrl.SetToUIStateExtra("LevelUp");
	}

	public void PlayEvolveAnim(Action _1 = null)
	{
		Action<UIProcess, bool> onend = delegate
		{
			if (_1 != null)
			{
				_1();
			}
			m_stageEfxStateCtrl.SetToUIStateExtra("Update");
		};
		if (uiTask != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, "EnvolveActivate", false, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
			uiTask.PlayUIProcess(commonUIStateEffectProcess, _1: true, onend);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("EnvolveActivate", _1: false, _1: true, (bool arg) =>
			{
				onend(null, arg);
			});
		}
	}

	public void PlaySmeltAnim(Action _1 = null)
	{
		Action<UIProcess, bool> onend = delegate
		{
			if (_1 != null)
			{
				_1();
			}
		};
		if (uiTask != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, "SmeltActivate", false, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
			uiTask.PlayUIProcess(commonUIStateEffectProcess, _1: true, onend);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("SmeltActivate", _1: false, _1: true, (bool arg) =>
			{
				onend(null, arg);
			});
		}
	}

	private void RefreshIcon()
	{
		string text = string.Empty;
		if (m_crystal != null)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
			if (configDataSBSectHuanShouCrystalInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSBSectHuanShouCrystalInfo.ID);
				if (configDataItemInfo != null)
				{
					text = configDataItemInfo.ItemIcon;
				}
			}
		}
		m_iconImg.SetSpriteSafely(text);
	}

	private void RefreshLevel()
	{
		int num = ((m_crystal != null) ? m_crystal._0024UFe() : 0);
		m_levelTxt.text = num.ToString();
	}

	private void RefreshStage()
	{
		int num = ((m_crystal == null) ? 1 : (m_crystal._0024vFe() + 1));
		m_stageNumStateCtrl.SetToUIStateExtra(num.ToString());
	}

	private void RefreshResetTag()
	{
		m_resetTagRoot.SetActiveSafely(m_crystal != null && m_crystal._0024xFe());
	}

	private void RefreshPlate()
	{
		m_buffBtn.SetActiveSafely(m_plate != null);
		m_plateRoot.SetActiveSafely(m_plate != null);
		if (m_plate == null)
		{
			return;
		}
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_plate.PlateId);
		if (m_plateCfg != configDataSBSectHuanShouCrystalPlateInfo)
		{
			if (m_plateCtrl != null)
			{
				UnityEngine.Object.Destroy(m_plateCtrl.gameObject);
				m_plateCtrl = null;
			}
			if (configDataSBSectHuanShouCrystalPlateInfo != null)
			{
				m_buffImg.SetSpriteSafely(configDataSBSectHuanShouCrystalPlateInfo.Icon);
				m_plateCtrl = HuanShouPlateUIController.CreateItemIcon(m_plateRoot.transform, configDataSBSectHuanShouCrystalPlateInfo);
			}
			else
			{
				m_buffImg.SetSpriteSafely(null);
			}
		}
		if (m_plateCtrl != null)
		{
			m_plateCtrl.ShowView(m_plate, _1: false);
			m_plateCtrl.SetIndexChangeState(GetCrystalIndexOnPlate(m_crystal, m_plate));
		}
		m_plateCfg = configDataSBSectHuanShouCrystalPlateInfo;
	}

	private void OnItemBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_crystal);
		}
	}

	private void OnBuffBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_crystal);
		}
	}

	private SBSectHuanShouCrystalPlanInfo GetPlateInfo(int _1)
	{
		if (_1 >= 0)
		{
			foreach (SBSectHuanShouCrystalPlanInfo item in GameStaticVar.gamePlayer._0024wXD())
			{
				if (item != null && item.PlanIdx == _1)
				{
					return item;
				}
			}
		}
		return null;
	}

	private int GetCrystalIndexOnPlate(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalPlanInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return -1;
		}
		return m_plate.SlotCrystalIdList.IndexOf(_1._0024uFe());
	}
}
