using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealItemCtrl : UIControllerBase
{
	public int mCompleteCount;

	public Action OnClick;

	public Action OnSelRwd;

	public ConfigDataHalloweenLevelGroup Cfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./ProgressState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_proStateCtrl;

	[AutoBind("./ImageUp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Image1;

	[AutoBind("./ImageRight", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Image2;

	[AutoBind("./ImageLeft", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Image3;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_Imageicon;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selButton.onClick.AddListener(OnSel);
		m_btnIcon.onClick.AddListener(OnSelectRwd);
	}

	public void Show(ConfigDataHalloweenLevelGroup _1)
	{
		int num = 0;
		bool flag = true;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataHalloweenLevel> item in ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevel())
		{
			if (item.Value.GroupId != _1.ID)
			{
				continue;
			}
			if (PlayerContext.GamePlayer._0024uxd().Contains(item.Value.ID))
			{
				num++;
			}
			else if (PlayerContext.GamePlayer._0024Qtd(item.Value.NeedItemId, ItemType.ItemType_Material) > 0)
			{
				if (!flag2 && !PlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_HalloweenLevel, item.Value.ID))
				{
					flag2 = true;
				}
				flag = false;
			}
		}
		if (num >= 3)
		{
			if (PlayerContext.GamePlayer._0024Uxd().Contains(_1.ID))
			{
				m_uiStateCtrl.SetToUIStateExtra("BurnOut");
				m_Image1.SetActiveSafely(_1: false);
				m_Image2.SetActiveSafely(_1: false);
				m_Image3.SetActiveSafely(_1: false);
			}
			else
			{
				m_uiStateCtrl.SetToUIStateExtra("BurnOutIcon");
				m_proStateCtrl.SetToUIStateExtra("three");
				m_Image1.SetActiveSafely(_1: true);
				m_Image2.SetActiveSafely(_1: true);
				m_Image3.SetActiveSafely(_1: true);
			}
		}
		else if (num >= 2)
		{
			m_uiStateCtrl.SetToUIStateExtra("Yellow");
			m_proStateCtrl.SetToUIStateExtra("Two");
			m_Image1.SetActiveSafely(_1: true);
			m_Image2.SetActiveSafely(_1: true);
			m_Image3.SetActiveSafely(_1: true);
		}
		else if (num >= 1)
		{
			m_uiStateCtrl.SetToUIStateExtra("Yellow");
			m_proStateCtrl.SetToUIStateExtra("One");
			m_Image1.SetActiveSafely(_1: true);
			m_Image2.SetActiveSafely(_1: true);
			m_Image3.SetActiveSafely(_1: true);
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra(flag ? "Gray" : "Yellow");
			m_proStateCtrl.SetToUIStateExtra("Nothing");
			m_Image1.SetActiveSafely(!flag);
			m_Image2.SetActiveSafely(!flag);
			m_Image3.SetActiveSafely(!flag);
		}
		m_Imageicon.sprite = AssetUtility.GetSprite(_1.Reward_Icon);
		m_txtName.text = _1.Name;
		m_redMark.SetActiveSafely(flag2);
		Cfg = _1;
		mCompleteCount = num;
	}

	private void OnSel()
	{
		if (OnClick != null)
		{
			OnClick();
		}
	}

	private void OnSelectRwd()
	{
		if (OnSelRwd != null)
		{
			OnSelRwd();
		}
	}
}
