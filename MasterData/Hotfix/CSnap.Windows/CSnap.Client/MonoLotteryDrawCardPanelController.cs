using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryDrawCardPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UIScrollView scrollReward;

	public GameObject goShowItem;

	public GameObject goConvert;

	public TextMeshProUGUI txtConvertNum;

	public Image imgIcon;

	public Transform transQuality;

	public TextMeshProUGUI txtItemName;

	public GameObject goNew;

	public GameObject goFxW;

	public GameObject goFxGreen;

	public GameObject goFxB;

	public GameObject goFxP;

	public GameObject goFxGolden;

	public UIButton btnSkipAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		scrollReward = GetUIObjectByIndex<UIScrollView>(1);
		goShowItem = GetUIObjectByIndex<Transform>(2).gameObject;
		goConvert = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Content/grp_Quality/#go_Convert").gameObject;
		txtConvertNum = UIMonoBase.FindUIObjectPath<TextMeshProUGUI>(transform, "Root/grp_Content/grp_Quality/#go_Convert/#txt_ConvertNum");
		imgIcon = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/grp_Content/grp_Quality/#go_Convert/#txt_ConvertNum/#img_Icon");
		transQuality = GetUIObjectByIndex<Transform>(15);
		txtItemName = GetUIObjectByIndex<TextMeshProUGUI>(16);
		goNew = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Content/grp_Quality/#go_New").gameObject;
		goFxW = GetUIObjectByIndex<Transform>(17).gameObject;
		goFxGreen = GetUIObjectByIndex<Transform>(18).gameObject;
		goFxB = GetUIObjectByIndex<Transform>(19).gameObject;
		goFxP = GetUIObjectByIndex<Transform>(20).gameObject;
		goFxGolden = GetUIObjectByIndex<Transform>(21).gameObject;
		btnSkipAll = GetUIObjectByIndex<UIButton>(22);
	}
}
