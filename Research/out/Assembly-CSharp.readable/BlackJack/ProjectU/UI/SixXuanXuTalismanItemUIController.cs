using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanItemUIController : ScrollItemBaseUIController
{
	private int m_talismanId;

	private ConfigDataSixXuanXuTalismanInfo m_talismanConfig;

	private bool m_showDeriveTalismanEntry = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_iconImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./Scroll View/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, true)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./DarkMask", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_darkMask;

	[AutoBind("./DarkMask_Add", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_darkMaskAdd;

	[AutoBind("./AddImageState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_addImageStateCtrl;

	[AutoBind("./AddImageState", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_addImageButton;

	[AutoBind("./AddTextImage", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_addTextImage;

	public int TalismanId => m_talismanId;

	public ConfigDataSixXuanXuTalismanInfo TalismanConfig => m_talismanConfig;

	public event Action<SixXuanXuTalismanItemUIController> EventOnDeriveTalismanClick;

	public void UpdateView(int p1)
	{
		ConfigDataSixXuanXuTalismanInfo p2 = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1) : null);
		UpdateView(p2);
	}

	public void UpdateView(ConfigDataSixXuanXuTalismanInfo p1)
	{
		m_talismanConfig = p1;
		m_talismanId = p1?.ID ?? 0;
		SetDarkMaskVisible(p1: false);
		UpdateDeriveTalismanView();
		if (p1 == null)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("None");
			}
			return;
		}
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		m_nameText.SetTextSafely(p1.Name);
		m_descText.SetTextSafely(p1.Desc);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(SixXuanXuUtil.GetTalismanQualityStateName(p1.Rarity));
		}
	}

	public int GetValidDeriveTalismanId()
	{
		if (m_talismanConfig == null || m_talismanConfig.DeriveTalisman <= 0)
		{
			return 0;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(m_talismanConfig.DeriveTalisman) == null)
		{
			return 0;
		}
		return m_talismanConfig.DeriveTalisman;
	}

	public void SetShowDeriveTalismanEntry(bool p1, bool p2 = true)
	{
		m_showDeriveTalismanEntry = p1;
		if (p2)
		{
			UpdateDeriveTalismanView();
		}
	}

	public void SetDarkMaskVisible(bool p1)
	{
		m_darkMask.SetActiveSafely(p1);
		bool flag = m_addImageStateCtrl != null && m_addImageStateCtrl.gameObject.activeInHierarchy;
		m_darkMaskAdd.SetActiveSafely(p1 & flag);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_addImageButton != null)
		{
			m_addImageButton.OnClick.AddListener(OnAddImageButtonClick);
		}
		if (m_descText != null)
		{
			m_descText.SetContentAutoData(new LinkClickAutoShowData(p1: false, m_descText.transform.GetComponent<RectTransform>()));
		}
	}

	public override void Clear()
	{
		if (m_addImageButton != null)
		{
			m_addImageButton.OnClick.RemoveListener(OnAddImageButtonClick);
		}
		EventOnDeriveTalismanClick = null;
		base.Clear();
	}

	private void UpdateDeriveTalismanView()
	{
		bool p = m_talismanConfig != null && ConfigDataLoader.Instance.IsSixXuanXuDeriveTalisman(m_talismanConfig.ID);
		ConfigDataSixXuanXuTalismanInfo deriveTalismanConfig = GetDeriveTalismanConfig(m_talismanConfig);
		bool flag = deriveTalismanConfig != null;
		bool flag2 = m_showDeriveTalismanEntry & flag;
		if (m_addImageStateCtrl != null)
		{
			m_addImageStateCtrl.gameObject.SetActiveSafely(flag2);
			if (flag2)
			{
				m_addImageStateCtrl.SetToUIStateExtra(GetAddImageStateName(deriveTalismanConfig.Rarity));
			}
		}
		else if (m_addImageButton != null)
		{
			m_addImageButton.gameObject.SetActiveSafely(flag2);
		}
		m_addTextImage.SetActiveSafely(p);
	}

	private ConfigDataSixXuanXuTalismanInfo GetDeriveTalismanConfig(ConfigDataSixXuanXuTalismanInfo p1)
	{
		if (p1 == null || p1.DeriveTalisman <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1.DeriveTalisman);
	}

	private string GetAddImageStateName(Rarity p1)
	{
		return p1 switch
		{
			Rarity.Rarity_SR => "AddImage_SR", 
			Rarity.Rarity_SSR => "AddImage_SSR", 
			_ => "AddImage_R", 
		};
	}

	private void OnAddImageButtonClick()
	{
		int validDeriveTalismanId = GetValidDeriveTalismanId();
		if (validDeriveTalismanId > 0)
		{
			if (EventOnDeriveTalismanClick != null)
			{
				EventOnDeriveTalismanClick(this);
			}
			else
			{
				SixXuanXuTalismanTipsUITask.StartUITask(validDeriveTalismanId, gameObject, SixXuanXuTalismanTipsShowSide.Right, p4: true);
			}
		}
	}
}
