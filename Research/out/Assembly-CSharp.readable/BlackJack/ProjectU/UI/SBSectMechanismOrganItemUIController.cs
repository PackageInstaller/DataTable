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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1, int p2)
	{
		m_organId = p1;
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1);
		bool flag = SBSectMechanismUIUtil.IsOrganUnlock(p1);
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(p1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(p1, (organLevel == 0) ? 1 : organLevel);
		if (configDataSelfBuildSectOrganLevelInfo == null)
		{
			return;
		}
		m_image.sprite = AssetUtility.GetSprite(configDataSelfBuildSectOrganLevelInfo.Icon);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataSelfBuildSectOrganLevelInfo.NameStrKey);
		m_levelText.text = organLevel.ToString();
		m_countText.text = GameStaticVar.gamePlayer._0024Qee(p1).ToString();
		SBSectMechanismUIUtil.SetOrganTypeState(m_typeStateCtrl, configDataSelfBuildSectOrganInfo.Type);
		m_mainStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
		m_selectObj.SetActiveSafely(p1 == p2);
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
			component.mDynamicParams.Add(p1.ToString());
			component._0024nPb();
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
