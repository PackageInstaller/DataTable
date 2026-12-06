using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StrengthResItemCtrl : HotBehaviour
{
	public Text ResCount;

	public RawImage ResIcon;

	public Text Name;

	public GameObject UsePannel;

	public Text UseNum;

	public UIButtonLongPress AddResBtn;

	public UIButtonLongPress SubResBtn;

	public Image RarityLine;

	private const int _xydId = 4002;

	private StrengthPanelContral _strengthPanelContral;

	private IReadOnlyDictionary<string, string> _xydConfig;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _xydUseConfig;

	private List<int> _xydUseIdList;

	public ResourceModel itemResourseModel { get; set; }

	public int haveUseTime { get; set; }

	public int nextPerNum { get; private set; }

	public int haveChooseNum { get; private set; }

	public int nextPerRecoverPower { get; private set; }

	public int haveChoosePower { get; private set; }

	public static StrengthResItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/StrengthResItem.prefab", -1, string.Empty).GetHotComponent<StrengthResItemCtrl>();
	}

	private void Awake()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged += ChangeRes;
		}
	}

	private void OnDestroy()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == itemResourseModel.r_id)
		{
			ResCount.text = LogicUtils.ConvertResNumToString(resModel.r_num - haveChooseNum);
			ResourceModel resById = ClientCache.GetResourceContainer().GetResById(resModel.r_id);
			if (resById.r_id != -1)
			{
				itemResourseModel = resById;
			}
		}
	}

	public void InitResUI(string resParam, StrengthPanelContral strengthPanelContral)
	{
		_strengthPanelContral = strengthPanelContral;
		string[] array = resParam.Split('-');
		int num = int.Parse(array[1]);
		itemResourseModel = ClientCache.GetResourceContainer().GetResById(num);
		if (itemResourseModel.r_id == -1)
		{
			itemResourseModel.r_type = int.Parse(array[0]);
			itemResourseModel.r_id = num;
			itemResourseModel.r_num = 0L;
		}
		ShowResIcon();
		ShowResRarity();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicResInfo = LogicCache.DicResInfo;
		if (num != 4002)
		{
			nextPerNum = int.Parse(array[2]);
			nextPerRecoverPower = int.Parse(dicResInfo.get_Item(num).get_Item("paras").Split(';')[0]) * nextPerNum;
		}
		else
		{
			InitXydUseList();
		}
		string text = dicResInfo.get_Item(num).get_Item("name");
		Name.text = text;
		RefreshItemCount();
		AddResBtn.onClick.AddListener(OnClickAddRes);
		SubResBtn.onClick.AddListener(OnClickSubRes);
	}

	private void ShowResIcon(string size = "96")
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(itemResourseModel.r_id);
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res" + size + "/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
	}

	private void ShowResRarity()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(itemResourseModel.r_id);
		LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
	}

	public void OnClickAddRes()
	{
		if (CheckXydThisPerNum(0) && CheckResIsEnough() && _strengthPanelContral.OnClickResCheckPowerCallBack(this))
		{
			haveUseTime++;
			haveChooseNum += nextPerNum;
			haveChoosePower += nextPerRecoverPower;
			RefreshItemCount();
			_strengthPanelContral.RefreshStrengthPanel();
		}
	}

	public void OnClickSubRes()
	{
		if (CheckXydThisPerNum(-1))
		{
			haveUseTime--;
			haveChooseNum -= nextPerNum;
			haveChoosePower -= nextPerRecoverPower;
			RefreshItemCount();
			_strengthPanelContral.RefreshStrengthPanel();
		}
	}

	private void RefreshItemCount()
	{
		UsePannel.SetActive(haveChooseNum > 0);
		UseNum.text = haveChooseNum.ToString();
		if (itemResourseModel.r_id != -1)
		{
			ChangeRes(itemResourseModel);
		}
		else
		{
			ResCount.text = "0";
		}
	}

	public void OnClickClear()
	{
		haveUseTime = 0;
		haveChooseNum = 0;
		haveChoosePower = 0;
		RefreshItemCount();
	}

	private void InitXydUseList()
	{
		_xydConfig = LogicCache.DicXydConfig.get_Item(0);
		_xydUseConfig = LogicCache.DicXydUseId;
		string[] array = _xydConfig.get_Item("daily_useid").Split(';');
		_xydUseIdList = new List<int>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			_xydUseIdList.Add(int.Parse(s));
		}
	}

	private bool CheckXydThisPerNum(int changeTime)
	{
		if (itemResourseModel.r_id != 4002)
		{
			return true;
		}
		if (haveUseTime <= 0 && changeTime < 0)
		{
			return false;
		}
		int num = LocalPlayer.inst.model.use_xyd_time + haveUseTime + changeTime;
		if (int.Parse(_xydConfig.get_Item("max_usetime")) == 0 && num >= _xydUseIdList.Count)
		{
			nextPerNum = int.Parse(_xydUseConfig.get_Item(int.Parse(_xydConfig.get_Item("top_limit_id"))).get_Item("xyd_usenum"));
			nextPerRecoverPower = int.Parse(_xydUseConfig.get_Item(int.Parse(_xydConfig.get_Item("top_limit_id"))).get_Item("recover_strength"));
			return true;
		}
		if (num < _xydUseIdList.Count)
		{
			nextPerNum = int.Parse(_xydUseConfig.get_Item(_xydUseIdList.get_Item(num)).get_Item("xyd_usenum"));
			nextPerRecoverPower = int.Parse(_xydUseConfig.get_Item(_xydUseIdList.get_Item(num)).get_Item("recover_strength"));
			return true;
		}
		if (haveUseTime != 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1049"));
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1044"));
		}
		return false;
	}

	private bool CheckResIsEnough()
	{
		int num = (int)itemResourseModel.r_num;
		int num2 = num - haveChooseNum - nextPerNum;
		if (num2 >= 0)
		{
			return true;
		}
		if (itemResourseModel.r_id == 4002)
		{
			int needXydNum = -num2;
			GuideAwzToXyd(needXydNum);
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("807"));
		}
		return false;
	}

	private void GuideAwzToXyd(int needXydNum)
	{
		int num = int.Parse(LogicCache.DicDrawCardConfig.get_Item(0).get_Item("awz_to_dyq_rate"));
		int needAwz = Mathf.CeilToInt(needXydNum / num);
		AlertManager.ShowModal(string.Format(HotBehaviour.LANG("411"), needAwz, needXydNum), () =>
		{
			ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
			ResourceModel resById = resourceContainer.GetResById(4003);
			if (resById.r_num < needAwz)
			{
				AlertManager.ShowModal(HotBehaviour.LANG("1584"), () =>
				{
					GotoManager.CheckGotoCondition(GotoType.Shop, "1", null);
				}, null, string.Empty, string.Empty);
			}
			else
			{
				Dictionary<string, object> data = new Dictionary<string, object> { ["awz"] = needAwz };
				RpcClient.inst.RpcWait("main.logic_res.on_awz_dyq", data, (object rst) =>
				{
				}, (string err) =>
				{
					AlertManager.ShowMini(err);
				});
			}
		}, null, string.Empty, string.Empty);
	}
}
