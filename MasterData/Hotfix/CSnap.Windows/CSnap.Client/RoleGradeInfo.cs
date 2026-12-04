using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleGradeInfo : AUIItemView
{
	private MonoRoleGradeInfo _monoData;

	private ModelRole _modelRole;

	[SerializeField]
	private Image img_SelectLight;

	private int _roleId;

	private bool _owned;

	private RoleInfo _roleInfo;

	private bool _isMax;

	private string Color_Outline_Max = "fff897";

	private string Color_Outline_Normal = "36ffbb";

	private string Color_Icon_Max = "fffbc7";

	private string Color_Icon_Normal = "ffffff";

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoRoleGradeInfo>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		_monoData.btnProgress.onClick.AddListener(OnProgressBtnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnProgress.onClick.RemoveListener(OnProgressBtnClick);
	}

	public void RefreshCurGradeInfo(int roleId)
	{
		_roleId = roleId;
		bool flag = _modelRole.TryGetRole(roleId, out _roleInfo);
		_owned = flag && _roleInfo.IsOwned();
		_isMax = _modelRole.IsMaxGrade(roleId);
		UIUtils.SetActive(_monoData.goProgressLv, flag: false);
		UIUtils.SetActive(_monoData.imgAddExp.gameObject, flag: false);
		UIUtils.SetActive(_monoData.imgAddGradeExp.gameObject, flag: false);
		_monoData.txtLv.SetText(IntToStringCache.ToStringCached(_owned ? _roleInfo.grade : 0));
		RefreshProgress();
		_monoData.btnProgress.interactable = _owned && !_isMax;
	}

	private void RefreshProgress()
	{
		UIUtils.SetActive(_monoData.imgMaxGradeExp.gameObject, _isMax);
		UIUtils.SetActive(_monoData.imgCurExp.gameObject, !_isMax);
		UIUtils.SetImageColor(_monoData.imgProgressBg, _isMax ? Color_Outline_Max : Color_Outline_Normal);
		UIUtils.SetImageColor(_monoData.imgIcon, _isMax ? Color_Icon_Max : Color_Icon_Normal);
		UIUtils.SetImageColor(img_SelectLight, _isMax ? Color_Icon_Max : Color_Icon_Normal);
		if (!_owned)
		{
			_monoData.imgCurExp.fillAmount = 0f;
			return;
		}
		if (_isMax)
		{
			_monoData.imgMaxGradeExp.fillAmount = 1f;
			return;
		}
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(_roleId, _roleInfo.grade + 1);
		if (roleGrade == null)
		{
			_monoData.imgCurExp.fillAmount = 1f;
			return;
		}
		long gradeExp = _roleInfo.gradeExp;
		int affection = roleGrade.Affection;
		_monoData.imgCurExp.fillAmount = (float)gradeExp / (float)affection;
	}

	private void OnProgressBtnClick()
	{
		_modelRole.ShowRoleUpgradeWindow(_roleId);
	}
}
