using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanHeroInfoHuJiaItemUIController : UIControllerBase
{
	private int m_huJiaId;

	private int m_charId;

	private int m_instanceId;

	private int m_itemIndex;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hujiaBgImg;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hujiaImg;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./Debug", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_debugTxt;

	public Transform m_qualityGroup;

	public Image m_qualityImg;

	public Transform m_heroGroup;

	public Image m_heroImg;

	public int HuJiaId => m_huJiaId;

	public int CharId => m_charId;

	public int InstanceId => m_instanceId;

	public int ItemIndex => m_itemIndex;

	public event Action<YunShanHeroInfoHuJiaItemUIController> EventOnItemUpdate;

	public event Action<YunShanHeroInfoHuJiaItemUIController> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemClick);
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
		m_qualityGroup = transform.Find("QualityGroup");
		if ((bool)m_qualityGroup)
		{
			m_qualityImg = m_qualityGroup.Find("QualityFontImage").GetComponent<Image>();
		}
		m_heroGroup = transform.Find("HeroGroup");
		if ((bool)m_heroGroup)
		{
			m_heroImg = m_heroGroup.Find("HeroImage").GetComponent<Image>();
		}
		m_debugTxt.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemUpdate = null;
		EventOnItemClick = null;
	}

	public void RefreshView(int _1, int _1 = 0, int _1 = 0)
	{
		m_huJiaId = _1;
		m_charId = _1;
		m_instanceId = _1;
		m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
		ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(_1);
		if (configDataYunShanGuardInfo != null)
		{
			m_hujiaImg.sprite = AssetUtility.GetSprite(configDataYunShanGuardInfo.Icon);
		}
		else
		{
			m_hujiaImg.sprite = null;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			SetQuality(configDataItemInfo.Rarity);
			m_qualityGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_qualityGroup.SetActiveSafely(_1: false);
		}
		SetHero(_1);
	}

	public void SetSelect(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}

	public void SetEmpty()
	{
		m_huJiaId = 0;
		m_charId = 0;
		m_instanceId = 0;
		m_rootStateCtrl.SetToUIStateExtra("Available", true, false);
		m_qualityGroup.SetActiveSafely(_1: false);
		if (m_debugTxt != null)
		{
			m_debugTxt.text = "";
		}
	}

	private void SetHero(int _1)
	{
		if (!(m_heroImg == null))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) : null);
			if (configDataCharacterInfo != null)
			{
				m_heroGroup.SetActiveSafely(_1: true);
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			}
			else
			{
				m_heroGroup.SetActiveSafely(_1: false);
			}
		}
	}

	private void SetQuality(Rarity _1)
	{
		if (m_qualityImg != null)
		{
			UIUtility.SetRareImg(m_qualityImg, _1);
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
