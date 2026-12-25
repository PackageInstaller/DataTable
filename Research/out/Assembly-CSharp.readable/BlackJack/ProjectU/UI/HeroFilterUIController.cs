using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class HeroFilterUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./SortList/ToggleGroup/Rarity/All", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_rarityAll;

	[AutoBind("./SortList/ToggleGroup/Rarity/ULP", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_rarityULP;

	[AutoBind("./SortList/ToggleGroup/Rarity/SSR", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_raritySSR;

	[AutoBind("./SortList/ToggleGroup/Rarity/SR", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_raritySR;

	[AutoBind("./SortList/ToggleGroup/Rarity/R", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_rarityR;

	[AutoBind("./SortList/ToggleGroup/Rarity/N", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_rarityN;

	[AutoBind("./SortList/ToggleGroup/Job/All", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobAll;

	[AutoBind("./SortList/ToggleGroup/Job/TieWei", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobTieWei;

	[AutoBind("./SortList/ToggleGroup/Job/ZhouShi", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobZhouShi;

	[AutoBind("./SortList/ToggleGroup/Job/YiShi", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobYiShi;

	[AutoBind("./SortList/ToggleGroup/Job/YuShi", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobYuShi;

	[AutoBind("./SortList/ToggleGroup/Job/ShenYin", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobShenYin;

	[AutoBind("./SortList/ToggleGroup/Job/XiaKe", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobXiaKe;

	[AutoBind("./SortList/ToggleGroup/Job/Doujiang", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_jobDouJiang;

	[AutoBind("./SortList/ToggleGroup/Job/Rider", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_rider;

	[AutoBind("./SortList/ToggleGroup/Property/All", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyAll;

	[AutoBind("./SortList/ToggleGroup/Property/Fire", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyFire;

	[AutoBind("./SortList/ToggleGroup/Property/Ice", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyIce;

	[AutoBind("./SortList/ToggleGroup/Property/Electricty", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyElectricty;

	[AutoBind("./SortList/ToggleGroup/Property/Light", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyLight;

	[AutoBind("./SortList/ToggleGroup/Property/Shadow", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyShadow;

	[AutoBind("./SortList/ToggleGroup/Property/UnSeen", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyDust;

	[AutoBind("./SortList/ToggleGroup/Property/None", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyNone;

	[AutoBind("./SortList/ToggleGroup/Property/God", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyGod;

	[AutoBind("./SortList/ToggleGroup/Property/Demon", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_propertyDemon;

	[AutoBind("./SortList/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	private FilterRarity FilterRarity { get; set; }

	private FilterCareer FilterCareer { get; set; }

	private FilterProperty FilterProperty { get; set; }

	public event Action<FilterRarity, FilterCareer, FilterProperty> EventOnFilterPanelClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_confirmButton", ConfirmButtonClick);
		SetButtonClickListener("m_closeButton", CloseButtonClick);
		SetToggleValueChangedListener("m_rarityAll", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.All);
			}
		});
		SetToggleValueChangedListener("m_rarityULP", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.ULP);
			}
		});
		SetToggleValueChangedListener("m_raritySSR", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.SSR);
			}
		});
		SetToggleValueChangedListener("m_raritySR", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.SR);
			}
		});
		SetToggleValueChangedListener("m_rarityR", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.R);
			}
		});
		SetToggleValueChangedListener("m_rarityN", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnRarityToggleClick(FilterRarity.N);
			}
		});
		SetToggleValueChangedListener("m_jobAll", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.All);
			}
		});
		SetToggleValueChangedListener("m_jobTieWei", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.TieWei);
			}
		});
		SetToggleValueChangedListener("m_jobZhouShi", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.ZhouShi);
			}
		});
		SetToggleValueChangedListener("m_jobYiShi", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.YiShi);
			}
		});
		SetToggleValueChangedListener("m_jobYuShi", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.YuShi);
			}
		});
		SetToggleValueChangedListener("m_jobShenYin", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.ShenYin);
			}
		});
		SetToggleValueChangedListener("m_jobXiaKe", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.XiaKe);
			}
		});
		SetToggleValueChangedListener("m_jobDouJiang", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.DouJiang);
			}
		});
		SetToggleValueChangedListener("m_rider", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnJobToggleClick(FilterCareer.Rider);
			}
		});
		SetToggleValueChangedListener("m_propertyAll", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.All);
			}
		});
		SetToggleValueChangedListener("m_propertyFire", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Fire);
			}
		});
		SetToggleValueChangedListener("m_propertyIce", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Ice);
			}
		});
		SetToggleValueChangedListener("m_propertyElectricty", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Electricty);
			}
		});
		SetToggleValueChangedListener("m_propertyLight", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Light);
			}
		});
		SetToggleValueChangedListener("m_propertyShadow", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Shadow);
			}
		});
		SetToggleValueChangedListener("m_propertyDust", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Dust);
			}
		});
		SetToggleValueChangedListener("m_propertyNone", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.None);
			}
		});
		SetToggleValueChangedListener("m_propertyGod", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.God);
			}
		});
		SetToggleValueChangedListener("m_propertyDemon", (UIControllerBase p1, bool p2) =>
		{
			if (p2)
			{
				OnPropertyToggleClick(FilterProperty.Demon);
			}
		});
		m_mainUIState.SetToUIStateExtra("Close", p2: true);
	}

	public void UpdatePanelInfo(FilterRarity p1, FilterCareer p2, FilterProperty p3)
	{
		transform.SetAsLastSibling();
		m_mainUIState.SetToUIStateExtra("Show");
		switch (p1)
		{
		case FilterRarity.All:
			m_rarityAll.isOn = true;
			break;
		case FilterRarity.ULP:
			m_rarityULP.isOn = true;
			break;
		case FilterRarity.SSR:
			m_raritySSR.isOn = true;
			break;
		case FilterRarity.SR:
			m_raritySR.isOn = true;
			break;
		case FilterRarity.R:
			m_rarityR.isOn = true;
			break;
		case FilterRarity.N:
			m_rarityN.isOn = true;
			break;
		}
		switch (p2)
		{
		case FilterCareer.All:
			m_jobAll.isOn = true;
			break;
		case FilterCareer.TieWei:
			m_jobTieWei.isOn = true;
			break;
		case FilterCareer.ZhouShi:
			m_jobZhouShi.isOn = true;
			break;
		case FilterCareer.YiShi:
			m_jobYiShi.isOn = true;
			break;
		case FilterCareer.YuShi:
			m_jobYuShi.isOn = true;
			break;
		case FilterCareer.ShenYin:
			m_jobShenYin.isOn = true;
			break;
		case FilterCareer.XiaKe:
			m_jobXiaKe.isOn = true;
			break;
		case FilterCareer.DouJiang:
			m_jobDouJiang.isOn = true;
			break;
		case FilterCareer.Rider:
			m_rider.isOn = true;
			break;
		}
		switch (p3)
		{
		case FilterProperty.All:
			m_propertyAll.isOn = true;
			break;
		case FilterProperty.Fire:
			m_propertyFire.isOn = true;
			break;
		case FilterProperty.Ice:
			m_propertyIce.isOn = true;
			break;
		case FilterProperty.Electricty:
			m_propertyElectricty.isOn = true;
			break;
		case FilterProperty.Light:
			m_propertyLight.isOn = true;
			break;
		case FilterProperty.Shadow:
			m_propertyShadow.isOn = true;
			break;
		case FilterProperty.Dust:
			m_propertyDust.isOn = true;
			break;
		case FilterProperty.None:
			m_propertyNone.isOn = true;
			break;
		case FilterProperty.God:
			m_propertyGod.isOn = true;
			break;
		case FilterProperty.Demon:
			m_propertyDemon.isOn = true;
			break;
		}
	}

	private void ConfirmButtonClick(UIControllerBase p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: false);
		if (EventOnFilterPanelClose != null)
		{
			EventOnFilterPanelClose(FilterRarity, FilterCareer, FilterProperty);
		}
	}

	private void CloseButtonClick(UIControllerBase p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: false);
	}

	private void OnRarityToggleClick(FilterRarity p1)
	{
		FilterRarity = p1;
	}

	private void OnJobToggleClick(FilterCareer p1)
	{
		FilterCareer = p1;
	}

	private void OnPropertyToggleClick(FilterProperty p1)
	{
		FilterProperty = p1;
	}
}
