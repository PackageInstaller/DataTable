using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FileReportPanel
{
	public Text NameTxt;

	public Text ActionTxt;

	public Text WeaponTxt;

	public Text SoldierTxt;

	public Text ServiceTxt;

	public Text NationTxt;

	public Text AreaTxt;

	public StarShowCtrl WeaponSystemTxt;

	public StarShowCtrl MotorTxt;

	public StarShowCtrl ManageTxt;

	public StarShowCtrl DefenseTxt;

	public StarShowCtrl TaticsTxt;

	public StarShowCtrl ObeyTxt;

	public GameObject BattleComment;

	public GameObject Resume;

	public GameObject BattleCommentGroup;

	public GameObject ResumeGroup;

	private GameObject _Obj;

	public FileReportPanel(GameObject obj, IReadOnlyDictionary<string, string> config)
	{
		_Obj = obj;
		GameObject gameObject = obj.transform.Find("MemberFile").gameObject;
		GameObject gameObject2 = obj.transform.Find("TotalComment").gameObject;
		CardBaseModel cardBaseModel = CardManager.Inst.DicCardIdCards.get_Item(int.Parse(config.get_Item("cardid")));
		BattleComment = obj.transform.Find("BattleComment").gameObject;
		BattleCommentGroup = BattleComment.transform.Find("group").gameObject;
		Resume = obj.transform.Find("Resume").gameObject;
		ResumeGroup = Resume.transform.Find("group").gameObject;
		NameTxt = gameObject.transform.Find("NameBg/name").GetComponent<Text>();
		ActionTxt = gameObject.transform.Find("ActionBg/action").GetComponent<Text>();
		WeaponTxt = gameObject.transform.Find("WeaponBg/weapon").GetComponent<Text>();
		SoldierTxt = gameObject.transform.Find("SoldierBg/soldier").GetComponent<Text>();
		ServiceTxt = gameObject.transform.Find("ServiceBg/service").GetComponent<Text>();
		NationTxt = gameObject.transform.Find("NationBg/nation").GetComponent<Text>();
		AreaTxt = gameObject.transform.Find("AreaBg/area").GetComponent<Text>();
		WeaponSystemTxt = gameObject2.transform.Find("FirstRow/Weapon/weapon/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		MotorTxt = gameObject2.transform.Find("SecondRow/Motor/motor/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		ManageTxt = gameObject2.transform.Find("ThirdRow/Manage/manage/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		DefenseTxt = gameObject2.transform.Find("FirstRow/Defense/defense/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		TaticsTxt = gameObject2.transform.Find("SecondRow/Tatics/tatics/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		ObeyTxt = gameObject2.transform.Find("ThirdRow/Obey/obey/StarShow").gameObject.GetHotComponent<StarShowCtrl>();
		NameTxt.text = config.get_Item("name");
		ActionTxt.text = config.get_Item("action");
		if (cardBaseModel.SkinId > 2)
		{
			WeaponTxt.text = config.get_Item("weapon1");
		}
		else
		{
			WeaponTxt.text = config.get_Item("weapon" + cardBaseModel.SkinId);
		}
		SoldierTxt.text = config.get_Item("soldier");
		ServiceTxt.text = config.get_Item("service");
		NationTxt.text = config.get_Item("nation");
		AreaTxt.text = config.get_Item("area");
		WeaponSystemTxt.Init(int.Parse(config.get_Item("weapon_desc")));
		MotorTxt.Init(int.Parse(config.get_Item("motor_desc")));
		ManageTxt.Init(int.Parse(config.get_Item("manage_desc")));
		DefenseTxt.Init(int.Parse(config.get_Item("defense_desc")));
		TaticsTxt.Init(int.Parse(config.get_Item("tatics_desc")));
		ObeyTxt.Init(int.Parse(config.get_Item("obey_desc")));
		Common.ClearChilds(BattleCommentGroup.transform);
		Common.ClearChilds(ResumeGroup.transform);
		string[] array = config.get_Item("battle_desc").Split('#');
		string[] array2 = config.get_Item("resume_desc").Split('#');
		float num = 0f;
		if (array.Length > 1)
		{
			num -= 24f;
		}
		for (int i = 0; i < array.Length; i++)
		{
			CardFileDescFootItemCtrl item = CardFileDescFootItemCtrl.GetItem(BattleCommentGroup);
			num += item.Show(array[i], (float changeSize) =>
			{
				BattleComment.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, BattleComment.GetComponent<RectTransform>().sizeDelta.y + changeSize);
				LayoutRebuilder.ForceRebuildLayoutImmediate(_Obj.GetComponent<RectTransform>());
			});
		}
		float num2 = 0f;
		if (array2.Length > 1)
		{
			num2 -= 24f;
		}
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			CardFileDescFootItemCtrl item2 = CardFileDescFootItemCtrl.GetItem(ResumeGroup);
			num2 += item2.Show(array2[num3], (float changeSize) =>
			{
				Resume.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, BattleComment.GetComponent<RectTransform>().sizeDelta.y + changeSize);
				LayoutRebuilder.ForceRebuildLayoutImmediate(_Obj.GetComponent<RectTransform>());
			});
		}
		BattleComment.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, 80f + num);
		Resume.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, 80f + num2);
	}

	public void ShowObj(bool state)
	{
		_Obj.gameObject.SetActive(state);
	}
}
