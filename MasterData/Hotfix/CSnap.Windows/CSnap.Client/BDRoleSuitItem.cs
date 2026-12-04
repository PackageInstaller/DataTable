using System.Collections;
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class BDRoleSuitItem : AUILoopCell
{
	private MonoBDRoleSuitItem _monoData;

	private UIButton _button;

	private int _roleId;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDRoleSuitItem>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		_button.onClick.AddListener(OnClick);
	}

	public override void OnReleaseCell()
	{
		_button.onClick.RemoveListener(OnClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_roleId = (int)dataList.get_Item(index);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (roleBaseConfig != null)
		{
			_monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig != null)
			{
				UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, _monoData.rawimgRole);
			}
		}
	}

	private void OnClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BDRoleInfoPanelController", new BDRoleInfoPanelData(_roleId));
	}
}
