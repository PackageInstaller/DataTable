using System.Linq;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client.Backpack;

public class CommonBDCardItemView : AUIItemView
{
	public BuildDeckCardIconItem bdCardIconItem;

	public UITextMeshPro txtSkilName;

	public UITextMeshPro txtDesc;

	public void BindUI(GameObject goBDCardIconItem, UITextMeshPro txtSkilName, UITextMeshPro txtDesc)
	{
		bdCardIconItem = goBDCardIconItem.GetComponent<BuildDeckCardIconItem>();
		this.txtSkilName = txtSkilName;
		this.txtDesc = txtDesc;
	}

	public void InitItemView(int roleBaseId, int bdId, bool isSimple = false)
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		bdCardIconItem.ShowItemView(passiveSkillGroup);
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.Keys.Contains(roleBaseId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(roleBaseId));
		txtSkilName.SetText(text);
		ulong text2;
		if (isSimple)
		{
			text2 = (ulong)((!passiveSkillGroup.SkillGroupDescribe.Keys.Contains(roleBaseId)) ? passiveSkillGroup.SkillGroupDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDescribe.get_Item(roleBaseId));
		}
		else
		{
			text2 = (ulong)((!passiveSkillGroup.SkillGroupDetailedDescribe.Keys.Contains(roleBaseId) || !passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey(roleBaseId)) ? passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(roleBaseId));
		}
		txtDesc.SetText(text2);
	}
}
