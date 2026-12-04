using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class BattleResultBDDetailCell : AUIItemView
{
	private MonoBattleResultBDDetailCell monoData;

	private ComResultBDItemView normalBDItem;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultBDDetailCell>();
			normalBDItem = monoData.ComResultBDItem.GetComponent<ComResultBDItemView>();
		}
	}

	public void SetData(int bdId, int roleBaseId)
	{
		if (bdId == 0)
		{
			SetEmpty();
			return;
		}
		UIUtils.SetActive(monoData.grpNone.gameObject, flag: false);
		UIUtils.SetActive(monoData.grpTop.gameObject, flag: true);
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			return;
		}
		bool flag = passiveSkillGroup.RoleBaseID != 0;
		UIUtils.SetActive(monoData.goRoleBD, flag);
		UIUtils.SetActive(monoData.goNormalBD, !flag);
		if (flag)
		{
			if (passiveSkillGroup.SkillGroupIconID > 0)
			{
				UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgRoleBdIcon);
			}
			monoData.imgQuality.color = UIUtils.GetQualityColor(passiveSkillGroup.GradeLevel);
		}
		else if (normalBDItem != null)
		{
			normalBDItem.Refresh(roleBaseId, bdId, showTips: false);
		}
		if (monoData.listTag != null)
		{
			monoData.listTag.IdleAll();
			for (int i = 0; i < passiveSkillGroup.ShowTag.Count; i++)
			{
				monoData.listTag.AddListItem().GetComponent<InGameCommonBDTag>().ShowItemView(passiveSkillGroup.ShowTag.get_Item(i));
			}
		}
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(roleBaseId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(roleBaseId));
		monoData.txtBdName.SetText(text);
		ulong text2 = (ulong)((!passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey(roleBaseId)) ? passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(roleBaseId));
		monoData.txtDetail.SetText(text2);
	}

	private void SetEmpty()
	{
		UIUtils.SetActive(monoData.grpNone.gameObject, flag: true);
		UIUtils.SetActive(monoData.grpTop.gameObject, flag: false);
		monoData.txtDetail.SetText("");
	}
}
