using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SelectAiPanelController : APanelController
{
	private enum LanguageId
	{
		NoAi = 230
	}

	private MonoSelectAiPanelController monoData;

	private List<AiData> _lstAiData;

	private ComHeroHeadFrameItemCell _curHeadItemCell;

	private ComHeroHeadFrameItem _curHeadItem;

	private int _curIndex;

	private int _selectAiId;

	protected override void OnOpen()
	{
		_lstAiData = CollectionPool<List<AiData>, AiData>.Get();
		_curHeadItem = monoData.ComHeroHeadFrameItem.GetComponent<ComHeroHeadFrameItem>();
		SelectAiParam selectAiParam = Data as SelectAiParam;
		_selectAiId = selectAiParam.aiId;
		LoadAiList();
	}

	protected override void OnClose()
	{
		if (_lstAiData != null)
		{
			CollectionPool<List<AiData>, AiData>.Release(_lstAiData);
			_lstAiData = null;
		}
		_curHeadItem = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void LoadAiList()
	{
		monoData.scrollAi.Clear();
		_lstAiData.Clear();
		_curIndex = 0;
		foreach (AITeamConfig data in PbConfigManager.GetTables().TbAITeamConfig.DataList)
		{
			if (data.IfShow)
			{
				AiData item = new AiData
				{
					selected = false,
					aiCfgId = data.Id,
					lstAi = new int[data.AiRoleId.Count]
				};
				for (int i = 0; i < item.lstAi.Length; i++)
				{
					item.lstAi[i] = data.AiRoleId.get_Item(i);
				}
				_lstAiData.Add(item);
				if (data.Id == _selectAiId)
				{
					_curIndex = _lstAiData.Count - 1;
				}
			}
		}
		UIUtils.SetActive(monoData.grpInfo.gameObject, _lstAiData.Count > 0);
		UIUtils.SetActive(monoData.grpGray.gameObject, _lstAiData.Count <= 0);
		UIUtils.SetActive(monoData.btnConfirm.gameObject, _lstAiData.Count > 0);
		if (_lstAiData.Count <= 0)
		{
			monoData.txtGray.SetText(Util.EnumValue(LanguageId.NoAi));
			return;
		}
		monoData.scrollAi.SetUpdateFunc(UpdateAiCell);
		monoData.scrollAi.UpdateScrollView(_lstAiData);
		SelectAi(_curIndex);
	}

	private void UpdateAiCell(int index, AUILoopCell cell)
	{
		AiData aiData = _lstAiData.get_Item(index);
		ComHeroHeadFrameItemCell headCell = cell as ComHeroHeadFrameItemCell;
		AIRoleConfig aIRoleConfig = PbConfigManager.GetTables().TbAIRoleConfig.Get(aiData.lstAi[0]);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(aIRoleConfig.RoleId);
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		headCell.headFrameItem.InitHeadIconInfo(roleAvatarConfig.SIcon, () =>
		{
			if (!headCell.headFrameItem.Selected)
			{
				if (_curHeadItemCell != null)
				{
					_curHeadItemCell.headFrameItem.DoSelect(isSelected: false);
				}
				headCell.headFrameItem.DoSelect(isSelected: true);
				SelectAi(index);
				_curHeadItemCell = headCell;
			}
		});
		if (index == _curIndex)
		{
			if (_curHeadItemCell != null)
			{
				_curHeadItemCell.headFrameItem.DoSelect(isSelected: false);
			}
			headCell.headFrameItem.DoSelect(isSelected: true);
			SelectAi(index);
			_curHeadItemCell = headCell;
		}
	}

	private void SelectAi(int index)
	{
		_curIndex = index;
		AiData aiData = _lstAiData.get_Item(index);
		for (int i = 0; i < aiData.lstAi.Length; i++)
		{
			AIRoleConfig aIRoleConfig = PbConfigManager.GetTables().TbAIRoleConfig.Get(aiData.lstAi[i]);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(aIRoleConfig.RoleId);
			if (i == 0)
			{
				RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
				_curHeadItem.InitHeadIconInfo(roleAvatarConfig.SIcon);
			}
		}
		AITeamConfig aITeamConfig = PbConfigManager.GetTables().TbAITeamConfig.Get(_lstAiData.get_Item(index).aiCfgId);
		monoData.txtExplian.SetTBText(aITeamConfig.Name);
		bool flag = _selectAiId == aITeamConfig.Id;
		UIUtils.SetActive(monoData.btnConfirm.gameObject, !flag);
		UIUtils.SetActive(monoData.grpGray.gameObject, flag);
	}

	private void OnButtonConfirmClick()
	{
		if (Data is SelectAiParam selectAiParam)
		{
			ModelFacade4Lobby.GetModel<ModelRoom>().CS_AllotRobot(selectAiParam.posId, _lstAiData.get_Item(_curIndex).aiCfgId);
		}
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSelectAiPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnButtonConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnButtonConfirmClick);
	}
}
