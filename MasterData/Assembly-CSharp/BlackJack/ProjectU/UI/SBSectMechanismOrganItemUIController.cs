using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganItemUIController : UIControllerBase
{
	private int m_organId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./CountValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	public int Index
	{
		get
		{
			if (m_scrollItemCtrl != null)
			{
				return m_scrollItemCtrl.ItemIndex;
			}
			return -1;
		}
	}

	public event Action<int> EventOnclick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventOnclick = null;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_organId = _1;
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		bool flag = SBSectMechanismUIUtil.IsOrganUnlock(_1);
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(_1, (organLevel == 0) ? 1 : organLevel);
		if (configDataSelfBuildSectOrganLevelInfo == null)
		{
			return;
		}
		m_image.sprite = AssetUtility.GetSprite(configDataSelfBuildSectOrganLevelInfo.Icon);
		m_nameText.text = ConfigDataUtils._0024kGb(configDataSelfBuildSectOrganLevelInfo.NameStrKey);
		m_levelText.text = organLevel.ToString();
		m_countText.text = GameStaticVar.gamePlayer._0024kXD(_1).ToString();
		SBSectMechanismUIUtil.SetOrganTypeState(m_typeStateCtrl, configDataSelfBuildSectOrganInfo.Type);
		m_mainStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
		m_selectObj.SetActiveSafely(_1 == _1);
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			if (component.mDynamicParams == null)
			{
				component.mDynamicParams = new List<string>();
			}
			if (component.mDynamicParams.Count > 0)
			{
				component.mDynamicParams.Clear();
			}
			component.mDynamicParams.Add(_1.ToString());
			component._0024cpb();
		}
	}

	private void OnButtonClick()
	{
		if (EventOnclick != null)
		{
			EventOnclick(m_organId);
		}
	}
}
