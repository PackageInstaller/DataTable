using System.Collections.Generic;
using System.Linq;
using Model;
using cfg.common;

namespace CSnap.Client;

public class BDCompRolePanelController : BDCompPanelBase
{
	private enum LanguageID
	{
		CDTips = 12058,
		RoleBD = 13102,
		BdSetRecommend = 13103,
		Exclusive = 13104
	}

	private enum UIStyle
	{
		RoleBD,
		BdSetRecommend
	}

	private MonoBDCompRolePanelController monoData;

	private ModelBDComp _modelBDComp;

	private List<CommonTabData> _tabInfo = new List<CommonTabData>();

	private List<int> _bdList = new List<int>();

	private List<CommonTabData> _listTopTab = new List<CommonTabData>();

	private List<CommonTabData> _bdSetTab = new List<CommonTabData>();

	private int _selBdId;

	private int _SelBdRole;

	private UIStyle _uiStyle;

	private int _bdSetIndex;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<ScreenLeftTabChangeSignal>().AddListener(OnScreenLeftTabChangeSignal);
		_uiStyle = UIStyle.RoleBD;
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
		if (Data != null)
		{
			OpenBDCompData openBDCompData = (OpenBDCompData)Data;
			_SelBdRole = openBDCompData.param;
		}
		else
		{
			_SelBdRole = 0;
		}
		RefreshLeftTab();
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<ScreenLeftTabChangeSignal>().RemoveListener(OnScreenLeftTabChangeSignal);
		for (int i = 0; i < _tabInfo.Count; i++)
		{
			_modelBDComp.LookRoleBDComp(_tabInfo.get_Item(i).index);
		}
	}

	protected override void __RefreshUI(int arg1, int arg2)
	{
		_SelBdRole = arg2;
		RefreshLeftTab();
	}

	private void RefreshLeftTab()
	{
		_tabInfo.Clear();
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		List<RoleSort> listSort = new List<RoleSort>();
		model.GetRoleList(ref listSort);
		listSort.Sort(_modelBDComp.BDTabSort);
		for (int i = 0; i < listSort.Count; i++)
		{
			RoleSort roleSort = listSort.get_Item(i);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSort.id);
			CommonTabData commonTabData = new CommonTabData(roleSort.id, (ulong)roleBaseConfig.Name.Value);
			commonTabData.redDot = "MAIN_BDCOMPENDIUM/ROLE_MUL";
			commonTabData.redParam = roleSort.id;
			_tabInfo.Add(commonTabData);
		}
		int num = 0;
		for (int j = 0; j < _tabInfo.Count; j++)
		{
			if (_tabInfo.get_Item(j).index == _SelBdRole)
			{
				num = j;
				break;
			}
		}
		monoData.scrollList.UpdateScrollView(_tabInfo, num);
		monoData.scrollList.SetSelectChangeCallback(OnClickTab);
		monoData.scrollList.SetScrollTo(num);
		OnClickTab(-1, num);
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_SelBdRole = _tabInfo.get_Item(newIndex).index;
			_modelBDComp.LookRoleBDComp(_SelBdRole);
			RefreshStyle();
		}
	}

	private void RefreshStyle()
	{
		int num = 0;
		_listTopTab.Clear();
		_listTopTab.Add(new CommonTabData(0, Util.EnumValue(LanguageID.RoleBD)));
		_listTopTab.Add(new CommonTabData(1, Util.EnumValue(LanguageID.BdSetRecommend)));
		monoData.scrollTopTab.UpdateScrollView(_listTopTab, num);
		monoData.scrollTopTab.SetSelectChangeCallback(OnScrollTopTabCallback);
		OnScrollTopTabCallback(-1, num);
	}

	private void RefreshBDUIStyle()
	{
		switch (_uiStyle)
		{
		case UIStyle.RoleBD:
			UIUtils.SetActive(monoData.txtSuitDes.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollBdSetTab.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTitleDes.gameObject, flag: false);
			RefreshBDList();
			break;
		case UIStyle.BdSetRecommend:
			UIUtils.SetActive(monoData.txtSuitDes.gameObject, flag: true);
			UIUtils.SetActive(monoData.scrollBdSetTab.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTitleDes.gameObject, flag: true);
			RefreshBdSetRecommend();
			break;
		}
	}

	private void RefreshBDList()
	{
		_bdList.Clear();
		_bdList = _modelBDComp.GetRoleBDInfo(_SelBdRole).ToList();
		_bdList.Sort(_modelBDComp.BDCompShowSort);
		monoData.scrollDetails.Clear();
		if (_bdList.Count > 0)
		{
			int num = 0;
			monoData.scrollDetails.UpdateScrollView(_bdList, num);
			monoData.scrollDetails.SetScrollTo(num);
			monoData.scrollDetails.SetSelectChangeCallback(OnBDSelectChangeCallback);
			OnBDSelectChangeCallback(-1, num);
		}
	}

	private void RefreshBdSetRecommend()
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_SelBdRole);
		if (roleBaseConfig == null)
		{
			return;
		}
		monoData.txtSuitDes.SetTBText(roleBaseConfig.BdCollocationDes);
		_bdSetTab.Clear();
		for (int i = 0; i < roleBaseConfig.BdCollocation.Count; i++)
		{
			SkillPassiveCollocation skillPassiveCollocation = PbConfigManager.GetTables().TbSkillPassiveCollocation.Get(roleBaseConfig.BdCollocation.get_Item(i));
			if (skillPassiveCollocation != null)
			{
				_bdSetTab.Add(new CommonTabData(roleBaseConfig.BdCollocation.get_Item(i), (ulong)skillPassiveCollocation.Name.Value));
			}
		}
		int num = 0;
		monoData.scrollBdSetTab.UpdateScrollView(_bdSetTab, num);
		monoData.scrollBdSetTab.SetSelectChangeCallback(OnScrollBdSetTabCallback);
		OnScrollBdSetTabCallback(-1, num);
	}

	private void RefreshBdSetRecommendInfo()
	{
		SkillPassiveCollocation skillPassiveCollocation = PbConfigManager.GetTables().TbSkillPassiveCollocation.Get(_bdSetIndex);
		if (skillPassiveCollocation != null)
		{
			monoData.txtTitleDes.SetTBText(skillPassiveCollocation.Des);
			_bdList.Clear();
			_bdList = skillPassiveCollocation.BdGroupList.ToList();
			_bdList.Sort(_modelBDComp.BDCompShowSort);
			monoData.scrollDetails.Clear();
			if (_bdList.Count > 0)
			{
				int num = 0;
				monoData.scrollDetails.UpdateScrollView(_bdList, num);
				monoData.scrollDetails.SetScrollTo(num);
				monoData.scrollDetails.SetSelectChangeCallback(OnBDSelectChangeCallback);
				OnBDSelectChangeCallback(-1, num);
			}
		}
	}

	private void RefreshBDDetail()
	{
		BDComDetailItem component = monoData.BDComDetailItem.GetComponent<BDComDetailItem>();
		if (!(component == null))
		{
			component.SetData(_selBdId);
		}
	}

	private void OnScreenLeftTabChangeSignal(string screenId, int roleId)
	{
		if (!(screenId == ScreenId))
		{
			return;
		}
		int i = 0;
		for (int count = _tabInfo.Count; i < count; i++)
		{
			if (_tabInfo.get_Item(i).index == roleId)
			{
				monoData.scrollList.SetSelect(i);
				break;
			}
		}
	}

	private void OnBDSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_selBdId = _bdList.get_Item(newIndex);
			RefreshBDDetail();
		}
	}

	private void OnScrollTopTabCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_uiStyle = (UIStyle)_listTopTab.get_Item(newIndex).index;
			RefreshBDUIStyle();
		}
	}

	private void OnScrollBdSetTabCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_bdSetIndex = _bdSetTab.get_Item(newIndex).index;
			RefreshBdSetRecommendInfo();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDCompRolePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
