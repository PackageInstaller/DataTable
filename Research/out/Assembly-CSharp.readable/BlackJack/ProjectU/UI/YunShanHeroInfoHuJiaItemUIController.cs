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
		m_debugTxt.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemUpdate = null;
		EventOnItemClick = null;
	}

	public void RefreshView(int p1, int p2 = 0, int p3 = 0)
	{
		m_huJiaId = p1;
		m_charId = p2;
		m_instanceId = p3;
		m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
		ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(p1);
		if (configDataYunShanGuardInfo != null)
		{
			m_hujiaImg.sprite = AssetUtility.GetSprite(configDataYunShanGuardInfo.Icon);
		}
		else
		{
			m_hujiaImg.sprite = null;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			SetQuality(configDataItemInfo.Rarity);
			m_qualityGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_qualityGroup.SetActiveSafely(p2: false);
		}
		SetHero(p2);
	}

	public void SetSelect(bool p1)
	{
		m_selectObj.SetActiveSafely(p1);
	}

	public void SetEmpty()
	{
		m_huJiaId = 0;
		m_charId = 0;
		m_instanceId = 0;
		m_rootStateCtrl.SetToUIStateExtra("Available", p2: true, p3: false);
		m_qualityGroup.SetActiveSafely(p2: false);
		if (m_debugTxt != null)
		{
			m_debugTxt.text = "";
		}
	}

	private void SetHero(int p1)
	{
		if (!(m_heroImg == null))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1) : null);
			if (configDataCharacterInfo != null)
			{
				m_heroGroup.SetActiveSafely(p2: true);
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			}
			else
			{
				m_heroGroup.SetActiveSafely(p2: false);
			}
		}
	}

	private void SetQuality(Rarity p1)
	{
		if (m_qualityImg != null)
		{
			UIUtility.SetRareImg(m_qualityImg, p1);
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
