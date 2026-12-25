using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class BaseHeroItemUIController : UIControllerBase
{
	public IHeroItemInfo m_heroItemInfo;

	public bool m_isSelect;

	protected abstract Text HeroNameTxt { get; }

	protected abstract Image HeroIconImage { get; }

	protected abstract Image JobIconImage { get; }

	protected abstract Image PropertyIconImage { get; }

	protected abstract ButtonEx HeroItemBtn { get; }

	protected abstract CommonUIStateController HeroStateUIStateController { get; }

	public event Action<BaseHeroItemUIController> EventOnHeroItemClick;

	public virtual void InitByHeroInfo(IHeroItemInfo p1)
	{
		m_heroItemInfo = p1;
		SetHeroNameTxt();
		SetHeroIcon();
		SetHeroJobIcon();
		SetHeroPropertyIcon();
		SetRarity(m_heroItemInfo.HeroRarity);
		SetHeroState();
		m_isSelect = false;
		HeroItemBtn.OnClick.RemoveAllListeners();
		EventOnHeroItemClick = null;
		HeroItemBtn.OnClick.AddListener(() =>
		{
			if (EventOnHeroItemClick != null)
			{
				EventOnHeroItemClick(this);
			}
		});
	}

	public virtual void SetSelect(bool p1)
	{
	}

	protected void SetHeroState()
	{
		switch (m_heroItemInfo.HeroItemState)
		{
		case HeroItemState.Normal:
			HeroStateUIStateController.SetToUIStateExtra("Normal");
			break;
		case HeroItemState.Death:
			HeroStateUIStateController.SetToUIStateExtra("Death");
			break;
		case HeroItemState.Gray:
			HeroStateUIStateController.SetToUIStateExtra("Grey");
			break;
		case HeroItemState.Lock:
			HeroStateUIStateController.SetToUIStateExtra("Lock");
			break;
		}
		Debug.Log("角色设置状态 ：" + m_heroItemInfo.HeroItemState);
	}

	protected void SetHeroNameTxt()
	{
		HeroNameTxt.text = m_heroItemInfo.HeroName;
	}

	protected void SetHeroIcon()
	{
		HeroIconImage.sprite = m_heroItemInfo.HeroIcon;
	}

	protected void SetHeroJobIcon()
	{
		JobIconImage.sprite = m_heroItemInfo.BattleJobIcon;
	}

	protected void SetHeroPropertyIcon()
	{
		PropertyIconImage.sprite = m_heroItemInfo.HeroPropertyIcon;
		ColorWeaknessComp component = PropertyIconImage.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
	}

	protected virtual void SetRarity(Rarity p1)
	{
	}

	protected virtual void SetStar(int p1)
	{
	}
}
