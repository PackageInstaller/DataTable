using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapStartPathPointUIController : GDTribulationMapPathPointUIController
{
	private int m_showHeroIndex;

	private List<int> m_newHeroList = new List<int>();

	public Image m_heroIcon;

	public Image m_heroRarityIcon;

	public Text m_spPointCountText;

	public Image m_spImage;

	public ButtonEx m_popButton1;

	public ButtonEx m_popButton2;

	public CommonUIStateController m_heroItemCtrl;

	public event Action EventOnStartButtonClick;

	public override void Init(int p1, JianghuStoryMapPathPointParam p2, GameObject p3, Vector3 p4)
	{
		base.Init(p1, p2, p3, p4);
		m_heroIcon = p3.transform.Find("HeroItem/IconImage").GetComponent<Image>();
		m_heroRarityIcon = p3.transform.Find("HeroItem/QualityImage").GetComponent<Image>();
		m_spPointCountText = p3.transform.Find("SPpoints/Text").GetComponent<Text>();
		m_popButton1 = p3.transform.Find("SPpoints").GetComponent<ButtonEx>();
		m_popButton2 = p3.transform.Find("HeroItem").GetComponent<ButtonEx>();
		m_spImage = p3.transform.Find("SPpoints/IconImage").GetComponent<Image>();
		m_heroItemCtrl = p3.transform.Find("HeroItem").GetComponent<CommonUIStateController>();
		if (m_popButton1 != null)
		{
			m_popButton1.onClick.RemoveListener(OnButtonClick);
			m_popButton1.onClick.AddListener(OnButtonClick);
		}
		if (m_popButton2 != null)
		{
			m_popButton2.onClick.RemoveListener(OnButtonClick);
			m_popButton2.onClick.AddListener(OnButtonClick);
		}
	}

	protected override void OnTick()
	{
		m_clockTime += Time.deltaTime;
		if (IsTimeLock || !(m_clockTime >= 7f))
		{
			return;
		}
		m_clockTime = 0.001f;
		if (m_newHeroList.Count > 1)
		{
			m_heroItemCtrl.SetToUIStateExtra("Hide", p2: false, p3: true, (bool p1) =>
			{
				m_showHeroIndex++;
				UpdateHeroIcon();
			});
		}
	}

	protected override void UpdatePathPointState()
	{
		gameObject.SetActiveSafely(p2: true);
		m_pathStateCtrl.SetToUIStateExtra("None");
		int spCount = GDTribulationSpUtil.GetSpCount(m_entryId);
		m_showHeroIndex = 0;
		m_newHeroList.Clear();
		m_newHeroList.AddRange(GDTribulationSpUtil.GetNewCharacterIds(m_entryId));
		if (m_spImage != null)
		{
			m_spImage.sprite = GDTribulationMainUtil.GetSpItemSprite(m_entryId);
		}
		if (m_newHeroList.Count > 0)
		{
			m_signStateCtrl.SetToUIStateExtra("Hero");
			UpdateHeroIcon();
		}
		else if (spCount > 0)
		{
			m_signStateCtrl.SetToUIStateExtra("SPpoints");
			m_spPointCountText.SetTextSafely(spCount);
		}
		else
		{
			m_signStateCtrl.SetToUIStateExtra("None");
		}
	}

	private void UpdateHeroIcon()
	{
		if (m_newHeroList.Count != 0)
		{
			m_showHeroIndex %= m_newHeroList.Count;
			int p = m_newHeroList.get_Item(m_showHeroIndex);
			m_heroIcon.sprite = UIUtility.GetHeadIconWithSkin(p);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
			UIUtility.SetCircleRarityImgByCharId(p, staticActor?._0024aGC() ?? configDataCharacterInfo.Rarity, m_heroRarityIcon);
			m_heroItemCtrl.SetToUIStateExtra("Show");
		}
	}

	protected override void OnButtonClick()
	{
		if (EventOnStartButtonClick != null)
		{
			EventOnStartButtonClick();
		}
	}
}
