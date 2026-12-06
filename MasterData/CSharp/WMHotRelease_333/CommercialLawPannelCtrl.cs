using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommercialLawPannelCtrl : WMBaseDialog
{
	public TextMeshProUGUI OperatingEnvironment;

	public TextMeshProUGUI PayLimit;

	public TextMeshProUGUI CustomerService;

	public TextMeshProUGUI GameConsulting;

	public GameObject[] Panels;

	public Toggle[] Toggles;

	public static CommercialLawPannelCtrl GetDialog()
	{
		CommercialLawPannelCtrl commercialLawPannelCtrl = LogicUtils.AddChild<CommercialLawPannelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/CommercialLawPannel.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(commercialLawPannelCtrl.transform);
		return commercialLawPannelCtrl;
	}

	public void Show(int nomalIndex = 0)
	{
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicCommonConfig = LogicCache.DicCommonConfig;
		OperatingEnvironment.text = dicCommonConfig.get_Item("operating_environment").get_Item("value");
		PayLimit.text = dicCommonConfig.get_Item("pay_limit").get_Item("value");
		CustomerService.text = dicCommonConfig.get_Item("customer_service").get_Item("value");
		GameConsulting.text = dicCommonConfig.get_Item("game_consulting").get_Item("value");
		Toggles[0].onValueChanged.AddListener(FinalAccountsChanged);
		Toggles[1].onValueChanged.AddListener(CommercialLawChanged);
		Toggles[nomalIndex].isOn = true;
	}

	private void FinalAccountsChanged(bool isActive)
	{
		Panels[0].SetActive(isActive);
		Toggles[0].transform.GetChild(1).gameObject.SetActive(isActive);
	}

	private void CommercialLawChanged(bool isActive)
	{
		Panels[1].SetActive(isActive);
		Toggles[1].transform.GetChild(1).gameObject.SetActive(isActive);
	}

	public void Hide()
	{
		HideDialog();
	}
}
