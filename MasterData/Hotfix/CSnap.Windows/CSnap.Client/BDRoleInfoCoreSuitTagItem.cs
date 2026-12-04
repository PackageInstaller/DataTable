using CSnap.Core;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class BDRoleInfoCoreSuitTagItem : AUIItemView
{
	private MonoBDRoleInfoCoreSuitTagItem _monoData;

	private UIButton _button;

	private int _id;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDRoleInfoCoreSuitTagItem>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
	}

	protected override void OnOpen()
	{
		BindUI();
		_button.onClick.AddListener(OnBtnClick);
	}

	protected override void OnClose()
	{
		_button.onClick.RemoveListener(OnBtnClick);
	}

	public void SetData(int id)
	{
		_id = id;
		BindUI();
		SkillPassiveSet skillPassiveSet = PbConfigManager.GetTables().TbSkillPassiveSet.Get(_id);
		if (skillPassiveSet != null)
		{
			_monoData.txtSuitName.SetTBText(skillPassiveSet.Name);
			SkillPassiveTag skillPassiveTag = PbConfigManager.GetTables().TbSkillPassiveTag.Get(skillPassiveSet.Icon);
			if (skillPassiveTag != null)
			{
				UIUtils.SetColor(_monoData.imgSuitBg, skillPassiveTag.Color);
			}
		}
	}

	private void OnBtnClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, 0, _id);
	}
}
