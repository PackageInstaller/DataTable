#define LOG_PUBLISH
using System.Linq;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using GamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class DropSelectItemInfo : BaseDropSelectItemInfo
{
	public Transform ItemIconTrans;

	public Transform InteractIconTrans;

	public Image ItemIconImage;

	public Image InteractIconImage;

	public UITextMeshPro ItemNameText;

	public Button SelectBtn;

	private DropItemBtnHudPanelController.DropSelectItemCallBack mSelectCallBack;

	private int _dropItemID;

	private uint _dropItemEntityID;

	private int _actualId;

	public int DropItemID => _dropItemID;

	public uint DropItemEntityID => _dropItemEntityID;

	public void InitByDropItemID(int dropItemID, uint dropItemEntityID, DropItemBtnHudPanelController.DropSelectItemCallBack callBack)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_dropItemID = dropItemID;
		_dropItemEntityID = dropItemEntityID;
		_actualId = world.GetEntity(_dropItemEntityID).GetComponent<DropItemNetDataComponent>().ActualId;
		mSelectCallBack = callBack;
		DropItemConfig dropItemConfig = PbConfigManager.GetTables().TbDropItemConfig.Get(_dropItemID);
		if (dropItemConfig == null)
		{
			Log.Error($"[InteractSelectItemInfo]DropItemId {_dropItemID} Not Find in DropItemConfig!!! ");
			return;
		}
		int num = dropItemConfig.Name;
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		string spritePath;
		if (dropItemConfig.DropType == EDropItemTypeEnum.SpecialBD)
		{
			int actualId = world.GetEntity(_dropItemEntityID).GetComponent<DropItemNetDataComponent>().ActualId;
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(actualId);
			if (passiveSkillGroup != null)
			{
				Entity entity = PawnUtil.LocalRoleEntity(world);
				if (entity == null)
				{
					return;
				}
				spritePath = tables.TBIcon.DataMap.get_Item(passiveSkillGroup.SkillGroupIconID).SpritePath;
				num = ((!passiveSkillGroup.SkillGroupName.Keys.Contains((int)entity.ID)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item((int)entity.ID));
			}
			else
			{
				CSnapLogInstance.Error($"[InteractSelectItemInfo] bd Can't Find In PassiveSkillGroup bdId:{actualId}");
				spritePath = tables.TBIcon.DataMap.get_Item(dropItemConfig.Icon).SpritePath;
				num = dropItemConfig.Name;
			}
		}
		else
		{
			spritePath = tables.TBIcon.DataMap.get_Item(dropItemConfig.Icon).SpritePath;
		}
		ItemNameText.SetText((ulong)num);
		ItemIconImage.sprite = AssetFacade4Battle.LoadSprite(spritePath);
		SelectBtn.onClick.AddListener(OnClick);
		gameObject.SetActive(value: true);
	}

	private void OnClick()
	{
		mSelectCallBack?.Invoke(_dropItemID, _actualId, _dropItemEntityID);
	}

	private void OnClickDesc()
	{
	}

	public override void Clear()
	{
		SelectBtn.onClick.RemoveListener(OnClick);
		mSelectCallBack = null;
		_dropItemID = -1;
		gameObject.SetActive(value: false);
	}
}
