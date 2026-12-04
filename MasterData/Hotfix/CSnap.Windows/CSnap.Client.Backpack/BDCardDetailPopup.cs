using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using cfg.common;

namespace CSnap.Client.Backpack;

public class BDCardDetailPopup : AUIItemView
{
	private MonoBDCardDetailPopup monoData;

	private NewBDCardIconItem m_iconItem_Role;

	private NewBDCardIconItem m_iconItem_normal;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDCardDetailPopup>();
			m_iconItem_Role = monoData.goRoleBDCardIconItem.GetComponent<NewBDCardIconItem>();
			m_iconItem_normal = monoData.goBDCardIconItem.GetComponent<NewBDCardIconItem>();
		}
	}

	public void ShowItemView(int bdId)
	{
		PassiveSkillGroup data = null;
		if (bdId != 0)
		{
			data = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		}
		ShowItemView(data);
	}

	public void ShowItemView(PassiveSkillGroup data)
	{
		if (data == null)
		{
			return;
		}
		if (monoData == null)
		{
			Init();
		}
		monoData.imgBgQuality.color = UIUtils.GetQualityColor((EItemQuality)data.GradeLevel, isBg: true);
		bool flag = data.RoleBaseID > 0;
		UIUtils.SetActive(monoData.goRoleBDCardIconItem, flag);
		UIUtils.SetActive(monoData.goBDCardIconItem, !flag);
		if (flag)
		{
			m_iconItem_Role.ShowItemView(data);
		}
		else
		{
			m_iconItem_normal.ShowItemView(data);
		}
		int roleBaseID = data.RoleBaseID;
		ulong text = (ulong)((!data.SkillGroupName.ContainsKey(roleBaseID)) ? data.SkillGroupName.get_Item(0) : data.SkillGroupName.get_Item(roleBaseID));
		monoData.txtSkilName.SetText(text);
		ulong text2 = (ulong)((!data.SkillGroupDetailedDescribe.ContainsKey(roleBaseID) || !data.SkillGroupDetailedDescribe.ContainsKey(roleBaseID)) ? data.SkillGroupDetailedDescribe.get_Item(0) : data.SkillGroupDetailedDescribe.get_Item(roleBaseID));
		monoData.txtDesc.SetText(text2);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		uint carrierEntityId = PawnUtil.LocalRoleEntity(world)?.ID ?? 0;
		int num = 0;
		foreach (int item in data.GroupSkill)
		{
			PassiveSkillBase passiveSkill = PassiveSkillUtils.GetPassiveSkill(world, carrierEntityId, item);
			if (passiveSkill != null)
			{
				num = (int)passiveSkill.GetPassiveSkillMaxDuration();
				if (num > 0)
				{
					break;
				}
			}
		}
		if (num > 0)
		{
			UIUtils.SetActive(monoData.contentCd.gameObject, flag: true);
			monoData.txtCd.SetText($"{num}S");
		}
		else
		{
			UIUtils.SetActive(monoData.contentCd.gameObject, flag: false);
		}
	}
}
