using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class AssetShow_loadingbroder : AUIItemView
{
	private MonoAssetShow_loadingbroder _monoData;

	private ComUserLoadingBroderItemView _loadingBroderItemView;

	public void SetData(int id)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoAssetShow_loadingbroder>();
		}
		if (_loadingBroderItemView == null)
		{
			_loadingBroderItemView = _monoData.ComUserLoadingBroderItem.GetComponent<ComUserLoadingBroderItemView>();
		}
		_loadingBroderItemView.Refresh(id);
		int curRoleId = ModelFacade4All.GetModel<ModelTroop>().CurRoleId;
		Tables tables = PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(curRoleId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get((roleBaseConfig?.AvatarId).Value);
		if (roleAvatarConfig != null)
		{
			UIUtils.SetImageAsync(roleAvatarConfig.RoleLdCard, _monoData.rawimgRoleCard);
		}
	}
}
