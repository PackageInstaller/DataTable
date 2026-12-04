#define LOG_PUBLISH
using System.Linq;
using CSnap.Core;
using GamePlay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class DropSelectRoleBDInfo : BaseDropSelectItemInfo
{
	private MonoBattleDropBDPickBtnItem monodata;

	private UIButton SelectBtn;

	private NewBDCardIconItem BDIconItem;

	private DropItemBtnHudPanelController.DropSelectItemCallBack mSelectCallBack;

	private int _dropItemID;

	private uint _dropItemEntityID;

	private int _actualId;

	public int DropItemID => _dropItemID;

	public uint DropItemEntityID => _dropItemEntityID;

	public override EDropItemTypeEnum GetDropItemType()
	{
		return EDropItemTypeEnum.SpecialBD;
	}

	public void InitByDropItemID(int dropItemID, uint dropItemEntityID, DropItemBtnHudPanelController.DropSelectItemCallBack callBack)
	{
		if (monodata == null)
		{
			monodata = gameObject.GetComponent<MonoBattleDropBDPickBtnItem>();
			SelectBtn = GetComponent<UIButton>();
			SelectBtn.onClick.AddListener(OnClick);
			BDIconItem = monodata.goRoleBDCardIconItem.GetComponent<NewBDCardIconItem>();
			BDIconItem.Init();
			monodata.btnDesc.onClick.AddListener(OnClickDesc);
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_dropItemID = dropItemID;
		_dropItemEntityID = dropItemEntityID;
		_actualId = world.GetEntity(_dropItemEntityID).GetComponent<DropItemNetDataComponent>().ActualId;
		mSelectCallBack = callBack;
		DropItemConfig dropItemConfig = PbConfigManager.GetTables().TbDropItemConfig.Get(_dropItemID);
		if (dropItemConfig == null)
		{
			Log.Error($"[InteractSelectItemInfo]DropItemId {_dropItemID} Not Find in DropItemConfig!!! ");
		}
		else
		{
			if (dropItemConfig.DropType != EDropItemTypeEnum.SpecialBD)
			{
				return;
			}
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(_actualId);
			if (passiveSkillGroup == null)
			{
				return;
			}
			EItemQuality gradeLevel = (EItemQuality)passiveSkillGroup.GradeLevel;
			Color32 qualityColor = UIUtils.GetQualityColor(gradeLevel, isBg: true);
			qualityColor.a = 50;
			monodata.imgBgQuality.color = qualityColor;
			monodata.imgBgQuality2.color = UIUtils.GetQualityColor(gradeLevel, false);
			int roleBaseID = passiveSkillGroup.RoleBaseID;
			BDIconItem.ShowItemView(passiveSkillGroup);
			ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.Keys.Contains(roleBaseID)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(roleBaseID));
			monodata.txtName.SetText(text);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseID);
			if (roleBaseConfig == null)
			{
				Log.Error($"TbRoleBase Null {roleBaseID}");
				return;
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig == null)
			{
				Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
				return;
			}
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monodata.imgRole);
			gameObject.SetActive(value: true);
		}
	}

	private void OnClick()
	{
		mSelectCallBack?.Invoke(_dropItemID, _actualId, _dropItemEntityID);
	}

	private void OnClickDesc()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleBDCardChoosePanelController", new RoleBDCardChoosePanelData
		{
			bdId = _actualId,
			dropEntityId = _dropItemEntityID
		});
	}

	public override void Clear()
	{
		mSelectCallBack = null;
		_dropItemID = -1;
		gameObject.SetActive(value: false);
	}
}
