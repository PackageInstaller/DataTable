using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class UINormalSkinPerformanceCell : AUISelectLoopCell
{
	public struct SkinPerformanceData
	{
		public int performanceId;

		public int tbId;

		public int roleId;

		public int skinId;

		public bool isSkin;
	}

	private MonoNormalVoiceStripItem _monoData;

	private ModelSkin _modelSkin;

	private ModelRole _modelRole;

	private uint _playId;

	private UISkinPerformanceState _uiState;

	private SkinPerformanceData _data;

	private int _curIndex;

	private bool _isLock;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoNormalVoiceStripItem>();
		}
		if (_modelSkin == null)
		{
			_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_curIndex = index;
		_data = (SkinPerformanceData)dataList.get_Item(_curIndex);
		_uiState = (UISkinPerformanceState)_data.performanceId;
		RefreshUI();
	}

	public void RefreshUI()
	{
		UIUtils.SetActive(_monoData.transTag.gameObject, flag: false);
		_isLock = false;
		switch (_uiState)
		{
		case UISkinPerformanceState.RoleSpecialForm:
		{
			RoleSkinsPerformance roleSkinsPerformance2 = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_data.tbId);
			_monoData.txtFunctionName1.SetText((ulong)roleSkinsPerformance2.Explain);
			_monoData.txtFunctionName2.SetText((ulong)roleSkinsPerformance2.Explain);
			break;
		}
		case UISkinPerformanceState.RoleVoice:
		{
			RoleSkinsPerformance roleSkinsPerformance = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_data.tbId);
			PbConfigManager.GetTables().TbVoiceConfig.Get(roleSkinsPerformance.Voice);
			_monoData.txtFunctionName1.SetText((ulong)roleSkinsPerformance.Explain);
			_monoData.txtFunctionName2.SetText((ulong)roleSkinsPerformance.Explain);
			UIUtils.SetActive(_monoData.transTag.gameObject, flag: false);
			_isLock = !_modelSkin.HasRoleSkin(_data.skinId, _data.roleId);
			break;
		}
		case UISkinPerformanceState.WeaponAct:
		{
			WeaponSkinsPerformance weaponSkinsPerformance2 = PbConfigManager.GetTables().TbWeaponSkinsPerformance.Get(_data.tbId);
			_monoData.txtFunctionName1.SetText((ulong)weaponSkinsPerformance2.Explain);
			_monoData.txtFunctionName2.SetText((ulong)weaponSkinsPerformance2.Explain);
			break;
		}
		case UISkinPerformanceState.WeaponEffect:
		{
			WeaponSkinsPerformance weaponSkinsPerformance = PbConfigManager.GetTables().TbWeaponSkinsPerformance.Get(_data.tbId);
			_monoData.txtFunctionName1.SetText((ulong)weaponSkinsPerformance.Explain);
			_monoData.txtFunctionName2.SetText((ulong)weaponSkinsPerformance.Explain);
			break;
		}
		}
		RefreshDec();
		RefreshLock();
		RefreshSelect(IsSelect);
	}

	public void RefreshSelect(bool _isSelect)
	{
		UIUtils.SetActive(_monoData.goNormalRoot, !_isSelect);
		UIUtils.SetActive(_monoData.goIsOnRoot, _isSelect);
		if (_uiState == UISkinPerformanceState.RoleVoice)
		{
			UIUtils.SetActive(_monoData.goGrpPlay, !_isSelect);
			UIUtils.SetActive(_monoData.goGrpPlaying, _isSelect);
		}
		else
		{
			UIUtils.SetActive(_monoData.goGrpPlay, flag: true);
			UIUtils.SetActive(_monoData.goGrpPlaying, flag: false);
		}
	}

	public void RefreshDec()
	{
		if (_uiState == UISkinPerformanceState.RoleVoice)
		{
			UIUtils.SetActive(_monoData.goVoiceDec, !_data.isSkin);
			UIUtils.SetActive(_monoData.goSkinDec, _data.isSkin);
			UIUtils.SetActive(_monoData.goWeaponDec, flag: false);
			UIUtils.SetActive(_monoData.goSkinDec1, _data.isSkin);
			UIUtils.SetActive(_monoData.goWeaponDec1, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.goVoiceDec, flag: false);
			UIUtils.SetActive(_monoData.goSkinDec, flag: true);
			UIUtils.SetActive(_monoData.goWeaponDec, flag: false);
			UIUtils.SetActive(_monoData.goSkinDec1, flag: true);
			UIUtils.SetActive(_monoData.goWeaponDec1, flag: false);
		}
	}

	public void RefreshLock()
	{
		if (_uiState == UISkinPerformanceState.RoleVoice)
		{
			UIUtils.SetActive(_monoData.goLockIcon, _isLock);
			UIUtils.SetActive(_monoData.goLockIcon1, _isLock);
			UIUtils.SetActive(_monoData.goPlayIcon, !_isLock);
			UIUtils.SetActive(_monoData.goPlayIcon1, !_isLock);
		}
		else
		{
			UIUtils.SetActive(_monoData.goLockIcon, flag: false);
			UIUtils.SetActive(_monoData.goLockIcon1, flag: false);
			UIUtils.SetActive(_monoData.goPlayIcon, flag: true);
			UIUtils.SetActive(_monoData.goPlayIcon1, flag: true);
		}
	}

	public override bool ClickCheck()
	{
		if (!_isLock)
		{
			return !IsSelect;
		}
		return false;
	}

	public override void OnSelected(bool isSelect)
	{
		RefreshSelect(isSelect);
	}

	public override void OnClick()
	{
		if (IsSelect)
		{
			Signals.Get<RoleWeaponPerformanceListOnClick>().Dispatch(_curIndex);
		}
	}
}
