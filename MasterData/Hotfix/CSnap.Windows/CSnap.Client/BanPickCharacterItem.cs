using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class BanPickCharacterItem : AUILoopCell
{
	private MonoBanPickCharacterItem monoData;

	private int _dataId;

	private UIButton _btnMain;

	public override void OnInitCell()
	{
		monoData = GetComponent<MonoBanPickCharacterItem>();
		_btnMain = GetComponent<UIButton>();
		_btnMain.onClick.AddListener(OnClick);
	}

	public override void OnReleaseCell()
	{
		_btnMain.onClick.RemoveListener(OnClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_dataId = (int)dataList.get_Item(index);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_dataId);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, monoData.imgIcon);
		string language = LocalizationManager.Instance.GetLanguage((ulong)roleBaseConfig.Name.Value);
		monoData.txtName.SetText(language);
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		bool roleAvailable = model.GetRoleAvailable(_dataId, out var isInTrial);
		UIUtils.SetActive(monoData.goUnlock, roleAvailable);
		UIUtils.SetActive(monoData.goLock, !roleAvailable);
		UIUtils.SetActive(monoData.goTrial, isInTrial);
		UIUtils.SetActive(monoData.goAmount, flag: false);
		model.GetSelfRoleSelection(out var roleId, out var _);
		bool flag = roleId == _dataId;
		_btnMain.interactable = !flag;
		UIUtils.SetActive(monoData.goSelect, roleId == _dataId);
	}

	private void OnClick()
	{
		ModelFacade4Lobby.GetModel<ModelBanPick>().ReqSelectRole(_dataId);
	}
}
